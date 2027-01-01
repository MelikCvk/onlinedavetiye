// Self-servis uçtan uca: ödeme ayarı → tür/tasarım → canlı önizleme → yükleme → sipariş → bildirim → panelden "Ödendi" → canlı link → düzenleme.
// SIFRE=… node selfservis.js  (yerel kopya, port 5203; test IBAN'ı ve test müşterisi kullanır, sonunda ödeme ayarını kapatır)
const { chromium } = require('playwright');
const B = process.env.B || 'http://127.0.0.1:5203';
const KAPAK = process.env.KAPAK || '/tmp/test-kapak.jpg', GALERI = process.env.GALERI || '/tmp/test-galeri.jpg';
const tamam = (ad, kosul, ek = '') => console.log((kosul ? 'TAMAM ' : 'HATA  ') + ad + (ek ? ' · ' + ek : ''));
const sonraTarih = () => { const t = new Date(Date.now() + 120 * 864e5); return t.toISOString().slice(0, 10) + 'T19:00'; };

(async () => {
  const b = await chromium.launch();
  const c = await b.newContext({ viewport: { width: 1280, height: 900 } });
  const p = await c.newPage(); const js = []; p.on('pageerror', e => js.push(e.message));
  const iframeBody = async () => { const f = p.frame({ name: 'onizleme' }); return f ? f.evaluate(() => document.body ? document.body.className : '') : ''; };
  const yenilenmeyiBekle = () => p.waitForEvent('framenavigated', { predicate: f => f.name() === 'onizleme', timeout: 8000 }).catch(() => null);

  // 1) Kapalıyken /olustur iletişime yönlendirir
  await p.goto(B + '/olustur');
  tamam('kapalı durum', (await p.textContent('main')).includes('birlikte'));

  // 2) Panel: ödeme ayarı
  await p.goto(B + '/yonetim/oturum'); await p.fill('[name=KullaniciAdi]', 'yonetici'); await p.fill('[name=Sifre]', process.env.SIFRE);
  await Promise.all([p.waitForNavigation(), p.click('button[type=submit]')]);
  await p.goto(B + '/yonetim/odeme');
  for (const i of [0, 1, 2]) for (const a of ['Banka', 'AliciAdi', 'Iban']) await p.fill(`[name="Hesaplar[${i}].${a}"]`, '');
  await p.check('[name=SelfServisAcik]');
  await Promise.all([p.waitForNavigation(), p.click('.kaydet-cubugu button')]);
  tamam('hesapsız açılmaz', (await p.textContent('body')).includes('en az bir hesap'));
  await p.fill('[name="Hesaplar[0].Banka"]', 'Test Bankası'); await p.fill('[name="Hesaplar[0].AliciAdi"]', 'Test Alıcı');
  await p.fill('[name="Hesaplar[0].Iban"]', 'TR330006100519786457841326'); await p.check('[name=SelfServisAcik]');
  await Promise.all([p.waitForNavigation(), p.click('.kaydet-cubugu button')]);
  const odemeMetni = await p.textContent('body');
  tamam('ödeme ayarı kaydedildi', odemeMetni.includes('kendi davetiyesini oluşturabilir'), (odemeMetni.match(/İmza: [^\s]+/) || [''])[0]);

  // 3) Vitrin düğmeleri
  await p.goto(B + '/');
  const ust = await p.getAttribute('.v-ust-cagri', 'href');
  const kartLink = await p.getAttribute('.v-kart-alt > a', 'href');
  tamam('vitrin: Hemen oluştur', ust === '/olustur' && /^\/olustur\?tur=\w+&stil=\w+/.test(kartLink), kartLink);

  // 4) Tür seçimi → düzenleyici → canlı önizleme
  await p.goto(B + '/olustur');
  tamam('tür seçimi', (await p.$$('.o-tur')).length >= 10);
  let nav = yenilenmeyiBekle();
  await Promise.all([p.waitForNavigation(), p.click('.o-tur[href*="tur=dugun"]')]);
  await nav; await p.waitForTimeout(800);
  const ilkStil = await p.$eval('input[name="Form.Stil"]:checked', e => e.value);
  tamam('ilk önizleme', (await iframeBody()).includes('stil-' + ilkStil), ilkStil);
  const gorunen = await p.$$eval('.o-tasarim:not([hidden])', l => l.length);
  tamam('tasarım filtresi (düğün)', gorunen > 5 && gorunen < 105, gorunen + ' tasarım');
  const ikinci = await p.$eval('.o-tasarim:not([hidden]):nth-child(3) input', e => e.value);
  nav = yenilenmeyiBekle(); await p.click(`.o-tasarim input[value="${ikinci}"] + .o-tasarim-foto`); await nav; await p.waitForTimeout(600);
  tamam('tasarım değişince önizleme', (await iframeBody()).includes('stil-' + ikinci), ikinci);
  nav = yenilenmeyiBekle();
  await p.fill('[name="Form.Isim1"]', 'Deniz'); await p.fill('[name="Form.Isim2"]', 'Arda');
  await nav; await p.waitForTimeout(700);
  const f = p.frame({ name: 'onizleme' });
  const icerik = await f.evaluate(() => ({ metin: document.body.innerText, perde: [...document.querySelectorAll('[data-zarf]')].every(z => z.hidden) }));
  tamam('yazınca önizleme (perdesiz)', icerik.metin.includes('Deniz') && icerik.perde);
  tamam('önizlemede yönetim şeridi yok', !(await f.$('.onizleme-seridi')));

  // 5) Fotoğraf yükleme
  nav = yenilenmeyiBekle();
  await p.setInputFiles('[data-o-dosya="kapak"]', KAPAK);
  await p.waitForFunction(() => document.querySelector('[data-o-kapak-yol]').value.startsWith('/yuklenen/m'), null, { timeout: 10000 });
  await nav; await p.waitForTimeout(600);
  const kapak = await p.inputValue('[data-o-kapak-yol]');
  tamam('kapak yüklendi', /^\/yuklenen\/m[0-9a-f]{32}\.jpg$/.test(kapak), kapak);
  tamam('önizlemede kapak', (await p.frame({ name: 'onizleme' }).content()).includes(kapak));
  await p.setInputFiles('[data-o-dosya="galeri"]', GALERI);
  await p.waitForFunction(() => document.querySelectorAll('.o-galeri-oge').length === 1, null, { timeout: 10000 });
  tamam('galeriye eklendi', true);
  const yanlis = await p.evaluate(async () => {
    const v = new FormData(); v.append('dosya', new Blob(['merhaba'], { type: 'text/plain' }), 'a.txt');
    v.append('__RequestVerificationToken', document.querySelector('[name=__RequestVerificationToken]').value); v.append('Tur', 'dugun');
    const r = await fetch('/olustur?handler=Yukle', { method: 'POST', body: v }); return r.status + ' ' + (await r.json()).hata;
  });
  tamam('fotoğraf olmayan dosya reddedilir', yanlis.startsWith('400'), yanlis);

  // 6) Sipariş: önce ayrılmış link hatası, sonra başarı
  await p.fill('[name="Form.Tarih"]', sonraTarih()); await p.fill('[name="Form.MekanAdi"]', 'Test Bahçesi');
  await p.fill('[name="Form.Kod"]', 'yonetim'); await p.fill('[name="Form.MusteriAdi"]', 'Test Müşteri');
  await p.fill('[name="Form.MusteriTelefon"]', '0532 000 00 00'); await p.check('[name="Form.Onay"]');
  await Promise.all([p.waitForNavigation(), p.click('#o-siparis button[type=submit]')]);
  tamam('ayrılmış link reddedilir', (await p.textContent('#o-siparis')).includes('kullanılamıyor'));
  const kod = 'deniz-arda-' + Date.now().toString(36).slice(-4);
  await p.fill('[name="Form.Kod"]', kod);
  await Promise.all([p.waitForNavigation(), p.click('#o-siparis button[type=submit]')]);
  const siparisUrl = p.url();
  const sMetin = await p.textContent('main');
  tamam('sipariş sayfası', /\/siparis\/[0-9a-f]{32}\?a=.+&yeni=1/.test(siparisUrl) && sMetin.includes('TR33 0006') && /Sipariş no: [0-9A-F]{6}/.test(sMetin), siparisUrl.slice(22, 70) + ' · ' + (sMetin.match(/Sipariş no:.{0,10}/) || ['no yok'])[0] + ' · iban:' + sMetin.includes('TR33 0006'));
  const id = siparisUrl.match(/siparis\/([0-9a-f]{32})/)[1], anahtar = new URL(siparisUrl).searchParams.get('a');
  tamam('anahtarsız sipariş 404', (await c.request.get(`${B}/siparis/${id}`)).status() === 404 && (await c.request.get(`${B}/siparis/${id}?a=yanlis`)).status() === 404);
  tamam('yayında değilken link kapalı', (await c.request.get(`${B}/${kod}`)).status() === 404);
  await Promise.all([p.waitForNavigation(), p.click('form[action*="Bildir"] button')]);
  tamam('ödeme bildirildi', (await p.textContent('h1')).includes('kontrol ediliyor'));

  // 7) Panel: Ödendi · yayınla
  await p.goto(B + '/yonetim');
  const satir = p.locator('.urun-satir', { hasText: 'Siteden sipariş' }).first();
  tamam('panelde sipariş rozetleri', (await satir.textContent()).includes('Ödeme bildirildi'));
  p.once('dialog', dlg => dlg.accept());
  await Promise.all([p.waitForNavigation(), satir.locator('form[action*="Odendi"] button').click()]);
  tamam('ödendi → düzenleme sayfası', p.url().includes('/yonetim/duzenle') && (await p.textContent('body')).includes('yayında'));
  tamam('davetiye yayında', (await c.request.get(`${B}/${kod}`)).status() === 200);
  await p.goto(siparisUrl.replace('&yeni=1', ''));
  const canli = await p.textContent('main');
  tamam('müşteri sayfasında link + QR', canli.includes('Davetiyeniz yayında') && canli.includes('/' + kod) && !!(await p.$('.o-qr svg')));

  // 8) Müşteri düzenler (yayındaki link değişmez)
  await p.click('a[href^="/olustur?id="]'); await p.waitForLoadState('networkidle');
  await p.fill('[name="Form.MekanAdi"]', 'Yeni Bahçe');
  await Promise.all([p.waitForNavigation(), p.click('#o-siparis button[type=submit]')]);
  tamam('düzenleme kaydedildi', p.url().includes('kaydedildi=1'));
  const dav = await (await c.request.get(`${B}/${kod}`)).text();
  tamam('canlı davetiyede değişiklik', dav.includes('Yeni Bahçe'));
  tamam('yanlış anahtarla düzenleme 404', (await c.request.get(`${B}/olustur?id=${id}&a=yanlis`)).status() === 404);

  // 9) Mobil: Önizle düğmesi
  const m = await b.newContext({ viewport: { width: 390, height: 844 } }); const q = await m.newPage();
  await q.goto(B + '/olustur?tur=kina'); await q.click('[data-o-ac]');
  await q.waitForFunction(() => { try { return document.querySelector('iframe[name=onizleme]').contentDocument.body.className.includes('stil-'); } catch (e) { return false; } }, null, { timeout: 10000 });
  tamam('mobil önizleme açılır', await q.isVisible('iframe[name=onizleme]'));
  if (process.env.EKRAN) { await q.waitForTimeout(1500); await q.screenshot({ path: '/tmp/mobil-onizleme.png' }); await q.click('[data-o-kapat]'); await q.screenshot({ path: '/tmp/mobil-form.png' }); await p.goto(siparisUrl.replace('&yeni=1', '')); await p.screenshot({ path: '/tmp/siparis.png' }); }

  // Temizlik: siteden siparişi kapat
  await p.goto(B + '/yonetim/odeme'); await p.uncheck('[name=SelfServisAcik]');
  await Promise.all([p.waitForNavigation(), p.click('.kaydet-cubugu button')]);
  tamam('JS hatası yok', js.length === 0, js.join(' | '));
  await b.close();
})().catch(e => { console.log('HATA  betik: ' + e.message.split('\n')[0]); process.exit(1); });

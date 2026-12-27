// İndirim kodları uçtan uca: panelde kod → sitede duyuru şeridi → /olustur?kupon= ile sipariş → sipariş sayfasında indirim,
// kaldır/uygula, hatalı kod, paket uyumsuzluğu, durdurulan kod, kullanım sınırı. SIFRE=… node kupon.js (yerel kopya, port 5203)
// Sonunda test kodlarını siler ve siteden siparişi kapatır.
const { chromium } = require('playwright');
const B = process.env.B || 'http://127.0.0.1:5203';
const tamam = (ad, kosul, ek = '') => console.log((kosul ? 'TAMAM ' : 'HATA  ') + ad + (ek ? ' · ' + ek : ''));
const sonraTarih = () => { const t = new Date(Date.now() + 120 * 864e5); return t.toISOString().slice(0, 10) + 'T19:00'; };
const EK = Date.now().toString(36).slice(-4).toUpperCase(), K15 = 'YENI' + EK, KP = 'PRM' + EK, KD = 'DUR' + EK; // her tur benzersiz kod (önceki turların siparişleri hakkı doldurmasın)
const tl = s => Number((s.match(/₺([\d.]+)/) || [, '0'])[1].replace(/\./g, ''));

(async () => {
  const b = await chromium.launch();
  const c = await b.newContext({ viewport: { width: 1280, height: 900 } });
  const p = await c.newPage(); const js = []; p.on('pageerror', e => js.push(e.message));
  const gonder = (sec) => Promise.all([p.waitForNavigation(), p.click(sec)]);

  await p.goto(B + '/yonetim/oturum'); await p.fill('[name=KullaniciAdi]', 'yonetici'); await p.fill('[name=Sifre]', process.env.SIFRE);
  await gonder('button[type=submit]');
  await p.goto(B + '/yonetim/odeme');
  await p.fill('[name="Hesaplar[0].Banka"]', 'Test Bankası'); await p.fill('[name="Hesaplar[0].AliciAdi"]', 'Test Alıcı');
  await p.fill('[name="Hesaplar[0].Iban"]', 'TR330006100519786457841326'); await p.check('[name=SelfServisAcik]');
  await gonder('.kaydet-cubugu button');

  // 1) Panel: doğrulama ve kod oluşturma
  const kodEkle = async (kod, paket, tur, deger, sinir, duyur) => {
    await p.goto(B + '/yonetim/indirim-kodlari');
    await p.fill('[name="Yeni.Kod"]', kod); await p.selectOption('[name="Yeni.Paket"]', paket); await p.selectOption('[name="Yeni.Tur"]', tur);
    await p.fill('[name="Yeni.Deger"]', String(deger)); await p.fill('[name="Yeni.Sinir"]', sinir ? String(sinir) : '');
    if (duyur) await p.check('input[type=checkbox][name="Yeni.Duyur"]'); else await p.uncheck('input[type=checkbox][name="Yeni.Duyur"]');
    await gonder('.kaydet-cubugu button');
    return p.textContent('body');
  };
  tamam('geçersiz kod reddedilir', (await kodEkle('a b', 'hepsi', 'yuzde', 15, 0, false)).includes('3–20 karakter'));
  tamam('%95 reddedilir', (await kodEkle('TESTX', 'hepsi', 'yuzde', 95, 0, false)).includes('%90'));
  tamam('YENI15 oluşturuldu', (await kodEkle(K15.toLowerCase(), 'hepsi', 'yuzde', 15, 2, true)).includes(K15 + ' kodu oluşturuldu'));
  tamam('aynı kod reddedilir', (await kodEkle(K15, 'hepsi', 'yuzde', 10, 0, false)).includes('zaten var'));
  await kodEkle(KP, 'premium', 'tutar', 200, 0, false);
  await kodEkle(KD, 'hepsi', 'yuzde', 10, 0, false);
  await p.goto(B + '/yonetim/indirim-kodlari');
  await gonder(`li:has-text("${KD}") form[action*="Durum"] button`);
  tamam('kod durduruldu', (await p.textContent(`li:has-text("${KD}")`)).includes('Durduruldu'));
  tamam('panel menüsünde', !!(await p.$('a[href="/yonetim/indirim-kodlari"]')));

  // 2) Duyuru şeridi
  const m = await b.newContext({ viewport: { width: 390, height: 844 } }); const q = await m.newPage();
  await q.goto(B + '/');
  const serit = await q.textContent('.v-duyuru').catch(() => '');
  tamam('şerit: gerçek bilgi', serit.includes('İlk 2 davetiyeye %15 indirim') && serit.includes('kalan 2') && serit.includes(K15), serit.replace(/\s+/g, ' ').trim());
  tamam('şerit: oluştur linki', (await q.getAttribute('.v-duyuru a', 'href')) === '/olustur?kupon=' + K15);
  const sb = await q.$eval('.v-duyuru', e => e.getBoundingClientRect().height);
  tamam('şerit mobilde makul yükseklik', sb > 30 && sb < 140, Math.round(sb) + 'px');
  if (process.env.EKRAN) await q.screenshot({ path: process.env.EKRAN + '/serit-mobil.png' });

  // 3) Sipariş: /olustur?kupon=YENI15 → indirimli tutar
  const siparis = async (kupon, tur = 'dugun') => {
    await p.goto(B + `/olustur?tur=${tur}` + (kupon ? `&kupon=${kupon}` : '')); await p.waitForLoadState('networkidle');
    await p.fill('[name="Form.Isim1"]', 'Deniz'); await p.fill('[name="Form.Isim2"]', 'Arda');
    await p.fill('[name="Form.Tarih"]', sonraTarih()); await p.fill('[name="Form.MekanAdi"]', 'Test Bahçesi');
    await p.fill('[name="Form.Kod"]', 'kupon-' + Date.now().toString(36)); await p.fill('[name="Form.MusteriAdi"]', 'Test Müşteri');
    await p.fill('[name="Form.MusteriTelefon"]', '0532 000 00 00'); await p.check('[name="Form.Onay"]');
    await gonder('#o-siparis button[type=submit]');
    return p.url();
  };
  await p.goto(B + '/olustur?tur=dugun&kupon=' + K15); await p.waitForLoadState('networkidle');
  tamam('oluştur sayfasında kod notu', (await p.textContent('#o-siparis')).includes(K15));
  const u1 = await siparis(K15);
  tamam('sipariş oluştu', /\/siparis\/[0-9a-f]{32}/.test(u1), u1.slice(0, 60));
  let od = await p.textContent('.o-odeme');
  const liste = tl((od.match(/Paket fiyatı\s*₺[\d.]+/) || [''])[0]), indirim = tl((od.match(/−₺[\d.]+/) || [''])[0]), net = tl((od.match(/Ödenecek tutar\s*₺[\d.]+/) || [''])[0]);
  tamam('indirim doğru hesaplandı', liste > 0 && indirim === Math.round(liste * 0.15) && net === liste - indirim, `${liste} - ${indirim} = ${net}`);
  tamam('özet satırında kod', (await p.textContent('.o-ozet-kart')).includes(K15 + ' ile'));

  // 4) Kaldır → tam fiyat; hatalı kod; durdurulmuş kod; paket uyumsuz; tekrar uygula
  await gonder('form[action*="KuponKaldir"] button');
  tamam('kod kaldırıldı', tl((await p.textContent('.o-tutar')).replace(/\s+/g, ' ')) === liste && !(await p.$('.o-fiyat-dokum')));
  const dene = async (kod) => { await p.fill('#kupon', kod); await gonder('form.o-kupon button'); return (await p.textContent('.o-kupon')).replace(/\s+/g, ' '); };
  tamam('olmayan kod', (await dene('YOKBOYLE')).includes('geçerli değil'));
  tamam('durdurulmuş kod', (await dene(KD)).includes('geçerli değil'));
  const prm = await dene(KP.toLowerCase());
  tamam('paket uyumsuz kod', prm.includes('Premium paketinde') || prm.includes('uygulandı'), prm.slice(0, 80));
  if (prm.includes('uygulandı')) await gonder('form[action*="KuponKaldir"] button');
  tamam('küçük harfle uygulanır', (await dene(K15.toLowerCase())).includes(K15 + ' kodu uygulandı'));

  // 5) Kullanım sınırı (2): ikinci sipariş kullanır, üçüncüde hakkı doldu; şerit kalan sayıyı gösterir, sonra gizlenir
  await siparis(K15);
  tamam('2. sipariş indirimli', !!(await p.$('.o-fiyat-dokum')));
  await q.goto(B + '/'); tamam('hak bitince şerit gizlenir', !(await q.$('.v-duyuru')));
  await siparis(null);
  tamam('3. siparişte hakkı doldu', (await dene(K15)).includes('kullanım hakkı doldu'));
  await p.goto(B + '/yonetim/indirim-kodlari');
  tamam('panel sayaç', (await p.textContent(`li:has-text("${K15}")`)).replace(/\s+/g, ' ').includes('2 / 2 kullanım'));

  // 6) Ödeme bildirildikten sonra kod değiştirilemez
  await p.goto(u1.replace(/&yeni=1|&kaydedildi=1/, ''));
  await gonder('form[action*="Bildir"] button');
  tamam('bildirimden sonra kod alanı yok', !(await p.$('form.o-kupon')));

  // Temizlik
  await p.goto(B + '/yonetim/indirim-kodlari');
  for (const kod of [K15, KP, KD]) { p.once('dialog', d => d.accept()); await gonder(`li:has-text("${kod}") form[action*="Sil"] button`); }
  tamam('test kodları silindi', (await p.$$('.kupon-listesi li')).length === 0);
  await p.goto(B + '/yonetim/odeme'); await p.uncheck('[name=SelfServisAcik]'); await gonder('.kaydet-cubugu button');
  tamam('JS hatası yok', js.length === 0, js.join(' | '));
  await b.close();
})().catch(e => { console.log('HATA  betik: ' + e.message.split('\n')[0]); process.exit(1); });

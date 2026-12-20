// Vitrin sırası: panelden sıra/öne çıkar/gizle → ana sayfa sırası, filtreler, sıfırlama. Sonunda vitrin varsayılana döner.
// SIFRE=… node vitrin.js (EnIyiler değişirse beklenen sıraları güncelleyin; EKRAN=1 panel ekran görüntüsü)
const { chromium } = require('playwright');
const fs = require('fs');
const B = 'http://127.0.0.1:5203';
const JSONYOL = process.env.VERI || (process.env.S || '/tmp/smoke-kok') + '/smoke/onlinedavetiye/App_Data/vitrin-sirasi.json';
const sira = async p => p.evaluate(() => [...document.querySelectorAll('.v-kartlar .v-kart:not([hidden]) .v-kart-foto')].map(e => e.dataset.stil));
const tamam = (ad, kosul, ek = '') => console.log((kosul ? 'TAMAM ' : 'HATA  ') + ad + (ek ? ' · ' + ek : ''));

(async () => {
  const b = await chromium.launch();
  const c = await b.newContext({ viewport: { width: 1280, height: 900 } });
  const p = await c.newPage(); const jsHata = []; p.on('pageerror', e => jsHata.push(e.message));
  await p.goto(B + '/yonetim/oturum'); await p.fill('[name=KullaniciAdi]', 'yonetici'); await p.fill('[name=Sifre]', process.env.SIFRE);
  await p.click('button[type=submit]'); await p.waitForLoadState('networkidle');

  // 1) Varsayılan: panelde ilk 12 satır öne çıkan, ana sayfa aynı sırada
  await p.goto(B + '/yonetim/tasarim-paketleri');
  const satirlar = await p.$$eval('.tp-satir', l => l.map(s => ({ kod: s.querySelector('[name^=Secim]').name.slice(6, -1), one: s.querySelector('[name^=One]').checked, sira: s.querySelector('[name^=Sira]').value })));
  tamam('panel satır sayısı 105', satirlar.length === 105, satirlar.length);
  tamam('panelde ilk 12 öne çıkan', satirlar.slice(0, 12).every(s => s.one) && !satirlar[12].one, satirlar.slice(0, 12).map(s => s.kod + s.sira).join(' '));
  if (process.env.EKRAN) await p.screenshot({ path: '/tmp/panel.png', clip: { x: 0, y: 0, width: 1280, height: 620 } });
  await p.goto(B + '/'); let s = await sira(p);
  tamam('ana sayfa varsayılan sıra', s.slice(0, 12).join() === satirlar.slice(0, 12).map(x => x.kod).join(), s.slice(0, 14).join(' '));

  // 2) Panelden değiştir: kemer 1+öne çıkar, parti öne çıkmasın (sıra 10 kalır), ege 5, tabela+lansman gizli
  await p.goto(B + '/yonetim/tasarim-paketleri');
  await p.fill('[name="Sira[kemer]"]', '1'); await p.check('[name="One[kemer]"]');
  await p.uncheck('[name="One[parti]"]'); await p.fill('[name="Sira[ege]"]', '5');
  await p.check('[name="Gizli[tabela]"]'); await p.check('[name="Gizli[lansman]"]');
  await Promise.all([p.waitForNavigation(), p.click('.tp-kaydet button')]);
  tamam('kaydet mesajı', (await p.textContent('body')).includes('vitrin sırası hemen güncellendi'));
  const dosya = JSON.parse(fs.readFileSync(JSONYOL, 'utf8'));
  tamam('json yalnızca farklar', Object.keys(dosya).sort().join() === 'ege,kemer,lansman,parti,tabela', JSON.stringify(dosya));
  const sonSatirlar = await p.$$eval('.tp-satir', l => l.slice(-2).map(s => s.dataset.tpAd.split(' ').pop()));
  tamam('gizliler panelde en sonda', sonSatirlar.sort().join() === 'lansman,tabela', sonSatirlar.join());

  await p.goto(B + '/'); s = await sira(p);
  const bekle = 'sinematik kemer araba arama yuzuk gece lale balon sehzade sampanya botanik bogaz sinematik botanik ege parti'.split(' ');
  tamam('yeni sıra', s.slice(0, 16).join() === bekle.join(), s.slice(0, 16).join(' '));
  tamam('gizliler vitrinde yok', !s.includes('tabela') && !s.includes('lansman'), s.length + ' kart');
  const tumu = await p.textContent('[data-filtre=hepsi] small');
  tamam('Tümü sayacı', +tumu === s.length, tumu);
  await p.click('[data-filtre=kina]'); s = await sira(p);
  tamam('Kına filtresi öne çıkanlarla başlar', s[0] === 'lale' && s[1] === 'sinematik', s.slice(0, 4).join(' '));
  await p.click('[data-filtre=hepsi]'); await p.click('[data-paket-filtre=premium]'); s = await sira(p);
  tamam('Premium filtresi', s[0] === 'arama' && s.length === 20, s.slice(0, 3).join(' ') + ' … ' + s.length);

  // 3) Varsayılana dön
  await p.goto(B + '/yonetim/tasarim-paketleri');
  p.once('dialog', d => d.accept());
  await Promise.all([p.waitForNavigation(), p.click('form[action*=VitrinSifirla] button')]);
  tamam('sıfırla', fs.readFileSync(JSONYOL, 'utf8').trim() === '{}');
  await p.goto(B + '/'); s = await sira(p);
  tamam('sıfırdan sonra varsayılan', s[1] === 'araba' && s.includes('tabela'), s.slice(0, 3).join(' '));

  if (process.env.EKRAN) {
    const m = await b.newContext({ viewport: { width: 390, height: 844 } }); const q = await m.newPage();
    await q.goto(B + '/yonetim/oturum'); await q.fill('[name=KullaniciAdi]', 'yonetici'); await q.fill('[name=Sifre]', process.env.SIFRE);
    await q.click('button[type=submit]'); await q.waitForLoadState('networkidle');
    await q.goto(B + '/yonetim/tasarim-paketleri'); await q.screenshot({ path: '/tmp/panel-mobil.png', fullPage: true, clip: { x: 0, y: 500, width: 390, height: 520 } });
  }
  tamam('JS hatası yok', jsHata.length === 0, jsHata.join(' | '));
  await b.close();
})().catch(e => { console.log('HATA  betik: ' + e.message.split('\n')[0]); process.exit(1); });

// Davetiye sözleri: hub + 10 tür sayfası, SSS/JSON-LD, sitemap, kopyala, "Bu sözle oluştur" → formda hazır metin.
// SIFRE=… node sozler.js (yerel kopya; sonunda siteden siparişi kapatır)
const { chromium } = require('playwright');
const B = process.env.B || 'http://127.0.0.1:5203';
const tamam = (ad, k, ek = '') => console.log((k ? 'TAMAM ' : 'HATA  ') + ad + (ek ? ' · ' + ek : ''));
(async () => {
  const al = async u => { const r = await fetch(B + u); return { s: r.status, t: await r.text() }; };
  const hub = await al('/davetiye-sozleri');
  const yollar = [...new Set([...hub.t.matchAll(/href="(\/davetiye-sozleri\/[a-z-]+)"/g)].map(m => m[1]))];
  tamam('hub', hub.s === 200 && yollar.length === 10, String(yollar.length));
  let hata = [], toplam = 0;
  for (const y of yollar) {
    const { s, t } = await al(y);
    const ld = [...t.matchAll(/<script type="application\/ld\+json">([\s\S]*?)<\/script>/g)].map(m => { try { return JSON.parse(m[1]); } catch { return null; } });
    const n = (t.match(/data-v-kopyala=/g) || []).length; toplam += n;
    if (s !== 200 || n < 25 || ld.includes(null) || !ld.some(x => x && x['@type'] === 'FAQPage') || !/<h1>/.test(t)) hata.push(`${y} ${s} ${n}`);
  }
  tamam('10 tür sayfası geçerli', hata.length === 0, hata.join(' | '));
  tamam('toplam söz', toplam >= 250, String(toplam));
  tamam('olmayan tür 404', (await al('/davetiye-sozleri/yok')).s === 404);
  const harita = (await al('/sitemap.xml')).t;
  tamam('sitemap', (harita.match(/\/davetiye-sozleri/g) || []).length === 11);
  tamam('robots', (await al('/robots.txt')).t.includes('Allow: /davetiye-sozleri'));
  tamam('alt bilgide link', hub.t.includes('href="/davetiye-sozleri"'));
  tamam('tasarım sayfasından link', (await al('/tasarim/kina-nar')).t.includes('/davetiye-sozleri/kina'));

  const b = await chromium.launch(); const c = await b.newContext({ viewport: { width: 390, height: 844 } }); const p = await c.newPage();
  const js = []; p.on('pageerror', e => js.push(e.message));
  const gonder = sec => Promise.all([p.waitForNavigation(), p.click(sec)]);
  await p.goto(B + '/yonetim/oturum'); await p.fill('[name=KullaniciAdi]', 'yonetici'); await p.fill('[name=Sifre]', process.env.SIFRE); await gonder('button[type=submit]');
  await p.goto(B + '/yonetim/odeme');
  await p.fill('[name="Hesaplar[0].Banka"]', 'Test Bankası'); await p.fill('[name="Hesaplar[0].AliciAdi"]', 'Test Alıcı');
  await p.fill('[name="Hesaplar[0].Iban"]', 'TR330006100519786457841326'); await p.check('[name=SelfServisAcik]'); await gonder('.kaydet-cubugu button');
  await p.goto(B + '/davetiye-sozleri/kina');
  const soz = await p.getAttribute('.v-soz-liste li:nth-child(2) [data-v-kopyala]', 'data-v-kopyala');
  await c.grantPermissions(['clipboard-read', 'clipboard-write'], { origin: B });
  await p.click('.v-soz-liste li:nth-child(2) [data-v-kopyala]');
  await p.waitForTimeout(300); const kt = await p.textContent('.v-soz-liste li:nth-child(2) [data-v-kopyala]'), pano = await p.evaluate(() => navigator.clipboard.readText()).catch(e => 'ERR ' + e.message);
  tamam('kopyala: panoya söz gider', kt.includes('Kopyalandı') && pano === soz, kt + ' | ' + pano.slice(0, 40));
  await gonder('.v-soz-liste li:nth-child(2) .v-soz-olustur');
  const metin = await p.inputValue('[name="Form.DavetMetni"]');
  tamam('sözle oluştur → formda metin', metin === soz, metin.slice(0, 50));
  tamam('tür doğru', p.url().includes('tur=kina'));
  await p.goto(B + '/yonetim/odeme'); await p.uncheck('[name=SelfServisAcik]'); await gonder('.kaydet-cubugu button');
  await p.goto(B + '/davetiye-sozleri/kina');
  tamam('sipariş kapalıyken oluştur düğmesi yok', !(await p.$('.v-soz-olustur')) && !!(await p.$('[data-v-kopyala]')));
  if (process.env.EKRAN) { await p.goto(B + '/davetiye-sozleri/dugun'); await p.screenshot({ path: process.env.EKRAN + '/soz-m.png' }); }
  tamam('JS hatası yok', js.length === 0, js.join(' | '));
  await b.close();
})().catch(e => { console.log('HATA  betik: ' + e.message.split('\n')[0]); process.exit(1); });

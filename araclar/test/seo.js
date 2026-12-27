// SEO kontrolü: robots, sitemap, her /tasarim sayfası (200, başlık, açıklama, canonical, JSON-LD geçerli), gizli demolar noindex.
// node seo.js (B= taban adres, varsayılan yerel kopya)
const B = process.env.B || 'http://127.0.0.1:5203';
const tamam = (ad, k, ek = '') => console.log((k ? 'TAMAM ' : 'HATA  ') + ad + (ek ? ' · ' + ek : ''));
(async () => {
  const al = async u => { const r = await fetch(B + u); return { s: r.status, t: await r.text() }; };
  const robots = (await al('/robots.txt')).t;
  tamam('robots tasarım izinleri', robots.includes('Allow: /tasarim/') && robots.includes('Allow: /tasarimlar$'));
  const harita = (await al('/sitemap.xml')).t;
  const yollar = [...harita.matchAll(/<loc>[^<]*?(\/tasarim\/[^<]+)<\/loc>/g)].map(m => m[1]);
  tamam('sitemap tasarım sayısı', yollar.length > 50, String(yollar.length));
  let hata = [], basliklar = new Set();
  for (const y of yollar) {
    const { s, t } = await al(y);
    const baslik = (t.match(/<title>([^<]*)/) || [])[1] || '', acik = (t.match(/name="description" content="([^"]*)/) || [])[1] || '';
    const ld = [...t.matchAll(/<script type="application\/ld\+json">([\s\S]*?)<\/script>/g)].map(m => { try { return JSON.parse(m[1]); } catch { return null; } });
    if (s !== 200 || !baslik || acik.length < 70 || !t.includes(`rel="canonical" href="`) || ld.includes(null) || !ld.some(x => x && x['@type'] === 'BreadcrumbList') || /\.\./.test(acik) || t.includes('noindex'))
      hata.push(`${y} ${s} ${baslik.slice(0, 30)} ${acik.length}`);
    basliklar.add(baslik);
  }
  tamam('tüm tasarım sayfaları geçerli', hata.length === 0, hata.slice(0, 5).join(' | '));
  tamam('başlıklar benzersiz', basliklar.size === yollar.length, `${basliklar.size}/${yollar.length}`);
  const hub = await al('/tasarimlar');
  tamam('/tasarimlar', hub.s === 200 && (hub.t.match(/href="\/tasarim\//g) || []).length >= yollar.length);
  tamam('olmayan tasarım 404', (await al('/tasarim/olmayan-tasarim')).s === 404);
  const kina = (await al('/sayfa/online-kina-davetiyesi')).t;
  tamam('SEO sayfasında tür kartları', /href="\/tasarim\/kina/.test(kina));
  tamam('ana sayfadan tasarım linki', /href="\/tasarim\//.test((await al('/')).t));
  tamam('demo noindex kalır', (await al('/ornek-sinema')).t.includes('noindex'));
})().catch(e => { console.log('HATA  betik: ' + e.message); process.exit(1); });

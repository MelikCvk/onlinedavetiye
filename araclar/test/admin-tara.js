const { chromium } = require('playwright'); const B='http://127.0.0.1:5203';
(async()=>{const b=await chromium.launch(); const sorun=[];
for (const vp of [{width:390,height:844},{width:1280,height:900}]) {
const c=await b.newContext({viewport:vp}); const p=await c.newPage(); const h=[]; p.on('pageerror',e=>h.push('JS '+e.message));
await p.goto(B+'/yonetim/oturum'); await p.fill('[name=KullaniciAdi]','yonetici'); await p.fill('[name=Sifre]',(process.env.SIFRE||'Yeni-Sifre-456!')); await p.click('button[type=submit]'); await p.waitForLoadState('networkidle');
if (vp.width===1280) { const r=await c.request.get(B+'/yonetim/yanitlar.csv?id=7a3b41fc8a1e45e3b5bec8669fe31908'); console.log('CSV indirme:', r.status(), r.headers()['content-type'], (await r.text()).split('\n')[0].slice(0,80)); }
const menu=[...new Set(await p.evaluate(()=>[...document.querySelectorAll('.yan-menu a')].map(a=>a.getAttribute('href'))))];
const ek=await p.evaluate(()=>[...document.querySelectorAll('a[href^="/yonetim/duzenle?id="], a[href^="/yonetim/yanitlar?id="]')].slice(0,2).map(a=>a.getAttribute('href')));
for (const s of [...menu, ...ek, '/yonetim/duzenle?sablon=a6942d02707649a98d5a72c4e7fedf0b']) { h.length=0; const r=await p.goto(B+s,{waitUntil:'networkidle'});
  const d=await p.evaluate(()=>{const W=document.documentElement.clientWidth;return {tasma:document.documentElement.scrollWidth>W+1,
    kirik:[...document.images].filter(i=>i.complete&&i.naturalWidth===0&&i.src&&!i.src.startsWith('data:')).map(i=>i.src.slice(-40)),
    isimsiz:[...document.querySelectorAll('button,a')].filter(e=>e.offsetParent&&!e.textContent.trim()&&!e.getAttribute('aria-label')&&!e.title&&!e.querySelector('img[alt]:not([alt=""])')).map(e=>e.outerHTML.slice(0,80)),
    bos:[...document.querySelectorAll('a')].filter(a=>a.offsetParent&&(!a.getAttribute('href')||a.getAttribute('href')==='#')&&!a.onclick).map(a=>a.textContent.trim().slice(0,30))};});
  const x=[]; if(r.status()!==200)x.push('durum '+r.status()); if(h.length)x.push(...h); if(d.tasma)x.push('TASMA'); if(d.kirik.length)x.push('kirik '+d.kirik); if(d.isimsiz.length)x.push('isimsiz '+d.isimsiz.join(' ')); if(d.bos.length)x.push('bos link '+d.bos);
  if(x.length) sorun.push(vp.width+' '+s+' -> '+x.join(' ; ')); }
await c.close(); }
console.log('ADMIN SORUNLAR:', sorun.length?'\n'+sorun.join('\n'):'yok'); await b.close();})();

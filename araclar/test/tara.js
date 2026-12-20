// Tanıtım sitesi: tüm iç bağlantıları gezer; durum, JS hatası, kırık görsel/kaynak, taşma, boş bağlantı, hız
const { chromium } = require('playwright');
const B='http://127.0.0.1:5203';
(async()=>{const b=await chromium.launch(); const kuyruk=['/'], gorulen=new Set(['/']), sorun=[]; const sure=[];
while(kuyruk.length){ const yol=kuyruk.shift();
 for (const vp of [{width:390,height:844},{width:1280,height:900}]) {
  const p=await b.newPage({viewport:vp}); const h=[];
  p.on('pageerror',e=>h.push('JS '+e.message)); p.on('console',m=>{if(m.type()==='error'&&!/ERR_TUNNEL|net::ERR/.test(m.text()))h.push('console '+m.text())});
  p.on('response',r=>{const u=r.url(); if(u.startsWith(B)&&r.status()>=400&&!u.includes('favicon')) h.push(r.status()+' '+u.replace(B,''))});
  const t0=Date.now(); const r=await p.goto(B+yol,{waitUntil:'load'}); const yuk=Date.now()-t0; await p.waitForLoadState('networkidle').catch(()=>{});
  // tembel görselleri yükle
  await p.evaluate(async()=>{for(let y=0;y<document.body.scrollHeight;y+=600){scrollTo(0,y);await new Promise(r=>setTimeout(r,60));}scrollTo(0,0)}); await p.waitForTimeout(600);
  const d=await p.evaluate(()=>{const W=document.documentElement.clientWidth;
    const kirik=[...document.images].filter(i=>i.complete&&i.naturalWidth===0&&i.src&&!i.src.startsWith('data:')).map(i=>i.src);
    const bosLink=[...document.querySelectorAll('a')].filter(a=>{const h=a.getAttribute('href');return a.offsetParent&&(!h||h==='#')&&!a.onclick&&!a.hasAttribute('data-ac')&&!a.getAttribute('role')}).map(a=>a.textContent.trim().slice(0,30));
    const linkler=[...document.querySelectorAll('a[href]')].map(a=>a.getAttribute('href')).filter(h=>h.startsWith('/')&&!h.startsWith('//'));
    const tasma=document.documentElement.scrollWidth>W+1;
    const isimsizBtn=[...document.querySelectorAll('button,a')].filter(e=>e.offsetParent&&!e.textContent.trim()&&!e.getAttribute('aria-label')&&!e.title&&!e.querySelector('img[alt]:not([alt=""])')).length;
    return {kirik,bosLink,linkler,tasma,isimsizBtn,baslik:document.title};});
  sure.push([yol,vp.width,yuk]);
  const s=[]; if(r.status()!==200) s.push('durum '+r.status()); if(h.length) s.push(...h); if(d.kirik.length) s.push('kirik gorsel: '+d.kirik.join(',')); if(d.bosLink.length) s.push('bos link: '+d.bosLink.join('|')); if(d.tasma) s.push('YATAY TASMA'); if(d.isimsizBtn) s.push('isimsiz buton: '+d.isimsizBtn);
  if(s.length) sorun.push(vp.width+' '+yol+' -> '+[...new Set(s)].join(' ; '));
  if(vp.width===1280) for(const l of d.linkler){ const u=l.split('#')[0]; if(!u||gorulen.has(u)) continue; if(/^\/(yonetim|ornek-|demo\/|uygulama\/|img\/|assets\/|fonts\/|muzik\/)/.test(u)||/\.(jpg|png|webp|mp3|ics|csv|zip|svg|pdf)(\?|$)/.test(u)) continue; gorulen.add(u); kuyruk.push(u); }
  await p.close(); }
}
console.log('gezilen sayfa:', [...gorulen].join(' '));
console.log('SORUNLAR:', sorun.length?'\n'+sorun.join('\n'):'yok');
sure.sort((a,b)=>b[2]-a[2]); console.log('en yavas yuklemeler (ms):', sure.slice(0,5).map(x=>x.join(' ')).join(' | '));
await b.close();})();

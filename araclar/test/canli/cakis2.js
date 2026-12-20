const {chromium,devices}=require('playwright');const B=process.env.B||'http://127.0.0.1:5203';
(async()=>{const b=await chromium.launch();
for(const cihaz of (process.env.CIHAZ||'iPhone 13,iPhone SE').split(',')){const c=await b.newContext({...devices[cihaz]});const p=await c.newPage();const h=[];p.on('pageerror',e=>h.push(p.url()+' '+e.message));
await p.goto(B+'/',{waitUntil:'networkidle'});let demolar=[...new Set(await p.$$eval('a[href^="/ornek"]',a=>a.map(x=>x.getAttribute('href').split('?')[0])))];if(process.env.FILTRE)demolar=demolar.filter(d=>new RegExp(process.env.FILTRE).test(d));
const cak=[],tas=[],perde=[];
for(const d of demolar){await p.goto(B+d,{waitUntil:'networkidle'});await p.waitForTimeout(500);
 for(let i=0;i<3;i++){await p.click('[data-zarf-ac]',{force:true,timeout:1500}).catch(()=>{});await p.waitForTimeout(400);}
 await p.waitForTimeout(/calan|arama/.test(d)?13000:/mesaj/.test(d)?10000:5000);
 const r=await p.evaluate(()=>{const z=document.querySelector('[data-zarf]');if(z&&!z.hidden)return {perde:1};const m=document.querySelector('.muzik-dugme');if(!m||m.hidden)return {yok:1};const mb=m.getBoundingClientRect();
  const c=[...document.querySelectorAll('a[href],button,input,select,textarea,summary,[role="button"]')].filter(e=>e!==m&&!m.contains(e)).filter(e=>{const b=e.getBoundingClientRect();const s=getComputedStyle(e);return b.width&&b.height&&s.visibility!=='hidden'&&+s.opacity>0&&!(b.right<=mb.left+4||b.left>=mb.right-4||b.bottom<=mb.top+4||b.top>=mb.bottom-4)}).map(e=>e.textContent.trim().slice(0,18));
  return {c,k:m.className.replace('muzik-dugme','').trim()};});
 const ad=d.replace('/ornek-','').replace('/ornek','sinematik');
 if(r.perde)perde.push(ad);else if(r.c&&r.c.length)cak.push(ad+':'+r.c.join('/')+(r.k?'('+r.k+')':''));if(r.k)tas.push(ad+'('+r.k+')');process.stdout.write('.');}
console.log('\n'+cihaz+' | CAKISMA',cak.length,cak.join(' '),'\n  tasinan',tas.length,tas.join(' '),'\n  perde acik (etkilesim ister)',perde.join(' '),'\n  js',h);await c.close();}
await b.close()})();

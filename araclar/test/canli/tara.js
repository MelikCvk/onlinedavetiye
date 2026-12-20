// Canlı site denetimi: tüm sayfalar + tüm örnek davetiyeler, kırık kaynaklar, JS hataları, perde
const {chromium,devices}=require('playwright');const B=process.env.B||'https://onlinedavetiye.cevikpos.com';const OUT=process.env.OUT||'canli/ek';
(async()=>{const b=await chromium.launch();const c=await b.newContext({...devices['iPhone 13']});
const p=await c.newPage();await p.goto(B+'/',{waitUntil:'networkidle',timeout:60000});
const linkler=await p.$$eval('a[href]',a=>[...new Set(a.map(x=>x.getAttribute('href')).filter(h=>h&&h.startsWith('/')&&!h.startsWith('//')&&!h.includes('#')))]);
const demolar=linkler.filter(h=>/^\/ornek/.test(h)).map(h=>h.split('?')[0]);const sayfalar=[...new Set(['/',...linkler.filter(h=>!/^\/ornek|bilgi-al\?/.test(h)),'/bilgi-al'])];
console.log('demo',demolar.length,'sayfa',sayfalar.length);
const sorun=[];
async function denetle(yol,demo){const q=await c.newPage();const kirik=[],hata=[];
 q.on('response',r=>{if(r.status()>=400&&r.url().startsWith(B))kirik.push(r.status()+' '+r.url().replace(B,''))});
 q.on('requestfailed',r=>{if(r.url().startsWith(B)&&!/muzik|\.mp3|\.mp4/.test(r.url()))kirik.push('FAIL '+r.failure()?.errorText+' '+r.url().replace(B,''))});
 q.on('pageerror',e=>hata.push(e.message.slice(0,150)));
 try{await q.goto(B+yol,{waitUntil:'networkidle',timeout:45000});}catch(e){hata.push('yukleme: '+e.message.slice(0,80));}
 await q.waitForTimeout(800);
 const ad=yol.replace(/\W+/g,'_')||'ana';
 if(demo){await q.screenshot({path:OUT+'/'+ad+'-a.jpg',quality:60,type:'jpeg'});
  for(let i=0;i<3;i++){await q.click('[data-zarf-ac]',{force:true,timeout:1500}).catch(()=>{});await q.waitForTimeout(500);}
  await q.waitForTimeout(/calan|arama/.test(yol)?13000:/mesaj/.test(yol)?11000:4500);
  await q.evaluate(()=>{const z=document.querySelector('[data-zarf]');if(z&&!z.hidden)z.setAttribute('data-kalmis','1')});
  await q.screenshot({path:OUT+'/'+ad+'-b.jpg',quality:60,type:'jpeg'});
  // sayfanın tamamını kaydır, tembel görseller yüklensin
  const h=await q.evaluate(()=>document.body.scrollHeight);for(let y=0;y<h;y+=700){await q.evaluate(y=>scrollTo(0,y),y);await q.waitForTimeout(250);}
  await q.waitForTimeout(1200);}
 const img=await q.evaluate(()=>[...document.images].filter(i=>i.complete&&i.naturalWidth===0&&i.getAttribute('src')).map(i=>'IMG '+i.getAttribute('src')));
 const perde=demo?await q.evaluate(()=>{const z=document.querySelector('[data-zarf]');return z?(z.hidden?'':'perde kapanmadi'):''}):'';
 const r=[...new Set([...kirik,...img])];
 if(r.length||hata.length||perde) sorun.push(yol+' :: '+[...r,...hata.map(x=>'JS '+x),perde].filter(Boolean).join(' | '));
 process.stdout.write(r.length||hata.length||perde?'X':'.');await q.close();}
for(const s of sayfalar) await denetle(s,false);
for(const d of demolar) await denetle(d,true);
console.log('\nSORUN SAYISI',sorun.length);sorun.forEach(s=>console.log(s));await b.close()})();

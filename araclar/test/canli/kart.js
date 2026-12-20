const {chromium}=require('playwright');const B=process.env.B||'https://onlinedavetiye.cevikpos.com';
(async()=>{const b=await chromium.launch();const p=await b.newPage({viewport:{width:1366,height:900}});
await p.goto(B+'/',{waitUntil:'networkidle'});
const H=await p.evaluate(()=>document.body.scrollHeight);for(let y=0;y<H;y+=700){await p.evaluate(y=>scrollTo(0,y),y);await p.waitForTimeout(120);}await p.waitForTimeout(1500);
const r=await p.evaluate(()=>[...document.querySelectorAll('.v-kart-foto')].map(f=>{const a=f.closest('a');const i=f.querySelector('img');return {href:a&&a.getAttribute('href'),stil:f.dataset.stil,img:i?(i.currentSrc||i.src).replace(location.origin,''):null,ok:i?i.complete&&i.naturalWidth>0:null}}));
const yok=r.filter(x=>!x.img);const kirik=r.filter(x=>x.img&&!x.ok);
console.log('kart',r.length,'resimsiz',yok.length,JSON.stringify(yok.map(x=>x.href+'('+x.stil+')')),'kirik',JSON.stringify(kirik));
let i=0;for(const y of yok.slice(0,12)){const el=await p.$(`a[href="${y.href}"] .v-kart-foto`);if(el){await el.scrollIntoViewIfNeeded();await p.waitForTimeout(300);await el.screenshot({path:`canli/v/kart-${i++}.png`});}}
await b.close()})();

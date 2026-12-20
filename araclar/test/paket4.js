const {chromium}=require('playwright');(async()=>{const b=await chromium.launch();const sorun=[];
for(const [w,h,ad] of [[390,844,'m'],[1280,900,'d']]){const p=await b.newPage({viewport:{width:w,height:h}});p.on('pageerror',e=>sorun.push(ad+' JS: '+e.message));
await p.goto('http://127.0.0.1:5203/',{waitUntil:'networkidle'});
const sw=await p.evaluate(()=>document.documentElement.scrollWidth);if(sw>w)sorun.push(ad+' taşma '+sw);
await p.click('[data-paket-filtre="premium"]');let n=await p.$$eval('.v-kart:not([hidden])',x=>x.length);console.log(ad,'premium',n);
const yanlis=await p.$$eval('.v-kart:not([hidden])',x=>x.filter(k=>k.dataset.paket!=='premium').length);if(yanlis)sorun.push('yanlis');
await p.click('[data-filtre]:not([data-filtre="hepsi"])');n=await p.$$eval('.v-kart:not([hidden])',x=>x.length);console.log(ad,'sahne+ilk tür',n);
await p.click('[data-filtre="hepsi"]');await p.click('[data-paket-git="klasik"]');await p.waitForTimeout(900);n=await p.$$eval('.v-kart:not([hidden])',x=>x.length);console.log(ad,'klasik link',n);
await p.screenshot({path:`${process.env.S}/sec-${ad}.png`});
await p.click('[data-paket-filtre="hepsi"]');
await p.$eval('#premium',e=>e.scrollIntoView());await p.waitForTimeout(800);await p.screenshot({path:`${process.env.S}/sahne-${ad}.png`});
await p.$eval('#paketler',e=>e.scrollIntoView());await p.waitForTimeout(800);await p.screenshot({path:`${process.env.S}/paketk-${ad}.png`});
await p.goto('http://127.0.0.1:5203/?paket=imza#tasarimlar',{waitUntil:'networkidle'});n=await p.$$eval('.v-kart:not([hidden])',x=>x.length);console.log(ad,'url imza',n);
}
console.log('SORUN:',sorun.length?sorun:'yok');await b.close()})();

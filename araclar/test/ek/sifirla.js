const {chromium}=require('playwright');const B='http://127.0.0.1:5203';
(async()=>{const b=await chromium.launch();const p=await b.newPage();
await p.goto(B+'/yonetim/oturum'); await p.fill('[name=KullaniciAdi]','yonetici'); await p.fill('[name=Sifre]',process.env.SIFRE); await p.click('button[type=submit]'); await p.waitForLoadState('networkidle');
await p.goto(B+'/yonetim/duzenle?id=c330d742172f4f9f84adf14ba07e1f4e',{waitUntil:'networkidle'});
await p.uncheck('#Form_EkEtkinlikAcik'); await p.evaluate(()=>{document.querySelector('.yazi-degistir').open=true}); await p.fill('#Form_YaziDegisiklikleri',''); await p.fill('#Form_MekanAdi',''); await p.fill('#Form_Adres','');
await Promise.all([p.waitForLoadState('networkidle'),p.click('[data-kaydet]')]); console.log('sifirlandi');await b.close()})();

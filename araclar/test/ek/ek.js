const {chromium}=require('playwright');const B='http://127.0.0.1:5203';const ID='c330d742172f4f9f84adf14ba07e1f4e';
(async()=>{const b=await chromium.launch();const p=await b.newPage({viewport:{width:390,height:844}});const h=[];p.on('pageerror',e=>h.push(p.url()+' '+e.message));
const log=(...a)=>console.log(...a);
await p.goto(B+'/yonetim/oturum'); await p.fill('[name=KullaniciAdi]','yonetici'); await p.fill('[name=Sifre]',process.env.SIFRE); await p.click('button[type=submit]'); await p.waitForLoadState('networkidle');
const ac=async()=>{await p.goto(B+'/yonetim/duzenle?id='+ID,{waitUntil:'networkidle'});};
const kaydet=async()=>{await Promise.all([p.waitForLoadState('networkidle'),p.click('[data-kaydet]')]);};
await ac();
const orjStil=await p.evaluate(()=>document.querySelector('input[name="Form.Stil"]:checked').value);
const stiller=await p.evaluate(()=>[...document.querySelectorAll('input[name="Form.Stil"]')].map(r=>r.value));
// 1) kutu aç/kapa
const g0=await p.isVisible('[data-kutu=ek-etkinlik]'); await p.check('#Form_EkEtkinlikAcik'); const g1=await p.isVisible('[data-kutu=ek-etkinlik]');
await p.uncheck('#Form_EkEtkinlikAcik'); const g2=await p.isVisible('[data-kutu=ek-etkinlik]');
log('kutu gizli/acik/gizli:',g0,g1,g2);
// 2) boş doğrulama
await p.check('#Form_EkEtkinlikAcik'); await p.fill('#Form_EkEtkinlikBaslik',''); await p.fill('#Form_EkEtkinlikTarih','');
await kaydet(); const hatalar=await p.$$eval('.hata',e=>e.map(x=>x.textContent.trim()).filter(Boolean)); log('dogrulama:',hatalar, 'kutu acik:',await p.isVisible('[data-kutu=ek-etkinlik]'));
// 3) doldur
await p.check('#Form_EkEtkinlikAcik'); await p.fill('#Form_EkEtkinlikBaslik','Kına Gecesi'); await p.fill('#Form_EkEtkinlikTarih','2027-06-10T20:00');
await p.fill('#Form_MekanAdi','Saray Bahçesi'); await p.fill('#Form_Adres','Ortaköy, Beşiktaş / İstanbul'); await p.fill('#Form_EkEtkinlikMekan','Konak Bahçesi'); await p.fill('#Form_EkEtkinlikAdres','Kuzguncuk, Üsküdar / İstanbul');
await p.evaluate(()=>{document.querySelector('.yazi-degistir').open=true});
await p.fill('#Form_YaziDegisiklikleri','YOL TARİFİ AL = Konuma git\nEtkinlik Detayları = Düğün Bilgileri\nTarih ve mekân = Düğün Bilgileri\nBizimle olun = Sizi bekliyoruz');
await kaydet(); log('kaydedildi:',await p.textContent('.bilgi, .uyari, [role=status]').catch(()=>'?'));
await ac(); log('form geri:',await p.inputValue('#Form_EkEtkinlikBaslik'),await p.inputValue('#Form_EkEtkinlikTarih'),await p.isChecked('#Form_EkEtkinlikAcik'));
// 4) her stil
const sorun=[];const liste=(process.env.STILLER?process.env.STILLER.split(','):stiller);
for(const stil of liste){
  await ac(); await p.evaluate(s=>{const r=document.querySelector('input[name="Form.Stil"][value="'+s+'"]');r.checked=true;r.dispatchEvent(new Event('change',{bubbles:true}));},stil); await kaydet();
  const hs=h.length; await p.goto(B+'/test',{waitUntil:'networkidle'});
  const r=await p.evaluate(()=>{const e=document.querySelector('.ek-etkinlik');const t=document.body.innerText;const tc=document.body.textContent;
    return {ek:!!e, kart:e?e.textContent.replace(/\s+/g,' ').trim().slice(0,140):'', konum:/Konuma git/.test(tc), eski:/Yol tarifi al/i.test(tc), takvim:e?!!e.querySelector('a[href*="calendar.google.com"]'):false, ana:!!document.querySelector('.mekan, .sin-mekan'), yeniBaslik:/Düğün Bilgileri/.test(tc), eskiBaslik:/Etkinlik Detayları|Tarih ve mekân/.test(tc), konumSayi:(tc.match(/Konuma git/g)||[]).length}});
  const ok=r.ek&&r.kart.includes('Kına Gecesi')&&r.kart.includes('Konak Bahçesi')&&r.konum&&!r.eski&&r.takvim&&!r.eskiBaslik&&h.length===hs;
  if(!ok) sorun.push(stil+' '+JSON.stringify(r)+' '+h.slice(hs).join('|'));
  process.stdout.write(ok?'.':'X'); if(process.env.AYRINTI) log(stil,JSON.stringify(r));
}
log('\nstil sayisi',liste.length,'SORUN',sorun.length?sorun:'yok');
// 5) kapat → kart yok, veri korunur
await ac(); await p.evaluate(s=>{document.querySelector('input[name="Form.Stil"][value="'+s+'"]').checked=true;},orjStil); await p.uncheck('#Form_EkEtkinlikAcik'); await p.fill('#Form_YaziDegisiklikleri',''); await p.fill('#Form_MekanAdi',''); await p.fill('#Form_Adres',''); await kaydet();
await p.goto(B+'/test',{waitUntil:'networkidle'}); log('kapali: ek kart',await p.$('.ek-etkinlik')!==null,'yol tarifi geri',await p.evaluate(()=>/Yol tarifi al/.test(document.body.textContent)));
await ac(); log('veri korundu:',await p.inputValue('#Form_EkEtkinlikBaslik'),'kutu gizli:',!(await p.isVisible('[data-kutu=ek-etkinlik]')));
log('js hata',h);await b.close()})();

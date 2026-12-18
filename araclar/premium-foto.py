# Premium fotoğraflı sahneler: partial + CSS üretir
import random
import os
OUT=os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '')
T={ # stil: (ad, koyu rgb, toz, odak y%, ışık, zemin, kart, yazi, soluk, vurgu, vurgu_koyu, cizgi, ust, el, altin(3 renk), dugme_yazi, masaustu)
'bagevi':('Bağ Evi','#15110b','#f4dfae','55%','#ffe7b0','#15120c','#211c13','#f5efe2','#c3bba6','#d9bb86','#f1dcae','#30291c','#262014','"Great Vibes", cursive',('#a8823f','#f3dfae','#fffaf0'),'#2a2112','#0e0c08'),
'dagevi':('Karlı Dağ Evi','#040c1a','#ffe2a8','60%','#ffcf86','#071629','#0f2440','#eef4fb','#a7b9cf','#f0c27a','#ffd9a0','#1c3658','#12294a','"Great Vibes", cursive',('#b07a32','#ffe2a8','#fff8e6'),'#2a1d0c','#030b18'),
'teras':('Söz ve Yüzük','#120d0b','#f6dcc8','45%','#ffe6d2','#18120f','#241b17','#f7efe8','#c9b7ac','#e3b9a0','#f6d6c2','#3a2c25','#2a201b','"Great Vibes", cursive',('#a8705a','#f6d6c2','#fff6f0'),'#3a2118','#0f0b09'),
'kinagecesi':('Kırmızı Güller','#050203','#ffd9a0','58%','#ff9a8a','#160407','#25080d','#f8ece6','#c9a8a8','#e2b46c','#f5d49a','#3a1018','#2a0a10','"Great Vibes", cursive',('#a8742e','#f5d49a','#fff6e0'),'#2a0a0e','#0d0204'),
'alay':('Beyaz At','#0d0a06','#ffe2a0','58%','#ffd08a','#130f09','#1f1910','#f6efe2','#c4b8a2','#e6c07a','#f7dca6','#33291a','#262013','"Great Vibes", cursive',('#ad8238','#f7dca6','#fffaf0'),'#2a1d0a','#0c0905'),
'lunapark':('Dönme Dolap','#051318','#ffd2b0','55%','#ff9f7a','#06141a','#0c2229','#eef7f8','#a9c3c8','#ffb08a','#ffd2b8','#173840','#0f2a32','"Great Vibes", cursive',('#d0704a','#ffd2b8','#fff4ec'),'#3a1608','#030d11'),
'bulut':('Pembe Bulutlar','#1d1830','#fff0f4','50%','#ffd6e2','#1c1830','#28223f','#fbf4f8','#c7bfd6','#f4b9c6','#ffd9e2','#3a3254','#2c2646','"Great Vibes", cursive',('#c8788a','#ffd9e2','#fff8fa'),'#3a1a26','#120f20'),
}
css=['/* ---------- Fotoğraflı premium sahneler (premium/foto.py ile üretildi) ---------- */']
for k,(ad,koyu,toz,odak,isik,zem,kart,yazi,soluk,vur,vurk,ciz,ust,el,alt,dy,mas) in T.items():
    r=random.Random(k)
    ix,iy,iw,ih={'lunapark':(-60,240,520,780),'alay':(-133,140,667,1000)}.get(k,(-133,0,667,1000))
    tozlar=''.join(f'<circle class="pr-toz" style="--d:{r.uniform(0,6):.1f}s;--k:{r.uniform(7,13):.1f}s" cx="{r.uniform(0,400):.0f}" cy="{r.uniform(300,1000):.0f}" r="{r.uniform(.6,1.7):.1f}" fill="{toz}"/>' for _ in range(42))
    p=k[:2]+'F'
    svg=f'''@* Premium: {ad}. Gerçek fotoğraf (Unsplash lisansı), yavaş sinematik yaklaşma, ışık tozu. premium/foto.py ile üretildi *@
<svg class="sahne-svg pr-foto" viewBox="0 0 400 1000" preserveAspectRatio="xMidYMax slice" aria-hidden="true">
<defs>
<linearGradient id="{p}Ust" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="{koyu}" stop-opacity=".95"/><stop offset=".3" stop-color="{koyu}" stop-opacity=".8"/><stop offset=".55" stop-color="{koyu}" stop-opacity=".2"/><stop offset=".75" stop-color="{koyu}" stop-opacity="0"/><stop offset="1" stop-color="{koyu}" stop-opacity=".55"/></linearGradient>
<radialGradient id="{p}Vinyet" cx=".5" cy=".55" r=".75"><stop offset=".55" stop-color="#000" stop-opacity="0"/><stop offset="1" stop-color="#000" stop-opacity=".5"/></radialGradient>
<radialGradient id="{p}Isik" cx=".5" cy=".5" r=".5"><stop offset="0" stop-color="{isik}" stop-opacity=".28"/><stop offset="1" stop-color="{isik}" stop-opacity="0"/></radialGradient>
</defs>
<rect width="400" height="1000" fill="{koyu}"/>
<g class="pr-kb"><image href="/premium/{k}.webp" x="{ix}" y="{iy}" width="{iw}" height="{ih}" preserveAspectRatio="xMidYMid slice"/></g>
<ellipse class="pr-nefes" cx="200" cy="700" rx="230" ry="200" fill="url(#{p}Isik)"/>
<rect width="400" height="1000" fill="url(#{p}Ust)"/>
<rect width="400" height="1000" fill="url(#{p}Vinyet)"/>
{tozlar}
</svg>
'''
    open(OUT+f'Pages/Shared/_Premium{k[0].upper()+k[1:]}.cshtml','w').write(svg)
    def rgba(h,a): return f'rgba({int(h[1:3],16)}, {int(h[3:5],16)}, {int(h[5:7],16)}, {a})'
    css.append(f'''/* {ad} */
.sahne-{k} {{ background: {koyu}; }}
.sahne-{k}::after {{ display: none; }}
.stil-{k} {{
    --zemin: {zem}; --kart: {kart}; --yazi: {yazi}; --soluk: {soluk}; --vurgu: {vur}; --vurgu-koyu: {vurk}; --cizgi: {ciz}; --ust: {ust};
    --el: {el}; color-scheme: dark;
    --kagit: radial-gradient(130% 50% at 50% 0%, {ust} 0%, transparent 60%);
    --altin: linear-gradient(105deg, {alt[0]} 0%, {alt[1]} 18%, {alt[2]} 30%, {alt[0]} 46%, {alt[1]} 62%, {alt[0]} 80%, {alt[1]} 100%);
}}
.stil-{k} .sin-ust {{ color: {vurk}; letter-spacing: .34em; }}
.stil-{k} .sin-isimler {{ filter: drop-shadow(0 2px 3px rgba(0, 0, 0, .55)) drop-shadow(0 10px 30px rgba(0, 0, 0, .5)); }}
.stil-{k} .aile-kart, .stil-{k} .akis-oge > div, .stil-{k} .mekan-kart2 {{ background: linear-gradient(160deg, {rgba(ust,.92)}, {rgba(zem,.94)}); box-shadow: 0 20px 50px -30px #000, inset 0 0 0 1px {rgba(vur,.32)}; }}
.stil-{k} .akis-simge {{ background: {kart}; box-shadow: 0 0 0 1px {rgba(vur,.5)}; }}
.stil-{k} .altin-dugme, .stil-{k} .dugme-ana {{ color: {dy}; }}
@media (min-width: 600px) {{ .stil-{k} {{ background: {mas}; }} }}''')
p=OUT+'wwwroot/assets/davetiye-premium.css'; s=open(p).read()
a=s.find('/* ---------- Ortak koyu tema kartları')
if a<0: a=s.find('/* ---------- Fotoğraflı premium sahneler')
s=s[:a].rstrip()+'\n\n'+'\n'.join(css)+'\n'
open(p,'w').write(s)
print('ok')

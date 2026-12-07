# Kullanım: python3 araclar/sahne-uret.py  → Pages/Shared/_Sahne*.cshtml dosyalarını yeniden üretir
# Sahne SVG'leri üretir (viewBox 400x1400): _SahneAraba, _SahneBalon, _SahneBogaz
import math, random
import os
OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'Pages', 'Shared') + os.sep
def f(v): return f'{v:.1f}'.rstrip('0').rstrip('.')
HEAD = '<svg class="sahne-svg" viewBox="0 0 400 1400" preserveAspectRatio="xMidYMax slice" aria-hidden="true">'

# ======================= GELİN ARABASI =======================
def araba():
    random.seed(7)
    H = 900  # ufuk / kaybolma noktası
    def cx(z): return 206 + 58 * math.sin(z * 0.33 + 0.4) / (z ** 0.55) - 30 / z
    def sy(z): return H + 500 / z
    def hw(z): return 150 / z
    zs = [1 + i * 0.05 for i in range(0, 20)] + [2 + i * 0.25 for i in range(0, 32)] + [10 + i * 1.5 for i in range(0, 21)]
    o = [HEAD, '<defs>',
         '<linearGradient id="aGokUst" gradientUnits="userSpaceOnUse" x1="0" y1="0" x2="0" y2="700"><stop offset="0" stop-color="#121a40"/><stop offset="1" stop-color="#1d2754"/></linearGradient>',
         '<linearGradient id="aGok" gradientUnits="userSpaceOnUse" x1="0" y1="0" x2="0" y2="650"><stop offset="0" stop-color="#1d2754"/><stop offset=".3" stop-color="#5b4677"/><stop offset=".56" stop-color="#d9786b"/><stop offset=".8" stop-color="#ffb46e"/><stop offset="1" stop-color="#ffe0a3"/></linearGradient>',
         '<radialGradient id="aParilti"><stop offset="0" stop-color="#fff4cc" stop-opacity=".95"/><stop offset=".3" stop-color="#ffd38a" stop-opacity=".5"/><stop offset="1" stop-color="#ffb070" stop-opacity="0"/></radialGradient>',
         '<linearGradient id="aDeniz" gradientUnits="userSpaceOnUse" x1="0" y1="600" x2="0" y2="820"><stop offset="0" stop-color="#ffc98a"/><stop offset=".35" stop-color="#d8866a"/><stop offset="1" stop-color="#3f5375"/></linearGradient>',
         '<linearGradient id="aToprak" gradientUnits="userSpaceOnUse" x1="0" y1="620" x2="0" y2="1200"><stop offset="0" stop-color="#7d6a52"/><stop offset=".25" stop-color="#4f5a35"/><stop offset="1" stop-color="#1f2a17"/></linearGradient>',
         '<linearGradient id="aYol" gradientUnits="userSpaceOnUse" x1="0" y1="900" x2="0" y2="1400"><stop offset="0" stop-color="#ffd9a6"/><stop offset=".18" stop-color="#b8937a"/><stop offset=".55" stop-color="#6e5d55"/><stop offset="1" stop-color="#3b3431"/></linearGradient>',
         '<linearGradient id="aParlak" gradientUnits="userSpaceOnUse" x1="0" y1="900" x2="0" y2="1400"><stop offset="0" stop-color="#ffe3b0" stop-opacity=".9"/><stop offset=".5" stop-color="#ffc98a" stop-opacity=".25"/><stop offset="1" stop-color="#ffc98a" stop-opacity="0"/></linearGradient>',
         '<linearGradient id="aGovde" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#fffaf0"/><stop offset=".6" stop-color="#efe4cf"/><stop offset="1" stop-color="#cdbd9f"/></linearGradient>',
         '<linearGradient id="aCam" x1="0" y1="0" x2="1" y2="1"><stop offset="0" stop-color="#6b7488"/><stop offset=".45" stop-color="#2c3240"/><stop offset=".55" stop-color="#4a5266"/><stop offset="1" stop-color="#1e222c"/></linearGradient>',
         '<linearGradient id="aKrom" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#ffffff"/><stop offset=".5" stop-color="#9aa0a8"/><stop offset="1" stop-color="#e6e8ea"/></linearGradient>',
         '<radialGradient id="aFener"><stop offset="0" stop-color="#fff3c8"/><stop offset=".35" stop-color="#ffcf6e" stop-opacity=".8"/><stop offset="1" stop-color="#ff9a3c" stop-opacity="0"/></radialGradient>',
         '<g id="aCicek"><circle r="5" fill="#fffaf3"/><circle r="5" cx="4" cy="-2" fill="#fbe3e6"/><circle r="4.5" cx="-3.5" cy="-3" fill="#fff"/><circle r="1.8" cx=".5" cy="-1.5" fill="#f2c27a"/></g>',
         '</defs>']
    o.append('<rect y="-300" width="400" height="1000" fill="url(#aGokUst)"/><g transform="translate(0 260)">')
    o.append('<rect y="-300" width="400" height="960" fill="url(#aGok)"/>')
    # bulutlar
    for (x, y, s, op) in [(60, 300, 1.2, .35), (300, 380, 1, .3), (150, 450, .8, .4), (340, 210, .9, .22), (40, 520, .7, .35)]:
        o.append(f'<g class="s-bulut" style="--k:{random.uniform(18,30):.0f}s" opacity="{op}" fill="#ffc1a8"><ellipse cx="{x}" cy="{y}" rx="{70*s:.0f}" ry="{9*s:.0f}"/><ellipse cx="{x+20*s:.0f}" cy="{y-7*s:.0f}" rx="{40*s:.0f}" ry="{8*s:.0f}"/></g>')
    o.append('<circle cx="270" cy="612" r="230" fill="url(#aParilti)" class="s-nabiz"/>')
    o.append('<path d="M0 612C40 596 70 604 110 590s70 6 100 14c30 6 60-10 100-4 40 6 60 10 90 2v40H0z" fill="#8a5a6e" opacity=".75"/>')
    o.append('<circle cx="270" cy="606" r="34" fill="#fff1c2"/>')
    o.append('<rect y="610" width="400" height="220" fill="url(#aDeniz)"/>')
    # güneş yansıması
    for i in range(16):
        y = 614 + i * 9 + i * i * .35
        w = 40 - i * 1.6 + random.uniform(-4, 4)
        o.append(f'<rect class="s-yakamoz" style="--d:{random.uniform(0,2):.2f}s" x="{270-w/2+random.uniform(-6,6):.1f}" y="{y:.1f}" width="{w:.1f}" height="{1.6+i*.12:.1f}" rx="1" fill="#fff3cc" opacity="{.85-i*.04:.2f}"/>')
    # kara: solda tepe, yol platosu
    o.append('<path d="M0 596C60 600 120 618 190 636 270 652 330 690 400 770V1400H0z" fill="url(#aToprak)"/>')
    o.append('<path d="M0 596C40 598 80 606 120 616 90 640 50 650 0 660z" fill="#6a5440" opacity=".7"/>')
    # selviler (sol tepe)
    for (x, y, h) in [(18, 640, 70), (44, 652, 54), (70, 664, 40), (96, 672, 30), (128, 676, 22), (10, 700, 96)]:
        o.append(f'<path d="M{x} {y}c-{h*.12:.1f}-{h*.35:.1f}-{h*.1:.1f}-{h*.8:.1f} 0-{h:.1f} {h*.1:.1f} {h*.2:.1f} {h*.12:.1f} {h*.65:.1f} 0 {h:.1f}z" fill="#24301b"/>')
    o.append('</g>')
    # yol kenar şeritleri: taş duvar (dış), yol
    L = [(cx(z) - hw(z), sy(z)) for z in zs]
    R = [(cx(z) + hw(z), sy(z)) for z in zs]
    duvarL = [(x - 14 / (1 if True else 1) / z, y) for (x, y), z in zip(L, zs)]
    def poly(a, b): return 'M' + ' L'.join(f'{f(x)} {f(y)}' for x, y in a + b[::-1]) + 'Z'
    o.append(f'<path d="{poly([(x - 22/z, y) for (x, y), z in zip(L, zs)], L)}" fill="#cdb79a"/>')
    o.append(f'<path d="{poly(R, [(x + 22/z, y) for (x, y), z in zip(R, zs)])}" fill="#cdb79a"/>')
    o.append(f'<path d="{poly(L, R)}" fill="url(#aYol)"/>')
    # ıslak parlaklık şeridi
    o.append(f'<path d="{poly([(cx(z) - hw(z)*.35, sy(z)) for z in zs], [(cx(z) + hw(z)*.35, sy(z)) for z in zs])}" fill="url(#aParlak)"/>')
    # yol merkez çizgisi (yürünecek yol)
    merkez = 'M' + ' L'.join(f'{f(cx(z))} {f(sy(z))}' for z in [1.15] + zs[3:])
    o.append(f'<path id="aYolMerkez" d="{merkez}" fill="none" stroke="none"/>')
    # yerdeki yapraklar
    for _ in range(170):
        z = math.exp(random.uniform(0, math.log(30)))
        x = cx(z) + random.uniform(-.85, .85) * hw(z); y = sy(z) + random.uniform(-4, 4) / z
        r = 3.2 / z
        o.append(f'<ellipse cx="{x:.1f}" cy="{y:.1f}" rx="{r:.2f}" ry="{r*.55:.2f}" fill="{random.choice(["#fff8ef","#fbe1e4","#ffffff","#f7d9c4"])}" opacity=".9"/>')
    # kenar çalıları + çiçekler + fenerler (uzaktan yakına çiz)
    yakinlar = []
    for z in [26, 19, 14, 10.5, 8, 6.2, 4.8, 3.7, 2.9, 2.3, 1.85, 1.5, 1.22]:
        for taraf in (-1, 1):
            x = cx(z) + taraf * (hw(z) + 30 / z); y = sy(z)
            s = 1 / z
            g = [f'<g transform="translate({x:.1f} {y:.1f}) scale({s*1.6:.3f})">']
            g.append('<ellipse cx="0" cy="-10" rx="34" ry="22" fill="#3d5a2c"/><ellipse cx="-14" cy="-22" rx="20" ry="16" fill="#4f7136"/><ellipse cx="14" cy="-20" rx="18" ry="15" fill="#466a31"/>')
            for _ in range(9):
                g.append(f'<use href="#aCicek" x="{random.uniform(-28,28):.0f}" y="{random.uniform(-36,-4):.0f}"/>')
            g.append('</g>')
            yakinlar.append((z, ''.join(g)))
        if z in (19, 10.5, 6.2, 3.7, 2.3, 1.5):
            for taraf in (-1, 1):
                x = cx(z) + taraf * (hw(z) + 12 / z); y = sy(z); s = 1 / z
                yakinlar.append((z - .01, f'<g transform="translate({x:.1f} {y:.1f}) scale({s:.3f})"><rect x="-3" y="-120" width="6" height="120" fill="#2d2a28"/><rect x="-11" y="-150" width="22" height="30" rx="4" fill="#3a3430"/><circle cy="-135" r="48" fill="url(#aFener)" class="s-fener"/><rect x="-7" y="-146" width="14" height="22" rx="3" fill="#ffe6a6"/></g>'))
    yakinlar.sort(key=lambda t: -t[0])
    uzak = [g for z, g in yakinlar if z > 5]
    yakin = [g for z, g in yakinlar if z <= 5]
    o += uzak
    # çiçek kemeri (z=5.4): araba geçince arabanın önüne gelir
    za = 5.4; xa = cx(za); ya = sy(za); r = hw(za) + 8
    kemer = [f'<g id="aKemer" data-z="{za}">']
    kemer.append(f'<path d="M{xa-r:.1f} {ya:.1f}V{ya-r*.9:.1f}A{r:.1f} {r*1.05:.1f} 0 0 1 {xa+r:.1f} {ya-r*.9:.1f}V{ya:.1f}" fill="none" stroke="#6b5a45" stroke-width="2.2"/>')
    for i in range(64):
        a = math.pi * i / 63
        x = xa - math.cos(a) * r; y = ya - r * .9 - math.sin(a) * r * 1.05
        kemer.append(f'<circle cx="{x+random.uniform(-2,2):.1f}" cy="{y+random.uniform(-2,2):.1f}" r="{random.uniform(2.2,3.6):.1f}" fill="{random.choice(["#fffaf3","#fbe3e6","#ffffff","#5d7a45","#f6d2d6"])}"/>')
    for i in range(18):
        for taraf in (-1, 1):
            kemer.append(f'<circle cx="{xa+taraf*r+random.uniform(-3,3):.1f}" cy="{ya - i*r*.05:.1f}" r="{random.uniform(2,3.3):.1f}" fill="{random.choice(["#fffaf3","#fbe3e6","#5d7a45"])}"/>')
    kemer.append('</g>')
    # araba (arkadan): kök noktası tekerlek teması
    car = ['<g id="aAraba" class="s-araba" transform="translate(200 1170) scale(.54)">',
           '<g class="s-kurdele"><path d="M-40 -18c-10 30-30 50-60 70M40 -18c10 30 34 46 58 72" fill="none" stroke="#fff" stroke-width="3" stroke-linecap="round" opacity=".85"/></g>',
           '<ellipse cy="2" rx="112" ry="13" fill="#000" opacity=".35"/>',
           '<rect x="-92" y="-30" width="34" height="32" rx="9" fill="#1b1b1d"/><rect x="58" y="-30" width="34" height="32" rx="9" fill="#1b1b1d"/>',
           '<ellipse cx="-74" cy="-50" rx="30" ry="36" fill="url(#aGovde)"/><ellipse cx="74" cy="-50" rx="30" ry="36" fill="url(#aGovde)"/>',
           '<path d="M-100 -26C-102 -62-92-78-68-82H68C92-78 102-62 100-26Q100-16 90-16H-90Q-100-16-100-26z" fill="url(#aGovde)"/>',
           '<path d="M-64 -80C-60 -118-42-132 0-134 42-132 60-118 64-80z" fill="url(#aGovde)"/>',
           '<path d="M-48 -86C-44 -110-30-121 0-122 30-121 44-110 48-86z" fill="url(#aCam)"/>',
           '<path d="M-30 -116l10 26M12 -121l14 32" stroke="#fff" stroke-width="3" opacity=".18"/>',
           '<path d="M-74 -64Q0 -56 74 -64" fill="none" stroke="#c7b694" stroke-width="1.5"/>',
           '<circle cx="-84" cy="-52" r="16" fill="#ff4a3a" opacity=".35" class="s-stop"/><circle cx="84" cy="-52" r="16" fill="#ff4a3a" opacity=".35" class="s-stop"/>',
           '<circle cx="-84" cy="-52" r="7" fill="#c1121f"/><circle cx="84" cy="-52" r="7" fill="#c1121f"/>',
           '<rect x="-98" y="-30" width="196" height="9" rx="4.5" fill="url(#aKrom)"/>',
           '<rect x="-31" y="-46" width="62" height="14" rx="2" fill="#fff" stroke="#9a9a9a" stroke-width=".8"/>',
           '<text y="-36.2" text-anchor="middle" font-family="Montserrat, Arial, sans-serif" font-size="7.2" font-weight="600" letter-spacing=".6" fill="#2f2f2f">JUST MARRIED</text>',
           '<g transform="translate(0 -78)">',
           '<ellipse cx="-22" cy="2" rx="16" ry="5" fill="#5d7a45" transform="rotate(-18 -22 2)"/><ellipse cx="22" cy="2" rx="16" ry="5" fill="#5d7a45" transform="rotate(18 22 2)"/><ellipse cx="-30" cy="-2" rx="10" ry="3.5" fill="#7a9a5c" transform="rotate(-30 -30 -2)"/><ellipse cx="30" cy="-2" rx="10" ry="3.5" fill="#7a9a5c" transform="rotate(30 30 -2)"/>']
    random.seed(3)
    for _ in range(26):
        car.append(f'<use href="#aCicek" x="{random.gauss(0,11):.1f}" y="{random.uniform(-10,4):.1f}" transform="scale({random.uniform(.9,1.3):.2f})"/>')
    car += ['</g>', '<path d="M-10 -72c-20 10-40 30-50 52M10 -72c20 10 40 30 50 52" fill="none" stroke="#f3b6c0" stroke-width="2.4" stroke-linecap="round"/>', '</g>']
    o.append('<g id="aOnPlan">')
    o.append(''.join(car))
    o.append(''.join(kemer))
    o.append('</g>')
    o.append('<g id="aIz"></g>')
    o += yakin
    o.append('</svg>')
    return '\n'.join(o)

# ======================= KAPADOKYA BALONLARI =======================
def balon():
    random.seed(21)
    o = [HEAD, '<defs>',
         '<linearGradient id="bGok" gradientUnits="userSpaceOnUse" x1="0" y1="0" x2="0" y2="1040"><stop offset="0" stop-color="#2a3a78"/><stop offset=".32" stop-color="#6e72ab"/><stop offset=".58" stop-color="#e79a95"/><stop offset=".8" stop-color="#ffc9a0"/><stop offset="1" stop-color="#ffe7c2"/></linearGradient>',
         '<radialGradient id="bGunes"><stop offset="0" stop-color="#fff7d6"/><stop offset=".25" stop-color="#ffe2a0" stop-opacity=".8"/><stop offset="1" stop-color="#ffb685" stop-opacity="0"/></radialGradient>',
         '<linearGradient id="bKaya" x1="0" y1="0" x2="1" y2="0"><stop offset="0" stop-color="#e9c3a5"/><stop offset=".55" stop-color="#d4a083"/><stop offset="1" stop-color="#a8705a"/></linearGradient>',
         '<linearGradient id="bKaya2" x1="0" y1="0" x2="1" y2="0"><stop offset="0" stop-color="#f3d6bd"/><stop offset=".6" stop-color="#e2b89c"/><stop offset="1" stop-color="#c08a72"/></linearGradient>',
         '<clipPath id="bZarf"><path d="M0-118C-44-118-62-84-62-58c0 30 30 56 46 74h32C32-2 62-28 62-58c0-26-18-60-62-60z"/></clipPath>',
         '</defs>',
         '<rect width="400" height="1400" fill="url(#bGok)"/>']
    # yıldızlar (üstte sönen)
    for _ in range(40):
        o.append(f'<circle cx="{random.uniform(0,400):.0f}" cy="{random.uniform(0,300):.0f}" r="{random.uniform(.4,1.2):.1f}" fill="#fff" opacity="{random.uniform(.3,.8):.2f}" class="s-yildiz" style="--d:{random.uniform(0,3):.1f}s"/>')
    o.append('<circle cx="300" cy="1010" r="260" fill="url(#bGunes)" class="s-nabiz"/><circle cx="300" cy="1012" r="34" fill="#fff4d0" class="s-gunes"/>')
    # sıradağlar
    o.append('<path d="M0 1010c40-14 80-30 130-22s90 18 140 8 90-24 130-14v60H0z" fill="#b98a9a" opacity=".55"/>')
    o.append('<path d="M0 1030c50-10 100-4 150 4s110-14 160-10 70 10 90 6v60H0z" fill="#c99a96" opacity=".7"/>')
    # peribacaları: 4 sıra, uzaktan yakına
    for sira, (y0, n, s, renk, gol) in enumerate([(1060, 14, .45, 'url(#bKaya2)', .55), (1120, 10, .7, 'url(#bKaya2)', .7), (1210, 8, 1.0, 'url(#bKaya)', .85), (1320, 6, 1.45, 'url(#bKaya)', 1)]):
        o.append(f'<path d="M0 {y0}c60-{8*s:.0f} 120 {6*s:.0f} 200-{4*s:.0f}s140 {8*s:.0f} 200-{2*s:.0f}V1400H0z" fill="{renk}" opacity="{gol}"/>')
        xs = sorted(random.uniform(-10, 410) for _ in range(n))
        for x in xs:
            h = random.uniform(60, 130) * s; w = random.uniform(22, 36) * s; yb = y0 + random.uniform(-6, 18) * s
            o.append(f'<g opacity="{gol}"><path d="M{x-w:.1f} {yb:.1f}C{x-w*.7:.1f} {yb-h*.5:.1f} {x-w*.35:.1f} {yb-h*.92:.1f} {x:.1f} {yb-h:.1f}C{x+w*.35:.1f} {yb-h*.92:.1f} {x+w*.7:.1f} {yb-h*.5:.1f} {x+w:.1f} {yb:.1f}z" fill="{renk}"/>'
                     f'<path d="M{x-w*.42:.1f} {yb-h*.86:.1f}Q{x:.1f} {yb-h*1.22:.1f} {x+w*.42:.1f} {yb-h*.86:.1f}Q{x:.1f} {yb-h*.78:.1f} {x-w*.42:.1f} {yb-h*.86:.1f}z" fill="#7b4a3c"/>'
                     + (f'<rect x="{x-2.5*s:.1f}" y="{yb-h*.45:.1f}" width="{5*s:.1f}" height="{7*s:.1f}" rx="{2.5*s:.1f}" fill="#5a3328" opacity=".7"/>' if random.random() < .6 else '') + '</g>')
    # balonlar
    renkler = [('#e63946', '#ffd166'), ('#3a86ff', '#ffffff'), ('#ff8fab', '#ffe5ec'), ('#2a9d8f', '#e9c46a'), ('#f77f00', '#fcbf49'), ('#8338ec', '#ffbe0b'), ('#ef476f', '#118ab2'), ('#06d6a0', '#ffffff'), ('#ffb703', '#fb8500')]
    # (x, son y, ölçek, renk, gecikme, süre)
    yer = [(40, 470, .3, 1, .4, 7.5), (362, 440, .28, 3, .9, 8), (318, 720, .5, 4, .2, 7), (78, 790, .55, 6, 1.1, 7.2), (360, 900, .4, 7, .6, 7.6), (30, 960, .34, 2, 1.4, 7.8), (262, 1000, .26, 5, 1.8, 8.2), (140, 1030, .2, 8, 2.1, 8.6), (200, 900, 1.0, 0, 0, 6.6)]
    for i, (x, y, s, ri, d, t) in enumerate(yer):
        c1, c2 = renkler[ri]
        dy = 1330 - y + random.uniform(0, 40)
        serit = ''.join(f'<rect x="{-62 + k*15.5:.1f}" y="-120" width="7.75" height="140" fill="{c2}"/>' for k in range(8))
        o.append(f'<g class="s-yuksel" style="--dy:{dy:.0f}px;--d:{d}s;--t:{t}s"><g transform="translate({x} {y}) scale({s})"><g class="s-salla" style="--k:{random.uniform(4,6):.1f}s">'
                 f'<g clip-path="url(#bZarf)"><rect x="-64" y="-120" width="128" height="140" fill="{c1}"/>{serit}<rect x="-64" y="-120" width="128" height="140" fill="url(#bGolge{i})"/></g>'
                 f'<path d="M-16 16L-10 34M16 16L10 34M0 16V34" stroke="#5a3a2a" stroke-width="1.5"/>'
                 f'<ellipse cy="30" rx="9" ry="6" fill="#ffb347" class="s-alev"/>'
                 f'<rect x="-11" y="34" width="22" height="16" rx="2.5" fill="#8a5a3b"/><path d="M-11 39h22" stroke="#6b4329" stroke-width="1.5"/>'
                 f'</g></g></g>')
        o.insert(o.index('</defs>'), f'<radialGradient id="bGolge{i}" cx=".35" cy=".3" r=".8"><stop offset="0" stop-color="#fff" stop-opacity=".35"/><stop offset=".5" stop-color="#fff" stop-opacity="0"/><stop offset="1" stop-color="#000" stop-opacity=".35"/></radialGradient>')
    o.append('</svg>')
    return '\n'.join(o)

# ======================= BOĞAZ GECESİ =======================
def bogaz():
    random.seed(5)
    o = [HEAD, '<defs>',
         '<linearGradient id="cGokUst" gradientUnits="userSpaceOnUse" x1="0" y1="0" x2="0" y2="1080"><stop offset="0" stop-color="#040922"/><stop offset=".6" stop-color="#16224f"/><stop offset=".88" stop-color="#3a3b70"/><stop offset="1" stop-color="#7a5480"/></linearGradient>',
         '<linearGradient id="cGok" gradientUnits="userSpaceOnUse" x1="0" y1="0" x2="0" y2="780"><stop offset="0" stop-color="#040922"/><stop offset=".55" stop-color="#16224f"/><stop offset=".85" stop-color="#3a3b70"/><stop offset="1" stop-color="#7a5480"/></linearGradient>',
         '<linearGradient id="cSu" gradientUnits="userSpaceOnUse" x1="0" y1="770" x2="0" y2="1400"><stop offset="0" stop-color="#2a2f62"/><stop offset=".4" stop-color="#121a42"/><stop offset="1" stop-color="#050a1e"/></linearGradient>',
         '<radialGradient id="cAy"><stop offset=".5" stop-color="#fff8e1"/><stop offset=".56" stop-color="#ffe9b0" stop-opacity=".6"/><stop offset="1" stop-color="#ffe9b0" stop-opacity="0"/></radialGradient>',
         '<radialGradient id="cIsik"><stop offset="0" stop-color="#ffe9a8"/><stop offset="1" stop-color="#ffb347" stop-opacity="0"/></radialGradient>',
         '</defs>',
         '<rect width="400" height="1120" fill="url(#cGokUst)"/>']
    for k in range(3):
        g = [f'<g class="s-pirilti" style="--d:{k*1.1}s">']
        for _ in range(45):
            g.append(f'<circle cx="{random.uniform(0,400):.0f}" cy="{random.uniform(0,900):.0f}" r="{random.uniform(.5,1.4):.1f}" fill="#fff"/>')
        o.append(''.join(g) + '</g>')
    o.append('<circle cx="352" cy="300" r="50" fill="url(#cAy)"/><circle cx="352" cy="300" r="21" fill="#fff8e1"/><circle cx="344" cy="294" r="3.5" fill="#efe4c4"/><circle cx="358" cy="308" r="2.5" fill="#efe4c4"/>')
    # havai fişekler
    for (x, y, r, renk, d) in [(96, 720, 56, '#ffd166', 0), (300, 690, 48, '#ff8fab', .9), (200, 790, 36, '#9bf6ff', 1.7), (44, 560, 30, '#cdb4ff', 2.4), (360, 580, 30, '#ffd166', 3.1), (150, 640, 26, '#ff8fab', 3.8)]:
        cizgi = ''.join(f'<path d="M{math.cos(a)*r*.25:.1f} {math.sin(a)*r*.25:.1f}L{math.cos(a)*r:.1f} {math.sin(a)*r:.1f}"/>' for a in [i*math.pi/12 for i in range(24)])
        nokta = ''.join(f'<circle cx="{math.cos(a)*r*1.08:.1f}" cy="{math.sin(a)*r*1.08:.1f}" r="1.8"/>' for a in [i*math.pi/12 for i in range(24)])
        o.append(f'<g transform="translate({x} {y})"><g class="s-havai" style="--d:{d}s" stroke="{renk}" fill="{renk}" stroke-width="1.6" stroke-linecap="round">{cizgi}{nokta}</g></g>')
    # tepeler ve şehir ışıkları (sahne 300 aşağıda)
    o.append('<g transform="translate(0 300)">')
    o.append('<path d="M0 640c30-6 60-24 100-26s70 20 110 34 50 40 60 122H0z" fill="#0d1230"/>')
    o.append('<path d="M400 660c-40-8-80-30-120-24s-60 30-80 46-20 60-20 98h220z" fill="#0b102b"/>')
    # cami silueti (sol tepe)
    o.append('<g fill="#0d1230"><path d="M42 616a26 22 0 0 1 52 0z"/><rect x="38" y="614" width="60" height="26"/><path d="M28 640v-62l3-8 3 8v62z"/><path d="M104 640v-62l3-8 3 8v62z"/><rect x="66" y="582" width="2" height="12"/></g>')
    for _ in range(140):
        if random.random() < .5:
            x = random.uniform(0, 250); ytop = 640 - 26 * math.exp(-((x-100)/90)**2) + (x/250)**3*0
            y = random.uniform(max(ytop, 630) + 4, 770)
        else:
            x = random.uniform(180, 400); y = random.uniform(660 + 20 * (1 - (x-180)/220), 770)
        o.append(f'<circle cx="{x:.0f}" cy="{y:.0f}" r="{random.uniform(.7,1.6):.1f}" fill="{random.choice(["#ffd98a","#ffe7b5","#fff2d0","#ffc66b"])}" opacity="{random.uniform(.5,1):.2f}"/>')
    # su
    o.append('<rect y="770" width="400" height="630" fill="url(#cSu)"/>')
    # köprü
    o.append('<g class="s-kopru">')
    o.append('<path d="M-10 712H410" stroke="#1d2450" stroke-width="7"/><path d="M-10 716H410" stroke="#0a0f28" stroke-width="3"/>')
    for x in (66, 334):
        o.append(f'<path d="M{x-7} 776V548h4v164h6V548h4v228" fill="#151b40" stroke="#151b40" stroke-width="2"/><path d="M{x-7} 600h14M{x-7} 660h14" stroke="#151b40" stroke-width="3"/>')
    def kat(x0, y0, x1, y1, sark):
        return [(x0 + (x1-x0)*t, y0 + (y1-y0)*t + sark*4*t*(1-t)) for t in [i/60 for i in range(61)]]
    kablolar = [kat(66, 552, 334, 552, 150), kat(-60, 690, 66, 552, -10), kat(334, 552, 460, 690, -10)]
    for k in kablolar:
        o.append('<path d="M' + ' L'.join(f'{x:.1f} {y:.1f}' for x, y in k) + '" fill="none" stroke="#2a3366" stroke-width="1.6"/>')
        for x, y in k[::3]:
            if 0 < x < 400 and y < 708:
                o.append(f'<path d="M{x:.1f} {y:.1f}V712" stroke="#1f2758" stroke-width=".6"/>')
    isiklar = [p for k in kablolar for p in k[::2] if 0 < p[0] < 400]
    o.append('<g class="s-led">' + ''.join(f'<circle cx="{x:.1f}" cy="{y:.1f}" r="1.7" style="--i:{i}"/>' for i, (x, y) in enumerate(isiklar)) + '</g>')
    o.append('<g fill="#ffe9a8">' + ''.join(f'<circle cx="{x}" cy="711" r="1.3"/>' for x in range(0, 401, 12)) + '</g>')
    o.append('</g>')
    # yansımalar
    for _ in range(70):
        x = random.uniform(0, 400); y = random.uniform(790, 1100); w = random.uniform(3, 18)
        o.append(f'<rect class="s-yakamoz" style="--d:{random.uniform(0,2):.1f}s" x="{x:.0f}" y="{y:.0f}" width="{w:.0f}" height="1.3" rx=".6" fill="{random.choice(["#ffd98a","#c9a7ff","#8fd3ff"])}" opacity="{random.uniform(.25,.6):.2f}"/>')
    for i in range(18):
        y = 800 + i * 18; w = 50 - i * 2.2
        o.append(f'<rect class="s-yakamoz" style="--d:{i*.13:.2f}s" x="{318-w/2+random.uniform(-6,6):.0f}" y="{y}" width="{w:.0f}" height="2" rx="1" fill="#fff4d0" opacity="{.7-i*.03:.2f}"/>')
    # vapur
    pencere = ''.join(f'<rect x="{-78+i*13}" y="-44" width="8" height="7" rx="1.5" fill="#ffd77a"/>' for i in range(12)) + ''.join(f'<rect x="{-58+i*13}" y="-64" width="8" height="7" rx="1.5" fill="#ffe39a"/>' for i in range(9))
    o.append('</g>')
    o.append('<g class="s-vapur"><g transform="translate(0 1250) scale(1.15)">'
             '<path d="M-150 6c40 4 80 6 120 4M-150 -4c50 6 90 6 130 2" stroke="#cfe3ff" stroke-width="1.5" fill="none" opacity=".5" class="s-iz"/>'
             '<path d="M-100 -30H110L96 -4H-88z" fill="#f4f1ea"/><path d="M-88 -4H96L90 4H-84z" fill="#1a1a1a"/>'
             '<rect x="-84" y="-52" width="164" height="22" rx="3" fill="#f4f1ea"/><rect x="-64" y="-72" width="124" height="20" rx="3" fill="#ebe6dc"/>'
             + pencere +
             '<path d="M12 -72v-26h16v26z" fill="#f4f1ea"/><rect x="12" y="-100" width="16" height="6" fill="#1a1a1a"/>'
             '<path d="M-58 -72V-96M-58 -96l14 4-14 4" stroke="#bbb" stroke-width="1.2" fill="#c1121f"/>'
             '<g opacity=".35"><rect x="-90" y="10" width="190" height="3" fill="#ffd77a"/><rect x="-70" y="18" width="150" height="2" fill="#ffd77a"/><rect x="-50" y="25" width="110" height="1.5" fill="#ffd77a"/></g>'
             '</g></g>')
    o.append('</svg>')
    return '\n'.join(o)

for ad, fn in (('Araba', araba), ('Balon', balon), ('Bogaz', bogaz)):
    s = fn()
    s = s.replace('@', '@@')
    open(OUT + f'_Sahne{ad}.cshtml', 'w', encoding='utf-8').write('@* Otomatik üretildi (sahne illüstrasyonu) *@\n' + s + '\n')
    print(ad, len(s) // 1024, 'KB')

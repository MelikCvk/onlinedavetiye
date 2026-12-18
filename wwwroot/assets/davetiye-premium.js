/* ÇevikPos Online Davetiye — Premium deneyimleri (yalnızca premium düzenlerde yüklenir)
   hikaye: hikâye modu · nabiz: basılı tut kalp atışı · mozaik: anı mozaiği · karanlikoda: banyo
   harita: yollarımız kesişti · derinlik: telefonu eğ · sinema: kaydırdıkça film · video: video kapak */
(function () {
    'use strict';

    var govde = document.body;
    var stil = (govde.className.match(/\bstil-([a-z]+)/) || [])[1] || '';
    var az = window.matchMedia && window.matchMedia('(prefers-reduced-motion: reduce)').matches;
    var zarf = document.querySelector('[data-zarf]');
    var P = window.DavetiyePerde;
    var perdeAcik = !!(zarf && !zarf.hidden && P);
    var dugme = perdeAcik ? zarf.querySelector('[data-zarf-ac]') : null;

    function sinirla(v, a, b) { return v < a ? a : v > b ? b : v; }
    function yumusak(t) { return t < .5 ? 4 * t * t * t : 1 - Math.pow(-2 * t + 2, 3) / 2; }
    function cikis(t) { return 1 - Math.pow(1 - t, 3); }

    // Davetiye açıldığında (body.acildi) bir kez çalıştır
    function acilinca(fn) {
        if (govde.classList.contains('acildi')) { fn(true); return; }
        var g = new MutationObserver(function () {
            if (govde.classList.contains('acildi')) { g.disconnect(); fn(false); }
        });
        g.observe(govde, { attributes: true, attributeFilter: ['class'] });
    }

    /* ================= Açılışlar (perde bekler, deneyim bitince kapanır) ================= */

    function hikaye() {
        var hk = zarf.querySelector('[data-hikaye]');
        if (!hk) return false;
        var kareler = hk.querySelectorAll('.hk-kare');
        var cubuklar = hk.querySelectorAll('.hk-cubuklar b');
        var i = -1, gecen = 0, onceki = 0, dur = false, bitti = false, raf = 0, basma = 0, uzunBasma = false;
        function goster(n) {
            if (bitti) return;
            if (n >= kareler.length) { bitir(); return; }
            i = Math.max(0, n); gecen = 0;
            kareler.forEach(function (k, j) { k.classList.toggle('aktif', j === i); });
            cubuklar.forEach(function (c, j) { c.style.transform = 'scaleX(' + (j < i ? 1 : 0) + ')'; });
        }
        function kare(t) {
            if (bitti) return;
            if (!dur && !document.hidden) gecen += Math.min(100, t - onceki);
            onceki = t;
            var sure = i === kareler.length - 1 ? 5200 : 4400;
            var p = Math.min(1, gecen / sure);
            if (cubuklar[i]) cubuklar[i].style.transform = 'scaleX(' + p + ')';
            if (p >= 1) goster(i + 1);
            raf = requestAnimationFrame(kare);
        }
        function bitir() {
            if (bitti) return;
            bitti = true; cancelAnimationFrame(raf);
            P.kapat(1000);
        }
        hk.addEventListener('pointerdown', function (e) {
            if (e.target.closest('[data-hk-atla]')) return;
            dur = true; uzunBasma = false; basma = performance.now();
            hk.classList.add('durdu');
        });
        ['pointerup', 'pointercancel', 'pointerleave'].forEach(function (o) {
            hk.addEventListener(o, function () {
                if (!dur) return;
                dur = false; hk.classList.remove('durdu');
                uzunBasma = performance.now() - basma > 280;
            });
        });
        hk.addEventListener('click', function (e) {
            if (e.target.closest('[data-hk-atla]')) { bitir(); return; }
            var b = e.target.closest('[data-hk]');
            if (!b) return;
            if (uzunBasma) { uzunBasma = false; return; }   // basılı tutup bırakmak durdurur, ilerletmez
            goster(i + parseInt(b.getAttribute('data-hk'), 10));
        });
        document.addEventListener('keydown', function (e) {
            if (hk.hidden || bitti) return;
            if (e.key === 'ArrowRight') goster(i + 1);
            else if (e.key === 'ArrowLeft') goster(i - 1);
            else if (e.key === 'Escape') bitir();
        });
        dugme.addEventListener('click', function () {
            if (i >= 0) return;
            P.cal(); P.ac();
            hk.hidden = false;
            goster(0);
            requestAnimationFrame(function (t) { hk.classList.add('acik'); onceki = t; raf = requestAnimationFrame(kare); });
            var atla = hk.querySelector('[data-hk-atla]');
            if (atla) atla.focus({ preventScroll: true });
        });
        return true;
    }

    function nabiz() {
        var SURE = 1700;
        var p = 0, basili = false, tamam = false, son = performance.now(), evre = 0, titre = 0, kalpVurdu = false;
        var kalp = dugme.querySelector('.nb-kalp');
        var ekg = zarf.querySelector('.nb-ekg path');
        var titresim = navigator.vibrate ? function (d) { try { navigator.vibrate(d); } catch (e) { } } : function () { };
        function dongu(t) {
            if (zarf.hidden) return;
            var dt = Math.min(64, t - son); son = t;
            if (!tamam) p = basili ? Math.min(1, p + dt / SURE) : Math.max(0, p - dt / 700);
            var hz = tamam ? 3.4 : 1.15 + p * 2.3;   // dakikada ~70'ten ~200 atışa
            evre += dt / 1000 * hz;
            var e = evre % 1;
            // İki zirveli kalp atışı (lub-dub)
            var vurus = Math.exp(-Math.pow((e - .08) / .05, 2)) + .55 * Math.exp(-Math.pow((e - .3) / .06, 2));
            if (kalp) kalp.style.transform = 'scale(' + (1 + vurus * (.1 + p * .14)).toFixed(3) + ')';
            if (ekg) ekg.style.strokeDashoffset = (-(evre * .5) % 1).toFixed(4);
            zarf.style.setProperty('--nb', p.toFixed(3));
            zarf.style.setProperty('--vurus', vurus.toFixed(3));
            if (basili && !tamam && e < .1 && !kalpVurdu) { kalpVurdu = true; titresim(p > .6 ? 45 : 30); }
            if (e >= .1) kalpVurdu = false;
            if (p >= 1 && !tamam) tamamla();
            requestAnimationFrame(dongu);
        }
        function tamamla() {
            if (tamam) return;
            tamam = true;
            titresim([70, 60, 140]);
            var r = dugme.getBoundingClientRect();
            zarf.style.setProperty('--kx', Math.round(r.left + r.width / 2) + 'px');
            zarf.style.setProperty('--ky', Math.round(r.top + r.height / 2) + 'px');
            zarf.classList.add('nb-tamam');
            setTimeout(function () { P.kapat(900); }, az ? 200 : 750);
        }
        function bas(e) {
            if (tamam || (e.pointerType === 'mouse' && e.button !== 0)) return;
            e.preventDefault();
            basili = true; zarf.classList.add('nb-basili');
            try { dugme.setPointerCapture(e.pointerId); } catch (x) { }
            P.cal();
            if (!zarf.classList.contains('acildi')) zarf.classList.add('nb-basladi');
        }
        function birak() {
            if (!basili) return;
            basili = false; zarf.classList.remove('nb-basili');
            if (tamam) P.cal();   // dokunmatikte müzik ancak parmak kalkınca başlayabilir
        }
        dugme.addEventListener('pointerdown', bas);
        dugme.addEventListener('pointerup', birak);
        dugme.addEventListener('pointercancel', birak);
        dugme.addEventListener('lostpointercapture', birak);
        dugme.addEventListener('contextmenu', function (e) { e.preventDefault(); });
        // Klavye ve ekran okuyucu: basılı tutma yerine doğrudan açar
        dugme.addEventListener('click', function (e) {
            if (e.detail === 0 && !tamam) { P.cal(); tamamla(); }
        });
        requestAnimationFrame(dongu);
        return true;
    }

    function resimYukle(src) {
        return new Promise(function (coz) {
            if (!src) { coz(null); return; }
            var r = new Image();
            r.decoding = 'async';
            r.onload = function () { coz(r); };
            r.onerror = function () { coz(null); };
            r.src = src;
        });
    }
    // Resmi (x,y,w,h) kutusunu dolduracak şekilde kırpma ölçüleri
    function kapla(r, w, h) {
        var o = Math.max(w / r.naturalWidth, h / r.naturalHeight);
        var sw = w / o, sh = h / o;
        return { sx: (r.naturalWidth - sw) / 2, sy: (r.naturalHeight - sh) / 2, sw: sw, sh: sh, o: o };
    }

    function mozaik() {
        var tuval = zarf.querySelector('[data-mozaik]');
        if (!tuval || !tuval.getContext) return false;
        var basladi = false;
        dugme.addEventListener('click', function () {
            if (basladi) return;
            basladi = true;
            P.cal(); P.ac();
            if (az) { setTimeout(function () { P.kapat(700); }, 300); return; }
            var kaynaklar = (tuval.getAttribute('data-fotolar') || '').split('|').filter(Boolean);
            var kapakYolu = tuval.getAttribute('data-kapak');
            var zaman = setTimeout(function () { P.kapat(800); }, 6000);   // yükleme takılırsa bekletme
            Promise.all([resimYukle(kapakYolu)].concat(kaynaklar.map(resimYukle))).then(function (rs) {
                var kapak = rs[0];
                var fotolar = rs.slice(1).filter(Boolean);
                if (!kapak) { clearTimeout(zaman); P.kapat(800); return; }
                if (fotolar.length === 0) fotolar = [kapak];
                clearTimeout(zaman);
                oynat(kapak, fotolar);
            });
        });
        function oynat(kapak, fotolar) {
            var W = innerWidth, H = innerHeight, dpr = Math.min(2, window.devicePixelRatio || 1);
            tuval.width = Math.round(W * dpr); tuval.height = Math.round(H * dpr);
            var c = tuval.getContext('2d');
            c.setTransform(dpr, 0, 0, dpr, 0, 0);
            var sut = W < 560 ? 6 : W < 1000 ? 9 : 12;
            var b = W / sut, sat = Math.ceil(H / b);
            var oy = (H - sat * b) / 2;
            // Her fotoğrafın kare küçük kopyası (hızlı çizim için)
            var kucuk = fotolar.map(function (r) {
                var k = document.createElement('canvas');
                k.width = k.height = Math.ceil(b * dpr);
                var kc = k.getContext('2d'), o = kapla(r, k.width, k.height);
                kc.drawImage(r, o.sx, o.sy, o.sw, o.sh, 0, 0, k.width, k.height);
                return k;
            });
            var ko = kapla(kapak, W, H);
            var cx = W / 2, cy = H / 2, enUzak = Math.hypot(cx, cy);
            var karolar = [];
            for (var y = 0; y < sat; y++) for (var x = 0; x < sut; x++) {
                var tx = x * b, ty = oy + y * b;
                var uzak = Math.hypot(tx + b / 2 - cx, ty + b / 2 - cy) / enUzak;
                var aci = Math.random() * Math.PI * 2, mesafe = Math.max(W, H) * (.65 + Math.random() * .5);
                karolar.push({
                    x: tx, y: ty, f: kucuk[(x * 7 + y * 3 + y * sut) % kucuk.length],
                    bx: cx + Math.cos(aci) * mesafe - b / 2, by: cy + Math.sin(aci) * mesafe - b / 2,
                    don: (Math.random() - .5) * 2.4, gec: Math.random() * .5 + uzak * .25, ceviri: .2 + uzak * .9
                });
            }
            tuval.classList.add('oynuyor');
            var t0 = performance.now(), kapandi = false;
            function ciz(t) {
                var s = (t - t0) / 1000;
                c.clearRect(0, 0, W, H);
                var bosluk = Math.max(0, 2.2 * (1 - sinirla((s - 3.1) / .5, 0, 1)));
                var buyut = 1 + .05 * yumusak(sinirla((s - 3.1) / 1.2, 0, 1));
                c.save();
                c.translate(cx, cy); c.scale(buyut, buyut); c.translate(-cx, -cy);
                // Bütün karolar döndükten sonra kapak tek parça çizilir (karo aralarında çizgi kalmaz)
                if (s > 3.3) {
                    c.drawImage(kapak, ko.sx, ko.sy, ko.sw, ko.sh, 0, 0, W, H);
                    c.restore();
                    if (s > 3.9 && !kapandi) { kapandi = true; P.kapat(1000); }
                    if (s < 5.2) requestAnimationFrame(ciz);
                    return;
                }
                for (var i = 0; i < karolar.length; i++) {
                    var k = karolar[i];
                    var u = cikis(sinirla((s - k.gec) / 1.15, 0, 1));
                    if (u <= 0) continue;
                    var x = k.bx + (k.x - k.bx) * u, y = k.by + (k.y - k.by) * u;
                    var don = k.don * (1 - u), olcek = .35 + .65 * u;
                    // Çevirme: önce anı karesi, sonra kapak fotoğrafının parçası
                    var cv = sinirla((s - 1.6 - k.ceviri) / .5, 0, 1);
                    var yuz = cv < .5, sx = Math.abs(Math.cos(cv * Math.PI));
                    c.save();
                    c.translate(x + b / 2, y + b / 2);
                    c.rotate(don);
                    c.scale(olcek * Math.max(.02, sx), olcek);
                    var yb = b - bosluk;
                    if (yuz) {
                        c.globalAlpha = Math.min(1, u * 1.6);
                        c.drawImage(k.f, -yb / 2, -yb / 2, yb, yb);
                    } else {
                        c.drawImage(kapak, ko.sx + k.x / ko.o, ko.sy + k.y / ko.o, b / ko.o, b / ko.o, -yb / 2, -yb / 2, yb, yb);
                    }
                    c.restore();
                }
                c.restore();
                if (s > 3.9 && !kapandi) { kapandi = true; P.kapat(1000); }
                if (s < 5.2) requestAnimationFrame(ciz);
            }
            requestAnimationFrame(ciz);
        }
        return true;
    }

    function karanlikOda() {
        var durum = zarf.querySelector('[data-ko-durum]');
        var basladi = false;
        dugme.addEventListener('click', function () {
            if (basladi) return;
            basladi = true;
            P.cal(); P.ac();
            if (az) { zarf.classList.add('ko-1', 'ko-2', 'ko-3'); setTimeout(function () { P.kapat(700); }, 600); return; }
            var adimlar = [
                [300, function () { zarf.classList.add('ko-1'); }],
                [1300, function () { zarf.classList.add('ko-2'); if (durum) durum.textContent = 'Banyo ediliyor…'; }],
                [3300, function () { if (durum) durum.textContent = 'Sabitleniyor…'; }],
                [4700, function () { zarf.classList.add('ko-3'); if (durum) durum.textContent = ''; }],
                [5900, function () { P.kapat(1100); }]
            ];
            adimlar.forEach(function (a) { setTimeout(a[1], a[0]); });
        });
        return true;
    }

    if (perdeAcik && dugme && zarf.hasAttribute('data-zarf-bekle')) {
        var hazir = stil === 'hikaye' ? hikaye() : stil === 'nabiz' ? nabiz() : stil === 'mozaik' ? mozaik() : stil === 'karanlikoda' ? karanlikOda() : false;
        if (hazir) window.PremiumAcilis = true;
    }

    /* ================= Kahramanlar ================= */

    // Yollarımız Kesişti: şehirler eşdikdörtgen izdüşümle haritaya yerleşir (Türkiye sınırıyla aynı ölçü)
    var IL = {
        adana: [37.00, 35.32], adiyaman: [37.76, 38.28], afyonkarahisar: [38.76, 30.54], afyon: [38.76, 30.54], agri: [39.72, 43.05], aksaray: [38.37, 34.03], amasya: [40.65, 35.83],
        ankara: [39.93, 32.86], antalya: [36.89, 30.71], ardahan: [41.11, 42.70], artvin: [41.18, 41.82], aydin: [37.85, 27.85], balikesir: [39.65, 27.88], bartin: [41.63, 32.34],
        batman: [37.88, 41.13], bayburt: [40.26, 40.23], bilecik: [40.14, 29.98], bingol: [38.88, 40.50], bitlis: [38.40, 42.11], bolu: [40.73, 31.61], burdur: [37.72, 30.29],
        bursa: [40.19, 29.06], canakkale: [40.15, 26.41], cankiri: [40.60, 33.62], corum: [40.55, 34.95], denizli: [37.78, 29.09], diyarbakir: [37.91, 40.24], duzce: [40.84, 31.16],
        edirne: [41.68, 26.56], elazig: [38.67, 39.22], erzincan: [39.75, 39.49], erzurum: [39.90, 41.27], eskisehir: [39.78, 30.52], gaziantep: [37.07, 37.38], antep: [37.07, 37.38],
        giresun: [40.91, 38.39], gumushane: [40.46, 39.48], hakkari: [37.57, 43.74], hatay: [36.20, 36.16], antakya: [36.20, 36.16], igdir: [39.92, 44.04], isparta: [37.76, 30.55],
        istanbul: [41.01, 28.98], izmir: [38.42, 27.14], kahramanmaras: [37.58, 36.94], maras: [37.58, 36.94], karabuk: [41.20, 32.62], karaman: [37.18, 33.22], kars: [40.60, 43.10],
        kastamonu: [41.38, 33.78], kayseri: [38.73, 35.48], kilis: [36.72, 37.12], kirikkale: [39.85, 33.51], kirklareli: [41.73, 27.22], kirsehir: [39.15, 34.16], kocaeli: [40.77, 29.94],
        izmit: [40.77, 29.94], konya: [37.87, 32.48], kutahya: [39.42, 29.98], malatya: [38.35, 38.31], manisa: [38.61, 27.43], mardin: [37.31, 40.74], mersin: [36.80, 34.64],
        mugla: [37.22, 28.36], bodrum: [37.04, 27.43], fethiye: [36.62, 29.12], mus: [38.75, 41.51], nevsehir: [38.62, 34.71], kapadokya: [38.64, 34.83], nigde: [37.97, 34.68],
        ordu: [40.98, 37.88], osmaniye: [37.07, 36.25], rize: [41.02, 40.52], sakarya: [40.78, 30.40], adapazari: [40.78, 30.40], samsun: [41.29, 36.33], sanliurfa: [37.16, 38.79],
        urfa: [37.16, 38.79], siirt: [37.93, 41.94], sinop: [42.03, 35.15], sirnak: [37.52, 42.46], sivas: [39.75, 37.02], tekirdag: [40.98, 27.51], tokat: [40.31, 36.55],
        trabzon: [41.00, 39.72], tunceli: [39.11, 39.55], usak: [38.68, 29.41], van: [38.50, 43.38], yalova: [40.65, 29.27], yozgat: [39.82, 34.81], zonguldak: [41.45, 31.79],
        alanya: [36.54, 32.00], cesme: [38.32, 26.30], kusadasi: [37.86, 27.26], marmaris: [36.85, 28.27], kas: [36.20, 29.64], ayvalik: [39.32, 26.69], iskenderun: [36.59, 36.17]
    };
    function ilAnahtari(ad) {
        return ad.toLocaleLowerCase('tr-TR').replace(/ı/g, 'i').replace(/ğ/g, 'g').replace(/ü/g, 'u').replace(/ş/g, 's').replace(/ö/g, 'o').replace(/ç/g, 'c').replace(/â/g, 'a').replace(/î/g, 'i').replace(/û/g, 'u').replace(/[^a-z]/g, '');
    }
    function izdusum(k) { return { x: (k[1] - 25.6) * 51.948, y: (42.2 - k[0]) * 66.845 }; }

    function harita() {
        var hr = document.querySelector('[data-kesisme]');
        if (!hr) return;
        var svg = hr.querySelector('.hr-svg'), yollar = hr.querySelector('.hr-yollar');
        var NS = 'http://www.w3.org/2000/svg';
        function el(ad, oz, ust) { var e = document.createElementNS(NS, ad); for (var k in oz) e.setAttribute(k, oz[k]); (ust || yollar).appendChild(e); return e; }
        var sehirler = (hr.getAttribute('data-sehirler') || '').split(/[,;\/\-–]+/).map(function (s) { return s.trim(); }).filter(Boolean)
            .map(function (s) { var k = IL[ilAnahtari(s)]; return k ? { ad: s, n: izdusum(k) } : null; }).filter(Boolean);
        var isimler = [hr.getAttribute('data-isim1') || '', hr.getAttribute('data-isim2') || ''];
        var bulusma = sehirler.length ? sehirler[sehirler.length - 1] : { ad: '', n: izdusum(IL.ankara) };
        var cikislar = sehirler.length >= 3 ? sehirler.slice(0, 2) : sehirler.length === 2 ? [sehirler[0]] : [];
        // İki şehir verilirse ikinci isim buluşma şehrinde bekler
        var etiketler = cikislar.map(function (s, i) { return { s: s, ad: isimler[i] }; });
        if (sehirler.length === 2 && isimler[1]) etiketler.push({ s: bulusma, ad: isimler[1], bulusma: true });

        // Kamera: önce bütün Türkiye, sonra yolların geçtiği bölge
        var tam = { x: -10, y: -10, w: 1020, h: 460 };
        var xs = [bulusma.n.x], ys = [bulusma.n.y];
        cikislar.forEach(function (s) { xs.push(s.n.x); ys.push(s.n.y); });
        var minX = Math.min.apply(0, xs), maxX = Math.max.apply(0, xs), minY = Math.min.apply(0, ys), maxY = Math.max.apply(0, ys);
        var gen = Math.max(260, maxX - minX), yuk = Math.max(150, maxY - minY);
        var hedef = { x: (minX + maxX) / 2 - gen * .8, y: (minY + maxY) / 2 - yuk * 1.05, w: gen * 1.6, h: yuk * 1.9 };
        if (hedef.w > tam.w || sehirler.length === 0) hedef = { x: tam.x, y: tam.y, w: tam.w, h: tam.h };
        function oranla(k) {
            var r = hr.getBoundingClientRect(), a = (r.width || 1) / (r.height || 1);
            var w = k.w, h = k.h;
            if (w / h < a) w = h * a; else h = w / a;
            return { x: k.x + (k.w - w) / 2, y: k.y + (k.h - h) / 2, w: w, h: h };
        }
        function vb(k) { svg.setAttribute('viewBox', k.x.toFixed(1) + ' ' + k.y.toFixed(1) + ' ' + k.w.toFixed(1) + ' ' + k.h.toFixed(1)); }
        var bas = oranla(tam), son = oranla(hedef);
        vb(bas);
        var u = son.w;   // ölçü birimi: son görünümün genişliği
        svg.style.setProperty('--cizgi', (u * .006).toFixed(2));

        // Yollar ve noktalar
        var yolEl = cikislar.map(function (s) {
            var a = s.n, b = bulusma.n, mx = (a.x + b.x) / 2, my = (a.y + b.y) / 2, dx = b.x - a.x, dy = b.y - a.y;
            var bk = Math.hypot(dx, dy) * .28, nx = -dy, ny = dx, nl = Math.hypot(nx, ny) || 1;
            if (ny / nl > 0) { nx = -nx; ny = -ny; }   // kavis yukarı doğru
            var d = 'M' + a.x.toFixed(1) + ' ' + a.y.toFixed(1) + 'Q' + (mx + nx / nl * bk).toFixed(1) + ' ' + (my + ny / nl * bk).toFixed(1) + ' ' + b.x.toFixed(1) + ' ' + b.y.toFixed(1);
            return el('path', { d: d, class: 'hr-yol', pathLength: '1' });
        });
        var gezginler = yolEl.map(function () { return el('circle', { r: (u * .011).toFixed(1), class: 'hr-gezgin' }); });
        etiketler.forEach(function (e, i) {
            var g = el('g', { class: 'hr-sehir' + (e.bulusma ? ' hr-sehir-son' : ''), style: '--i:' + i });
            el('circle', { cx: e.s.n.x, cy: e.s.n.y, r: (u * .012).toFixed(1), class: 'hr-nokta' }, g);
            el('circle', { cx: e.s.n.x, cy: e.s.n.y, r: (u * .012).toFixed(1), class: 'hr-dalga' }, g);
            // Buluşma şehrindeki isim kalbin altına, diğerleri noktanın yanına yazılır
            var solda = e.s.n.x < bulusma.n.x, yan = e.bulusma ? 0 : (solda ? -1 : 1) * u * .03, hiza = e.bulusma ? 'middle' : solda ? 'end' : 'start';
            var ust = e.bulusma ? u * .1 : u * .055;
            var t = el('text', { x: e.s.n.x + yan, y: e.s.n.y + ust, 'text-anchor': hiza, class: 'hr-ad', 'font-size': (u * .06).toFixed(1) }, g);
            t.textContent = e.ad;
            var t2 = el('text', { x: e.s.n.x + yan, y: e.s.n.y + ust + u * .04, 'text-anchor': hiza, class: 'hr-il', 'font-size': (u * .026).toFixed(1) }, g);
            t2.textContent = e.s.ad.toLocaleUpperCase('tr-TR');
        });
        // Buluşma: kalp + şehir adı
        var kb = u * .05;
        var kalpDis = el('g', { class: 'hr-kalp', transform: 'translate(' + bulusma.n.x.toFixed(1) + ' ' + bulusma.n.y.toFixed(1) + ')' });
        var kalp = el('g', { class: 'hr-pop' }, kalpDis);
        el('circle', { r: (kb * .9).toFixed(1), class: 'hr-halka' }, kalp);
        el('circle', { r: (kb * .9).toFixed(1), class: 'hr-halka hr-halka2' }, kalp);
        el('path', { d: 'M0 7C-9 1-12-5-7.5-9.5c3-2.6 6.2-1.4 7.5 1.4 1.3-2.8 4.5-4 7.5-1.4C12-5 9 1 0 7z', transform: 'translate(0 ' + (kb * .15).toFixed(1) + ') scale(' + (kb / 11).toFixed(3) + ')', class: 'hr-kalp-sekil' }, kalp);
        if (bulusma.ad && !(sehirler.length === 2 && isimler[1])) {
            var bt = el('text', { x: bulusma.n.x, y: bulusma.n.y + kb * 2.1, 'text-anchor': 'middle', class: 'hr-il hr-il-son', 'font-size': (u * .03).toFixed(1) });
            bt.textContent = bulusma.ad.toLocaleUpperCase('tr-TR');
        }
        // Madalyon: kapak fotoğrafı buluşma noktasının üzerinde (HTML, kamera bitince konumlanır)
        var madalyon = hr.querySelector('.hr-madalyon');
        function madalyonKonumla() {
            if (!madalyon) return;
            var m = svg.getScreenCTM(), r = hr.getBoundingClientRect();
            if (!m) return;
            var pt = svg.createSVGPoint(); pt.x = bulusma.n.x; pt.y = bulusma.n.y;
            var s = pt.matrixTransform(m);
            madalyon.style.left = (s.x - r.left) + 'px';
            madalyon.style.top = (s.y - r.top) + 'px';
        }

        var oynadi = false;
        function oynat(anlik) {
            if (oynadi) return; oynadi = true;
            if (anlik || az) {
                vb(son); hr.classList.add('hr-son', 'hr-kamera', 'hr-yol-ciz', 'hr-bulustu');
                gezginler.forEach(function (g) { g.remove(); });
                madalyonKonumla();
                return;
            }
            var t0 = performance.now() + 350, KAM = 1700, YOL = 2000;
            hr.classList.add('hr-basla');
            var kamBitti = false;
            function kare(t) {
                var s = t - t0;
                var k = yumusak(sinirla(s / KAM, 0, 1));
                vb({ x: bas.x + (son.x - bas.x) * k, y: bas.y + (son.y - bas.y) * k, w: bas.w + (son.w - bas.w) * k, h: bas.h + (son.h - bas.h) * k });
                if (s >= KAM && !kamBitti) { kamBitti = true; hr.classList.add('hr-kamera'); }
                var y = yumusak(sinirla((s - KAM + 200) / YOL, 0, 1));
                yolEl.forEach(function (p, i) {
                    p.style.strokeDashoffset = (1 - y).toFixed(4);
                    var L = p.getTotalLength(), q = p.getPointAtLength(L * y);
                    gezginler[i].setAttribute('cx', q.x.toFixed(1)); gezginler[i].setAttribute('cy', q.y.toFixed(1));
                    gezginler[i].style.opacity = y > 0 && y < 1 ? 1 : 0;
                });
                if (y >= 1) { hr.classList.add('hr-bulustu'); madalyonKonumla(); return; }
                requestAnimationFrame(kare);
            }
            requestAnimationFrame(kare);
        }
        var yeniden = 0;
        window.addEventListener('resize', function () {
            clearTimeout(yeniden);
            yeniden = setTimeout(function () { son = oranla(hedef); if (hr.classList.contains('hr-bulustu')) { vb(son); madalyonKonumla(); } }, 150);
        });
        acilinca(function (anlik) { setTimeout(function () { oynat(anlik); }, anlik ? 0 : 250); });
    }

    // Derinlik: kart katmanları telefonun eğimine (yoksa imlece, o da yoksa yavaş salınıma) göre kayar
    function derinlik() {
        var dr = document.querySelector('[data-derinlik]');
        if (!dr) return;
        var kart = dr.querySelector('.dr-kart'), ipucu = dr.querySelector('[data-dr-ipucu]');
        var hx = 0, hy = 0, x = 0, y = 0, sonGirdi = 0, taban = null, gorunur = true, calisiyor = false;
        function yonelim(e) {
            if (e.beta == null || e.gamma == null) return;
            if (!taban) taban = { b: e.beta, g: e.gamma };
            hx = sinirla((e.gamma - taban.g) / 22, -1, 1);
            hy = sinirla((e.beta - taban.b) / 22, -1, 1);
            sonGirdi = performance.now();
            if (ipucu && !ipucu.hidden && (Math.abs(hx) > .5 || Math.abs(hy) > .5)) ipucu.classList.add('gizle');
        }
        var izinIstendi = false;
        function izinIste() {
            if (izinIstendi) return; izinIstendi = true;
            var D = window.DeviceOrientationEvent;
            if (D && typeof D.requestPermission === 'function') {
                D.requestPermission().then(function (s) { if (s === 'granted') window.addEventListener('deviceorientation', yonelim); }, function () { });
            } else if (D) {
                window.addEventListener('deviceorientation', yonelim);
            }
        }
        // iOS izni yalnızca bir dokunuşla istenebilir: açılış düğmesi ya da kartın kendisi
        if (dugme) dugme.addEventListener('click', izinIste);
        dr.addEventListener('click', izinIste);
        if (!(window.DeviceOrientationEvent && typeof window.DeviceOrientationEvent.requestPermission === 'function')) izinIste();
        dr.addEventListener('pointermove', function (e) {
            if (e.pointerType !== 'mouse') return;
            var r = kart.getBoundingClientRect();
            hx = sinirla((e.clientX - r.left - r.width / 2) / (r.width * .6), -1, 1);
            hy = sinirla((e.clientY - r.top - r.height / 2) / (r.height * .6), -1, 1);
            sonGirdi = performance.now();
        });
        dr.addEventListener('pointerleave', function () { hx = hy = 0; });
        if ('IntersectionObserver' in window) {
            new IntersectionObserver(function (g) { gorunur = g[0].isIntersecting; if (gorunur) baslat(); }).observe(dr);
        }
        function kare(t) {
            if (!gorunur) { calisiyor = false; return; }
            var bos = t - sonGirdi > 2500;
            var tx = bos && !az ? Math.sin(t / 2300) * .55 : hx, ty = bos && !az ? Math.sin(t / 3100 + 1) * .35 : hy;
            x += (tx - x) * .08; y += (ty - y) * .08;
            kart.style.setProperty('--rx', (-y * 12).toFixed(2) + 'deg');
            kart.style.setProperty('--ry', (x * 14).toFixed(2) + 'deg');
            kart.style.setProperty('--gx', (50 + x * 40).toFixed(1) + '%');
            kart.style.setProperty('--gy', (40 + y * 40).toFixed(1) + '%');
            kart.style.setProperty('--tx', x.toFixed(3));
            kart.style.setProperty('--ty', y.toFixed(3));
            requestAnimationFrame(kare);
        }
        function baslat() { if (!calisiyor) { calisiyor = true; requestAnimationFrame(kare); } }
        baslat();
        acilinca(function () {
            if (ipucu && window.matchMedia('(pointer: coarse)').matches) {
                setTimeout(function () { ipucu.hidden = false; }, 2600);
                setTimeout(function () { ipucu.classList.add('gizle'); }, 8000);
            }
        });
    }

    // Kaydırdıkça sinema: kahraman uzun bir sahneye dönüşür, kaydırma filmi oynatır
    function sinema() {
        var sn = document.querySelector('[data-sinema]');
        if (!sn) return;
        var bolum = sn.closest('.sin-kahraman'), sahne = sn.querySelector('.sn-sahne');
        var ic = bolum.querySelector('.sin-kahraman-ic'), kaydir = bolum.querySelector('.kaydir');
        if (ic) sahne.appendChild(ic);
        if (kaydir) sahne.appendChild(kaydir);
        bolum.classList.add('sn-hazir');
        var kareler = sn.querySelectorAll('[data-kare]'), yazilar = sn.querySelectorAll('[data-yazi]');
        var N = kareler.length, L = yazilar.length, bekliyor = false, acik = false;
        function guncelle() {
            bekliyor = false;
            var r = bolum.getBoundingClientRect(), toplam = bolum.offsetHeight - innerHeight;
            var p = acik ? sinirla(-r.top / Math.max(1, toplam), 0, 1) : 0;
            var hik = sinirla(p / .78, 0, 1), f = hik * N;
            for (var j = 0; j < N; j++) {
                var o = j === 0 ? 1 : sinirla((f - j + .2) / .4, 0, 1);
                var z = az ? 1 : 1.16 - .14 * sinirla((f - j + .2) / 1.2, 0, 1);
                kareler[j].style.opacity = o.toFixed(3);
                kareler[j].style.transform = 'scale(' + z.toFixed(4) + ')';
            }
            var w = N / Math.max(1, L);
            for (var k = 0; k < L; k++) {
                var c = (k + .5) * w, d = f - c;
                var oy = sinirla((w * .42 - Math.abs(d)) / (w * .16), 0, 1);
                yazilar[k].style.opacity = oy.toFixed(3);
                yazilar[k].style.transform = 'translateY(' + (-d * 26).toFixed(1) + 'px)';
            }
            var q = sinirla((p - .78) / .17, 0, 1);
            sahne.style.setProperty('--son', q.toFixed(3));
            sahne.style.setProperty('--ilk', sinirla(p / .04, 0, 1).toFixed(3));
            bolum.classList.toggle('sn-bitti', q > .5);
        }
        function iste() { if (!bekliyor) { bekliyor = true; requestAnimationFrame(guncelle); } }
        window.addEventListener('scroll', iste, { passive: true });
        window.addEventListener('resize', iste);
        guncelle();
        acilinca(function () { acik = true; iste(); });
    }

    // Video kapak: perdedeki video kapanınca durur, kahramandaki görünmezken durur
    function video() {
        var pv = zarf && zarf.querySelector('video.pv-video');
        if (pv && zarf) {
            new MutationObserver(function () { if (zarf.hidden) { pv.pause(); pv.removeAttribute('src'); pv.load(); } }).observe(zarf, { attributes: true, attributeFilter: ['hidden'] });
        }
        var v = document.querySelector('video.vd-video');
        if (!v) return;
        v.muted = true;
        if ('IntersectionObserver' in window) {
            new IntersectionObserver(function (g) {
                if (g[0].isIntersecting) { var s = v.play(); if (s && s.catch) s.catch(function () { }); } else v.pause();
            }).observe(v);
        }
        if (az) { v.removeAttribute('autoplay'); v.pause(); }
    }

    if (stil === 'harita') harita();
    else if (stil === 'derinlik') derinlik();
    else if (stil === 'sinema') sinema();
    else if (stil === 'video') video();
})();

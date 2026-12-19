/* ÇevikPos Online Davetiye — Premium ikinci koleksiyon
   arama: gelen arama · mesaj: mesajlaşma · bugu: buğulu cam · yapboz: son parça · gungece: gün batımından geceye
   salla: telefonu salla · ufle: mumları üfle · kazi: kazı kazan */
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
    function titret(d) { if (navigator.vibrate) { try { navigator.vibrate(d); } catch (e) { } } }
    function acilinca(fn) {
        if (govde.classList.contains('acildi')) { fn(true); return; }
        var g = new MutationObserver(function () { if (govde.classList.contains('acildi')) { g.disconnect(); fn(false); } });
        g.observe(govde, { attributes: true, attributeFilter: ['class'] });
    }
    function resimYukle(src) {
        return new Promise(function (coz) {
            if (!src) { coz(null); return; }
            var r = new Image(); r.decoding = 'async';
            r.onload = function () { coz(r); }; r.onerror = function () { coz(null); };
            r.src = src;
        });
    }
    function kapla(r, w, h) {
        var o = Math.max(w / r.naturalWidth, h / r.naturalHeight), sw = w / o, sh = h / o;
        return { sx: (r.naturalWidth - sw) / 2, sy: (r.naturalHeight - sh) / 2, sw: sw, sh: sh };
    }
    function tuvalHazirla(t) {
        var w = t.clientWidth, h = t.clientHeight, dpr = Math.min(2, window.devicePixelRatio || 1);
        t.width = Math.max(1, Math.round(w * dpr)); t.height = Math.max(1, Math.round(h * dpr));
        var c = t.getContext('2d'); c.setTransform(dpr, 0, 0, dpr, 0, 0);
        return { c: c, w: w, h: h, dpr: dpr };
    }

    // Konfeti: tuvalde tek seferlik patlama
    function konfeti(tuval, ayar) {
        if (!tuval || az) return;
        ayar = ayar || {};
        var t = tuvalHazirla(tuval), c = t.c;
        var renkler = ayar.renkler || ['#f5d27a', '#ffffff', '#e8b04a', '#ff8fa3', '#8fd3ff', '#c7a0ff'];
        var x0 = ayar.x != null ? ayar.x : t.w / 2, y0 = ayar.y != null ? ayar.y : t.h / 2, n = ayar.adet || 140;
        var p = [];
        for (var i = 0; i < n; i++) {
            var a = Math.random() * Math.PI * 2, h = (ayar.guc || 9) * (.35 + Math.random() * .9);
            p.push({ x: x0, y: y0, vx: Math.cos(a) * h, vy: Math.sin(a) * h - (ayar.yukari || 4), r: 3 + Math.random() * 5, d: Math.random() * 6, dv: (Math.random() - .5) * .35, renk: renkler[i % renkler.length], kalp: ayar.kalp && i % 3 === 0 });
        }
        var bas = performance.now();
        (function ciz(z) {
            var s = (z - bas) / 1000;
            c.clearRect(0, 0, t.w, t.h);
            p.forEach(function (q) {
                q.vy += .22; q.vx *= .985; q.vy *= .985; q.x += q.vx; q.y += q.vy; q.d += q.dv;
                c.save(); c.globalAlpha = Math.max(0, 1 - s / 2.6); c.translate(q.x, q.y); c.rotate(q.d); c.fillStyle = q.renk;
                if (q.kalp) { c.font = (q.r * 3) + 'px serif'; c.fillText('♥', -q.r, q.r); }
                else c.fillRect(-q.r / 2, -q.r, q.r, q.r * 2 * Math.abs(Math.cos(q.d * 2)) + 1);
                c.restore();
            });
            if (s < 2.7) requestAnimationFrame(ciz); else c.clearRect(0, 0, t.w, t.h);
        })(bas);
    }

    // Silgi: tuvaldeki kaplamayı parmakla siler, açılan oranı bildirir (buğulu cam, kazı kazan)
    function silgi(tuval, firca, bitince) {
        var t = null, son = null, bitti = false, kontrolZaman = 0;
        function hazir(ciz) { t = tuvalHazirla(tuval); ciz(t.c, t.w, t.h); }
        function nokta(x, y) {
            var c = t.c;
            c.globalCompositeOperation = 'destination-out';
            var g = c.createRadialGradient(x, y, 0, x, y, firca);
            g.addColorStop(0, 'rgba(0,0,0,1)'); g.addColorStop(.6, 'rgba(0,0,0,.9)'); g.addColorStop(1, 'rgba(0,0,0,0)');
            c.fillStyle = g; c.beginPath(); c.arc(x, y, firca, 0, Math.PI * 2); c.fill();
            c.globalCompositeOperation = 'source-over';
        }
        function cizgi(x, y) {
            if (son) {
                var dx = x - son.x, dy = y - son.y, adim = Math.max(1, Math.ceil(Math.hypot(dx, dy) / (firca * .35)));
                for (var i = 1; i <= adim; i++) nokta(son.x + dx * i / adim, son.y + dy * i / adim);
            } else nokta(x, y);
            son = { x: x, y: y };
            var simdi = performance.now();
            if (simdi - kontrolZaman > 250) { kontrolZaman = simdi; kontrol(); }
        }
        function oran() {
            var w = tuval.width, h = tuval.height, veri = t.c.getImageData(0, 0, w, h).data, bos = 0, say = 0;
            var adim = Math.max(4, Math.floor(w / 40));
            for (var y = adim / 2; y < h; y += adim) for (var x = adim / 2; x < w; x += adim) { say++; if (veri[(Math.floor(y) * w + Math.floor(x)) * 4 + 3] < 60) bos++; }
            return say ? bos / say : 0;
        }
        function kontrol() { if (!bitti && oran() > .5) { bitti = true; bitince(); } }
        function konum(e) { var r = tuval.getBoundingClientRect(); return { x: e.clientX - r.left, y: e.clientY - r.top }; }
        var basili = false;
        tuval.addEventListener('pointerdown', function (e) { if (!t || bitti) return; basili = true; son = null; try { tuval.setPointerCapture(e.pointerId); } catch (x) { } var k = konum(e); cizgi(k.x, k.y); });
        tuval.addEventListener('pointermove', function (e) { if (!basili || bitti) return; var k = konum(e); cizgi(k.x, k.y); });
        ['pointerup', 'pointercancel'].forEach(function (o) { tuval.addEventListener(o, function () { basili = false; son = null; if (t) kontrol(); }); });
        // Kendiliğinden silme: zikzak darbeler
        function otomatik(sure) {
            if (!t || bitti) return;
            var bas = performance.now(), w = t.w, h = t.h; son = null;
            (function adim(z) {
                if (bitti) return;
                var u = sinirla((z - bas) / sure, 0, 1), sira = u * 5, satir = Math.floor(sira), yerel = sira - satir;
                var x = (satir % 2 ? 1 - yerel : yerel) * (w + firca) - firca / 2, y = h * (.1 + satir * .2);
                cizgi(x, y);
                if (u < 1) requestAnimationFrame(adim); else { bitti = true; bitince(); }
            })(bas);
        }
        return { hazir: hazir, otomatik: otomatik, bitti: function () { return bitti; } };
    }

    /* ================= Gelen arama ================= */
    function arama() {
        var ar = zarf.querySelector('.ar');
        if (!ar) return false;
        var durum = ar.querySelector('[data-ar-durum]'), satirlar = ar.querySelectorAll('[data-ar-satir]'), not = ar.querySelector('[data-ar-not]');
        var red = ar.querySelector('[data-ar-red]'), cevaplandi = false, zil = 0;
        // Çalma titreşimi ilk dokunuştan sonra çalışabilir; görsel titreşim her zaman
        red.addEventListener('click', function () {
            if (cevaplandi) return;
            ar.classList.remove('ar-salla'); void ar.offsetWidth; ar.classList.add('ar-salla');
            titret([40, 60, 40]);
            not.textContent = 'Bu çağrı reddedilemez 🙂 Lütfen cevaplayın';
        });
        dugme.addEventListener('click', function () {
            if (cevaplandi) return;
            cevaplandi = true; clearInterval(zil);
            P.cal(); P.ac();
            ar.classList.add('ar-konusuyor'); not.textContent = '';
            var bas = Date.now();
            var sayac = setInterval(function () { var s = Math.floor((Date.now() - bas) / 1000); durum.textContent = '00:' + (s < 10 ? '0' : '') + s; }, 250);
            durum.textContent = '00:00';
            var gec = az ? 500 : 1700;
            satirlar.forEach(function (s, i) { setTimeout(function () { s.classList.add('gorundu'); }, 500 + i * gec); });
            setTimeout(function () { clearInterval(sayac); durum.textContent = 'Görüşme bitti'; ar.classList.add('ar-bitti'); }, 500 + satirlar.length * gec + 300);
            setTimeout(function () { P.kapat(1000); }, 500 + satirlar.length * gec + 1300);
        });
        zil = setInterval(function () { ar.classList.toggle('ar-zil'); }, 1200);
        return true;
    }

    /* ================= Mesajlaşma ================= */
    function mesaj() {
        var ms = zarf.querySelector('.ms');
        if (!ms) return false;
        var saat = ms.querySelector('[data-ms-saat]'), gun = ms.querySelector('[data-ms-gun]');
        var simdi = new Date();
        saat.textContent = simdi.toLocaleTimeString('tr-TR', { hour: '2-digit', minute: '2-digit' });
        gun.textContent = simdi.toLocaleDateString('tr-TR', { weekday: 'long', day: 'numeric', month: 'long' });
        var sohbet = ms.querySelector('[data-ms-sohbet]'), akis = ms.querySelector('[data-ms-akis]'), yaziyor = ms.querySelector('[data-ms-yaziyor]');
        var balonlar = ms.querySelectorAll('[data-ms]'), durumYazi = ms.querySelector('[data-ms-durum]');
        var bitti = false, basladi = false;
        function bitir() { if (bitti) return; bitti = true; P.kapat(1000); }
        function kaydir() { akis.scrollTo({ top: akis.scrollHeight, behavior: az ? 'auto' : 'smooth' }); }
        ms.querySelector('[data-ms-atla]').addEventListener('click', bitir);
        ms.querySelector('[data-ms-ac]').addEventListener('click', bitir);
        dugme.addEventListener('click', function () {
            if (basladi) return; basladi = true;
            P.cal(); P.ac();
            sohbet.hidden = false;
            requestAnimationFrame(function () { ms.classList.add('ms-acik'); });
            var t = 500;
            balonlar.forEach(function (b, i) {
                var ben = b.classList.contains('ms-ben');
                var yazma = az ? 150 : ben ? 450 : 600 + Math.min(600, b.textContent.length * 12);
                setTimeout(function () {
                    if (!ben) { akis.appendChild(yaziyor); yaziyor.classList.add('gorundu'); durumYazi.textContent = 'yazıyor…'; kaydir(); }
                }, t);
                t += yazma;
                setTimeout(function () {
                    yaziyor.classList.remove('gorundu'); durumYazi.textContent = 'çevrimiçi';
                    b.classList.add('gorundu');
                    kaydir();
                    if (i === balonlar.length - 1) setTimeout(bitir, 3200);   // dokunmazsa kendiliğinden açılır
                }, t);
                t += az ? 100 : 260;
            });
        });
        return true;
    }

    /* ================= Buğulu cam ================= */
    function bugu() {
        var tuval = zarf.querySelector('[data-bugu]');
        if (!tuval || !tuval.getContext) return false;
        var s = silgi(tuval, Math.max(26, Math.min(44, innerWidth * .09)), function () {
            zarf.classList.add('bg-acildi');
            titret(30);
            setTimeout(function () { P.kapat(1000); }, 900);
        });
        resimYukle(tuval.getAttribute('data-kapak')).then(function (r) {
            s.hazir(function (c, w, h) {
                // Buğu: bulanık fotoğraf, beyaz pus, ince damlacıklar
                if (r) { var o = kapla(r, w, h); c.filter = 'blur(14px) brightness(1.08) saturate(.8)'; c.drawImage(r, o.sx, o.sy, o.sw, o.sh, -20, -20, w + 40, h + 40); c.filter = 'none'; }
                else { c.fillStyle = '#9fb0b8'; c.fillRect(0, 0, w, h); }
                var g = c.createLinearGradient(0, 0, 0, h);
                g.addColorStop(0, 'rgba(236,242,245,.5)'); g.addColorStop(1, 'rgba(214,224,230,.62)');
                c.fillStyle = g; c.fillRect(0, 0, w, h);
                for (var i = 0; i < Math.round(w * h / 900); i++) {
                    var x = Math.random() * w, y = Math.random() * h, rr = Math.random() * 1.6 + .3;
                    c.fillStyle = 'rgba(255,255,255,' + (Math.random() * .5 + .2) + ')';
                    c.beginPath(); c.arc(x, y, rr, 0, Math.PI * 2); c.fill();
                }
                for (var j = 0; j < 26; j++) {
                    var dx = Math.random() * w, dy = Math.random() * h, dr = Math.random() * 3 + 2;
                    c.fillStyle = 'rgba(255,255,255,.55)'; c.beginPath(); c.ellipse(dx, dy, dr * .8, dr, 0, 0, Math.PI * 2); c.fill();
                    c.fillStyle = 'rgba(90,110,120,.25)'; c.beginPath(); c.ellipse(dx + dr * .2, dy + dr * .35, dr * .5, dr * .4, 0, 0, Math.PI * 2); c.fill();
                }
            });
            zarf.classList.add('bg-hazir');
        });
        dugme.addEventListener('click', function () { P.cal(); s.otomatik(az ? 300 : 1500); });
        tuval.addEventListener('pointerdown', function () { P.cal(); }, { once: true });
        tuval.addEventListener('pointerup', function () { P.cal(); }, { once: true });
        return true;
    }

    /* ================= Kazı kazan ================= */
    function kazi() {
        var tuval = zarf.querySelector('[data-kazi]');
        if (!tuval || !tuval.getContext) return false;
        var kf = zarf.querySelector('.kz-konfeti');
        var s = silgi(tuval, 24, function () {
            zarf.classList.add('kz-acildi');
            titret([30, 50, 60]);
            konfeti(kf, { kalp: true, renkler: ['#f3b6c3', '#f5d27a', '#ffffff', '#b9d8f5'], guc: 11 });
            setTimeout(function () { P.kapat(1000); }, 1700);
        });
        function kapla2() {
            s.hazir(function (c, w, h) {
                var g = c.createLinearGradient(0, 0, w, h);
                g.addColorStop(0, '#b8893a'); g.addColorStop(.3, '#f6dc94'); g.addColorStop(.5, '#d7aa52'); g.addColorStop(.75, '#f8e3a6'); g.addColorStop(1, '#a8782c');
                c.fillStyle = g; c.fillRect(0, 0, w, h);
                for (var i = 0; i < Math.round(w * h / 60); i++) { c.fillStyle = 'rgba(255,255,255,' + Math.random() * .18 + ')'; c.fillRect(Math.random() * w, Math.random() * h, 1, 1); }
                c.strokeStyle = 'rgba(120,80,20,.35)'; c.lineWidth = 1;
                for (var y = 8; y < h; y += 8) { c.beginPath(); c.moveTo(0, y); c.lineTo(w, y + 4); c.stroke(); }
                c.fillStyle = 'rgba(110,70,15,.55)'; c.font = '700 ' + Math.round(h * .15) + 'px Montserrat, sans-serif'; c.textAlign = 'center'; c.textBaseline = 'middle';
                c.fillText('KAZI', w / 2, h / 2 - h * .06);
                c.font = '600 ' + Math.round(h * .06) + 'px Montserrat, sans-serif'; c.fillText('✦  büyük haber burada  ✦', w / 2, h / 2 + h * .12);
            });
        }
        (document.fonts && document.fonts.ready ? document.fonts.ready : Promise.resolve()).then(kapla2);
        dugme.addEventListener('click', function () { P.cal(); s.otomatik(az ? 300 : 1600); });
        tuval.addEventListener('pointerup', function () { P.cal(); }, { once: true });
        return true;
    }

    /* ================= Son parça (yapboz) ================= */
    function yapboz() {
        var yb = zarf.querySelector('[data-yapboz]');
        if (!yb) return false;
        var tahta = yb.querySelector('.yb-tahta'), parca = yb.querySelector('.yb-parca'), ipucu = yb.querySelector('.yb-ipucu');
        var SUT = 3, SAT = 4, eksik = { x: 1, y: 2 };
        // Kenar çıkıntıları: yatay ve dikey iç kenarlar için +1/-1 (sabit tohumla, her açılışta aynı)
        var tohum = 7; function rast() { tohum = (tohum * 9301 + 49297) % 233280; return tohum / 233280; }
        var yatay = [], dikey = [];
        for (var y = 0; y < SAT; y++) { yatay[y] = []; dikey[y] = []; for (var x = 0; x < SUT; x++) { yatay[y][x] = rast() > .5 ? 1 : -1; dikey[y][x] = rast() > .5 ? 1 : -1; } }
        var resim = null, B = null, yerlesti = false, basladi = false;
        // Tek parçanın yolu (ox, oy: parçanın sol üstü)
        function parcaYolu(c, px, py, ox, oy, w, h) {
            var ust = py === 0 ? 0 : -yatay[py - 1][px], sag = px === SUT - 1 ? 0 : dikey[py][px], alt = py === SAT - 1 ? 0 : yatay[py][px], sol = px === 0 ? 0 : -dikey[py][px - 1];
            function kenar(x1, y1, x2, y2, d) {
                var dx = x2 - x1, dy = y2 - y1, nx = -dy, ny = dx;   // dışa doğru normal
                if (!d) { c.lineTo(x2, y2); return; }
                function p(t, n) { return [x1 + dx * t + nx * n * d, y1 + dy * t + ny * n * d]; }
                var a = p(.36, 0), b = p(.32, .2), e = p(.5, .26), f = p(.68, .2), g = p(.64, 0);
                c.lineTo(a[0], a[1]);
                var k1 = p(.4, .02), k2 = p(.28, .14); c.bezierCurveTo(k1[0], k1[1], k2[0], k2[1], b[0], b[1]);
                var k3 = p(.36, .3), k4 = p(.44, .3); c.bezierCurveTo(k3[0], k3[1], k4[0], k4[1], e[0], e[1]);
                var k5 = p(.56, .3), k6 = p(.64, .3); c.bezierCurveTo(k5[0], k5[1], k6[0], k6[1], f[0], f[1]);
                var k7 = p(.72, .14), k8 = p(.6, .02); c.bezierCurveTo(k7[0], k7[1], k8[0], k8[1], g[0], g[1]);
                c.lineTo(x2, y2);
            }
            c.beginPath(); c.moveTo(ox, oy);
            kenar(ox, oy, ox + w, oy, -ust);          // üst: normal yukarı bakar (−y)
            kenar(ox + w, oy, ox + w, oy + h, -sag);
            kenar(ox + w, oy + h, ox, oy + h, -alt);
            kenar(ox, oy + h, ox, oy, -sol);
            c.closePath();
        }
        function ciz(seffaflik) {
            var t = tuvalHazirla(tahta), c = t.c, w = t.w, h = t.h, pw = w / SUT, ph = h / SAT;
            var o = kapla(resim, w, h);
            c.drawImage(resim, o.sx, o.sy, o.sw, o.sh, 0, 0, w, h);
            c.strokeStyle = 'rgba(255,255,255,' + (.55 * seffaflik) + ')'; c.lineWidth = 1.2;
            c.shadowColor = 'rgba(0,0,0,' + (.35 * seffaflik) + ')'; c.shadowBlur = 3;
            if (seffaflik > 0) for (var y = 0; y < SAT; y++) for (var x = 0; x < SUT; x++) { parcaYolu(c, x, y, x * pw, y * ph, pw, ph); c.stroke(); }
            c.shadowBlur = 0;
            if (!yerlesti) {
                parcaYolu(c, eksik.x, eksik.y, eksik.x * pw, eksik.y * ph, pw, ph);
                c.fillStyle = '#1a1410'; c.fill();
                c.save(); c.clip(); c.shadowColor = 'rgba(0,0,0,.9)'; c.shadowBlur = 14; c.strokeStyle = '#000'; c.lineWidth = 8; parcaYolu(c, eksik.x, eksik.y, eksik.x * pw, eksik.y * ph, pw, ph); c.stroke(); c.restore();
                c.strokeStyle = 'rgba(245,214,150,.6)'; c.setLineDash([5, 4]); c.lineWidth = 1.4; parcaYolu(c, eksik.x, eksik.y, eksik.x * pw, eksik.y * ph, pw, ph); c.stroke(); c.setLineDash([]);
            }
            return { w: w, h: h, pw: pw, ph: ph };
        }
        function parcaCiz() {
            var pw = B.pw, ph = B.ph, pay = Math.max(pw, ph) * .32;
            parca.style.width = (pw + pay * 2) + 'px'; parca.style.height = (ph + pay * 2) + 'px';
            var t = tuvalHazirla(parca), c = t.c, o = kapla(resim, B.w, B.h), oran = o.sw / B.w;
            c.save(); parcaYolu(c, eksik.x, eksik.y, pay, pay, pw, ph);
            c.shadowColor = 'rgba(0,0,0,.6)'; c.shadowBlur = 16; c.shadowOffsetY = 8; c.fillStyle = '#000'; c.fill(); c.restore();
            c.save(); parcaYolu(c, eksik.x, eksik.y, pay, pay, pw, ph); c.clip();
            c.drawImage(resim, o.sx + (eksik.x * pw - pay) * oran, o.sy + (eksik.y * ph - pay) * oran, (pw + pay * 2) * oran, (ph + pay * 2) * oran, 0, 0, pw + pay * 2, ph + pay * 2);
            c.restore();
            c.strokeStyle = 'rgba(255,255,255,.75)'; c.lineWidth = 1.4; parcaYolu(c, eksik.x, eksik.y, pay, pay, pw, ph); c.stroke();
            return pay;
        }
        var pay = 0, hedef = null, dinlenme = null, konum = { x: 0, y: 0 };
        function yerlestir() {
            var tr = tahta.getBoundingClientRect(), yr = yb.getBoundingClientRect();
            B = ciz(1); pay = parcaCiz();
            hedef = { x: tr.left - yr.left + eksik.x * B.pw - pay, y: tr.top - yr.top + eksik.y * B.ph - pay };
            var pr = parca.getBoundingClientRect();
            dinlenme = { x: (yr.width - pr.width) / 2, y: tr.bottom - yr.top + 40 };
            if (dinlenme.y + pr.height > yr.height - 92) dinlenme.y = Math.max(tr.bottom - yr.top - pr.height * .35, yr.height - 92 - pr.height);
            ipucu.style.top = (tr.bottom - yr.top + 10) + 'px';
            ipucu.style.visibility = dinlenme.y < tr.bottom - yr.top + 30 ? 'hidden' : '';
            if (!yerlesti) git(dinlenme, false);
            else git(hedef, false);
        }
        function git(k, gecis) {
            konum = { x: k.x, y: k.y };
            parca.style.transition = gecis ? 'transform .55s cubic-bezier(.3,1.3,.5,1)' : 'none';
            parca.style.transform = 'translate(' + k.x + 'px,' + k.y + 'px)' + (yerlesti || gecis ? '' : ' rotate(-8deg)');
        }
        function tamamla() {
            if (yerlesti) return;
            yerlesti = true; basladi = true; P.cal();
            git(hedef, true);
            titret([25, 40, 60]);
            setTimeout(function () {
                yb.classList.add('yb-tamam');
                var bas = performance.now();
                (function sol(z) { var u = sinirla((z - bas) / 900, 0, 1); ciz(1 - u); if (u < 1) requestAnimationFrame(sol); })(bas);
                parca.style.opacity = '0';
                setTimeout(function () { P.ac(); P.kapat(1100); }, 1500);
            }, 560);
        }
        var surukle = null;
        parca.addEventListener('pointerdown', function (e) {
            if (yerlesti || !hedef) return;
            e.preventDefault(); P.cal();
            try { parca.setPointerCapture(e.pointerId); } catch (x) { }
            surukle = { x: e.clientX - konum.x, y: e.clientY - konum.y };
            parca.style.transition = 'none'; yb.classList.add('yb-surukle');
        });
        parca.addEventListener('pointermove', function (e) {
            if (!surukle) return;
            konum = { x: e.clientX - surukle.x, y: e.clientY - surukle.y };
            parca.style.transform = 'translate(' + konum.x + 'px,' + konum.y + 'px) scale(1.06)';
            var yakin = Math.hypot(konum.x - hedef.x, konum.y - hedef.y) < Math.max(36, B.pw * .3);
            yb.classList.toggle('yb-yakin', yakin);
        });
        function birak() {
            if (!surukle) return;
            surukle = null; yb.classList.remove('yb-surukle', 'yb-yakin'); P.cal();
            if (Math.hypot(konum.x - hedef.x, konum.y - hedef.y) < Math.max(36, B.pw * .3)) tamamla();
            else git(dinlenme, true);
        }
        parca.addEventListener('pointerup', birak);
        parca.addEventListener('pointercancel', birak);
        dugme.addEventListener('click', function () { if (!yerlesti && hedef) tamamla(); });
        resimYukle(yb.getAttribute('data-kapak')).then(function (r) {
            if (!r) { yb.classList.add('yb-fotosuz'); dugme.addEventListener('click', function () { P.cal(); P.ac(); P.kapat(800); }); return; }
            resim = r;
            requestAnimationFrame(function () { yerlestir(); yb.classList.add('yb-hazir'); });
        });
        window.addEventListener('resize', function () { if (resim && !yerlesti) yerlestir(); });
        return true;
    }

    /* ================= Telefonu salla ================= */
    function salla() {
        var sl = zarf.querySelector('.sl');
        if (!sl) return false;
        var noktalar = sl.querySelectorAll('.sl-noktalar i'), tuval = sl.querySelector('[data-konfeti]');
        var say = 0, son = 0, bitti = false, onceki = null, izin = false;
        function sallandi() {
            var simdi = performance.now();
            if (bitti || simdi - son < 380) return;
            son = simdi; say++;
            P.cal();
            titret(45);
            sl.classList.remove('sl-sars'); void sl.offsetWidth; sl.classList.add('sl-sars');
            if (noktalar[say - 1]) noktalar[say - 1].classList.add('dolu');
            var r = sl.querySelector('.sl-top').getBoundingClientRect(), tr = tuval.getBoundingClientRect();
            if (say < 3) konfeti(tuval, { x: r.left - tr.left + r.width / 2, y: r.top - tr.top + r.height / 2, adet: 40, guc: 6 });
            else {
                bitti = true;
                sl.classList.add('sl-patla');
                titret([60, 40, 120]);
                konfeti(tuval, { x: r.left - tr.left + r.width / 2, y: r.top - tr.top + r.height / 2, adet: 260, guc: 15, renkler: ['#f5d27a', '#fff3c4', '#e8b04a', '#ffffff', '#d4a13a'] });
                P.ac();
                setTimeout(function () { P.kapat(1000); }, az ? 300 : 1500);
            }
        }
        function hareket(e) {
            var a = e.accelerationIncludingGravity || e.acceleration;
            if (!a || a.x == null) return;
            if (onceki) {
                var fark = Math.abs(a.x - onceki.x) + Math.abs(a.y - onceki.y) + Math.abs((a.z || 0) - (onceki.z || 0));
                if (fark > 22) sallandi();
            }
            onceki = { x: a.x, y: a.y, z: a.z };
        }
        function izinIste() {
            if (izin) return; izin = true;
            var D = window.DeviceMotionEvent;
            if (D && typeof D.requestPermission === 'function') D.requestPermission().then(function (s) { if (s === 'granted') window.addEventListener('devicemotion', hareket); }, function () { });
            else if (D) window.addEventListener('devicemotion', hareket);
        }
        if (!(window.DeviceMotionEvent && typeof window.DeviceMotionEvent.requestPermission === 'function')) izinIste();
        // Sensör yoksa ya da izin verilmezse düğmeye ve topa her dokunuş bir sallama sayılır
        dugme.addEventListener('click', function () { izinIste(); sallandi(); });
        sl.querySelector('.sl-top').addEventListener('click', function () { izinIste(); sallandi(); });
        return true;
    }

    /* ================= Mumları üfle ================= */
    function ufle() {
        var uf = zarf.querySelector('.uf');
        if (!uf) return false;
        var mumlar = Array.prototype.slice.call(uf.querySelectorAll('[data-mum]')), ipucu = uf.querySelector('[data-uf-ipucu]'), olcer = uf.querySelector('[data-uf-olcer]');
        var tuval = uf.querySelector('[data-konfeti]'), akis = null, bitti = false, dinliyor = false, mikVar = false, ipucuZaman = 0;
        function sondur(m) {
            if (m.classList.contains('sondu')) return;
            m.classList.add('sondu'); titret(15);
            if (mumlar.every(function (x) { return x.classList.contains('sondu'); })) kutla();
        }
        function siradaki() { var m = mumlar.filter(function (x) { return !x.classList.contains('sondu'); }); if (m.length) sondur(m[Math.floor(Math.random() * m.length)]); }
        function durdur() { if (akis) { akis.getTracks().forEach(function (t) { t.stop(); }); akis = null; } dinliyor = false; uf.classList.remove('uf-dinliyor'); }
        function kutla() {
            if (bitti) return; bitti = true; durdur();
            P.cal(); P.ac();
            uf.classList.add('uf-bitti');
            setTimeout(function () { konfeti(tuval, { adet: 220, guc: 13, y: innerHeight * .45 }); }, 500);
            setTimeout(function () { P.kapat(1000); }, az ? 600 : 2300);
        }
        function mikrofon() {
            if (dinliyor || bitti) return;
            if (!navigator.mediaDevices || !navigator.mediaDevices.getUserMedia || !(window.AudioContext || window.webkitAudioContext)) { dokunmaModu(); return; }
            dinliyor = true;
            navigator.mediaDevices.getUserMedia({ audio: { echoCancellation: false, noiseSuppression: false, autoGainControl: false } }).then(function (s) {
                akis = s; mikVar = true;
                var AC = window.AudioContext || window.webkitAudioContext, ac = new AC(), kaynak = ac.createMediaStreamSource(s), an = ac.createAnalyser();
                an.fftSize = 1024; kaynak.connect(an);
                var veri = new Uint8Array(an.fftSize), guclu = 0, sonSondu = 0;
                uf.classList.add('uf-dinliyor'); ipucu.textContent = 'Şimdi üfleyin!';
                (function dinle(z) {
                    if (!dinliyor) { try { ac.close(); } catch (e) { } return; }
                    an.getByteTimeDomainData(veri);
                    var t = 0; for (var i = 0; i < veri.length; i++) { var v = (veri[i] - 128) / 128; t += v * v; }
                    var rms = Math.sqrt(t / veri.length);
                    olcer.style.setProperty('--seviye', Math.min(1, rms * 5).toFixed(3));
                    // Üfleme: yüksek ve süren ses
                    if (rms > .12) guclu++; else guclu = Math.max(0, guclu - 2);
                    if (guclu > 5 && z - sonSondu > 170) { siradaki(); sonSondu = z; }
                    uf.style.setProperty('--ruzgar', Math.min(1, rms * 4).toFixed(3));
                    requestAnimationFrame(dinle);
                })(performance.now());
                ipucuZaman = setTimeout(function () { if (!bitti) ipucu.textContent = 'Biraz daha güçlü üfleyin ya da mumlara dokunun'; }, 6000);
            }, function () { dinliyor = false; dokunmaModu(); });
        }
        function dokunmaModu() {
            uf.classList.add('uf-dokun');
            ipucu.textContent = 'Mumlara dokunarak söndürün';
        }
        mumlar.forEach(function (m) { m.addEventListener('click', function () { P.cal(); sondur(m); }); });
        var basildi = 0;
        dugme.addEventListener('click', function () {
            P.cal(); basildi++;
            if (basildi === 1) mikrofon();
            else mumlar.forEach(function (m, i) { setTimeout(function () { sondur(m); }, i * 120); });   // ikinci basış: hepsini söndür
        });
        return true;
    }

    /* ================= Şimdi çalıyor ================= */
    function calan() {
        var cl = zarf.querySelector('.cl');
        if (!cl) return false;
        var satirlar = cl.querySelectorAll('[data-cl-satir]'), gecen = cl.querySelector('[data-cl-gecen]'), kalan = cl.querySelector('[data-cl-kalan]');
        var sozler = cl.querySelector('.cl-sozler'), basladi = false;
        dugme.addEventListener('click', function () {
            if (basladi) return; basladi = true;
            P.cal();
            cl.classList.add('cl-caliyor');
            var gec = az ? 500 : 1900, sure = 700 + satirlar.length * gec, bas = performance.now(), toplam = 204;
            (function ilerle(z) {
                var u = sinirla((z - bas) / sure, 0, 1), sn = Math.floor(u * sure / 1000);
                cl.style.setProperty('--ilerleme', u.toFixed(4));
                gecen.textContent = Math.floor(sn / 60) + ':' + ('0' + sn % 60).slice(-2);
                var k = toplam - sn; kalan.textContent = '-' + Math.floor(k / 60) + ':' + ('0' + k % 60).slice(-2);
                if (u < 1) requestAnimationFrame(ilerle);
            })(bas);
            satirlar.forEach(function (p, i) {
                setTimeout(function () {
                    satirlar.forEach(function (q, j) { q.classList.toggle('simdi', j === i); q.classList.toggle('gecti', j < i); });
                    sozler.style.setProperty('--kay', -(p.offsetTop - sozler.clientHeight * .32) + 'px');
                }, 700 + i * gec);
            });
            setTimeout(function () { cl.classList.add('cl-bitti'); P.ac(); }, sure + 300);
            setTimeout(function () { P.kapat(1100); }, sure + 900);
        });
        return true;
    }

    /* ================= El feneri ================= */
    function isik() {
        var ik = zarf.querySelector('[data-isik]');
        if (!ik) return false;
        var r = 0, hedefR = 0, yol = 0, son = null, bitti = false, oto = false, basla = 0;
        function konum(x, y) {
            var b = ik.getBoundingClientRect();
            ik.style.setProperty('--x', (x - b.left) + 'px'); ik.style.setProperty('--y', (y - b.top) + 'px');
            if (son) yol += Math.hypot(x - son.x, y - son.y);
            son = { x: x, y: y };
            if (!basla) { basla = performance.now(); ik.classList.add('ik-yandi'); P.cal(); setTimeout(ac, 9000); }
            hedefR = Math.max(hedefR, 95);
            if (!bitti && (yol > 3200 || performance.now() - basla > 7500)) ac();
        }
        (function boyut() { r += (hedefR - r) * .12; ik.style.setProperty('--r', r.toFixed(1) + 'px'); if (!bitti || r < hedefR - 1) requestAnimationFrame(boyut); })();
        function ac() {
            if (bitti) return; bitti = true;
            ik.classList.add('ik-acik'); hedefR = Math.max(innerWidth, innerHeight) * 1.6;
            titret(25);
            setTimeout(function () { P.ac(); P.kapat(1000); }, az ? 300 : 1500);
        }
        zarf.addEventListener('pointerdown', function (e) { if (e.target.closest('[data-zarf-ac]')) return; konum(e.clientX, e.clientY); });
        zarf.addEventListener('pointermove', function (e) { if (oto || bitti || e.target.closest('[data-zarf-ac]')) return; if (e.pointerType === 'mouse' || e.buttons) konum(e.clientX, e.clientY); });
        dugme.addEventListener('click', function () {
            if (bitti || oto) return; oto = true;
            var b = ik.getBoundingClientRect(), t0 = performance.now(), sure = az ? 200 : 2600;
            (function gez(z) {
                var u = (z - t0) / sure, a = u * Math.PI * 2.2;
                konum(b.left + b.width * (.5 + Math.sin(a) * .3), b.top + b.height * (.42 + Math.sin(a * 1.7) * .22));
                if (u < 1) requestAnimationFrame(gez); else ac();
            })(t0);
        });
        return true;
    }

    /* ================= Kumsala yazı ================= */
    function kumsal() {
        var ks = zarf.querySelector('[data-kumsal]');
        if (!ks) return false;
        var tuval = ks.querySelector('.ks-kum'), t = null, uzunluk = 0, son = null, bitti = false, basili = false;
        function kum(islak) {
            t = tuvalHazirla(tuval); var c = t.c, w = t.w, h = t.h;
            var g = c.createLinearGradient(0, 0, 0, h);
            g.addColorStop(0, islak ? '#cdb48b' : '#eddcbe'); g.addColorStop(1, islak ? '#bfa47a' : '#dcc39c');
            c.fillStyle = g; c.fillRect(0, 0, w, h);
            var tohum = 3; function rs() { tohum = (tohum * 9301 + 49297) % 233280; return tohum / 233280; }
            for (var y = 10; y < h; y += 15) {   // rüzgâr dalgacıkları
                c.beginPath(); c.moveTo(0, y);
                for (var x = 0; x <= w; x += 12) c.lineTo(x, y + Math.sin(x / 38 + y * .7) * 3);
                c.strokeStyle = 'rgba(150,115,70,.07)'; c.lineWidth = 2; c.stroke();
            }
            for (var i = 0; i < w * h / 26; i++) {
                c.fillStyle = rs() > .5 ? 'rgba(255,250,238,' + (rs() * .5) + ')' : 'rgba(120,90,50,' + (rs() * .35) + ')';
                c.fillRect(rs() * w, rs() * h, 1 + rs(), 1 + rs());
            }
        }
        function ciz(x, y) {
            var c = t.c;
            if (son) {
                c.lineCap = c.lineJoin = 'round';
                c.strokeStyle = 'rgba(255,248,232,.55)'; c.lineWidth = 11; c.beginPath(); c.moveTo(son.x + 1.5, son.y + 2.5); c.lineTo(x + 1.5, y + 2.5); c.stroke();
                c.strokeStyle = 'rgba(122,88,48,.55)'; c.lineWidth = 9; c.beginPath(); c.moveTo(son.x, son.y); c.lineTo(x, y); c.stroke();
                c.strokeStyle = 'rgba(96,66,34,.35)'; c.lineWidth = 4; c.beginPath(); c.moveTo(son.x - 1, son.y - 1); c.lineTo(x - 1, y - 1); c.stroke();
                uzunluk += Math.hypot(x - son.x, y - son.y);
            }
            son = { x: x, y: y };
            if (!bitti && uzunluk > 1100) dalga();
        }
        function yerel(e) { var b = tuval.getBoundingClientRect(); return { x: e.clientX - b.left, y: e.clientY - b.top }; }
        tuval.addEventListener('pointerdown', function (e) { if (bitti) return; basili = true; P.cal(); ks.classList.add('ks-ciziyor'); try { tuval.setPointerCapture(e.pointerId); } catch (x) { } son = null; var k = yerel(e); ciz(k.x, k.y); });
        tuval.addEventListener('pointermove', function (e) { if (!basili || bitti) return; var k = yerel(e); ciz(k.x, k.y); });
        ['pointerup', 'pointercancel'].forEach(function (o) { tuval.addEventListener(o, function () { basili = false; son = null; if (!bitti && uzunluk > 420) setTimeout(dalga, 500); }); });
        function dalga() {
            if (bitti) return; bitti = true;
            ks.classList.add('ks-dalga-gel');
            setTimeout(function () { kum(true); ks.classList.add('ks-yazili'); }, az ? 100 : 1250);
            setTimeout(function () { kum(false); }, az ? 200 : 3200);
            setTimeout(function () { P.ac(); P.kapat(1100); }, az ? 800 : 5200);
        }
        dugme.addEventListener('click', function () {   // kalbi kendiliğinden çiz
            if (bitti) return; P.cal(); ks.classList.add('ks-ciziyor');
            var w = t.w, h = t.h, cx = w / 2, cy = h * .45, s = Math.min(w, h) * .018, t0 = performance.now(), sure = az ? 200 : 1800; son = null;
            (function adim(z) {
                var u = sinirla((z - t0) / sure, 0, 1), a = u * Math.PI * 2;
                ciz(cx + s * 16 * Math.pow(Math.sin(a), 3), cy - s * (13 * Math.cos(a) - 5 * Math.cos(2 * a) - 2 * Math.cos(3 * a) - Math.cos(4 * a)));
                if (u < 1) requestAnimationFrame(adim); else setTimeout(dalga, 400);
            })(t0);
        });
        kum(false);
        return true;
    }

    /* ================= Uçak penceresi ================= */
    function ucak() {
        var pen = zarf.querySelector('[data-ucak]');
        if (!pen) return false;
        var kep = pen.querySelector('[data-kepenk]'), uc = zarf.querySelector('.uc'), acik = false, s = null, oran = 0;
        function ayarla(o, gecis) { oran = sinirla(o, 0, 1); kep.style.transition = gecis ? 'transform .7s cubic-bezier(.3,.9,.3,1)' : 'none'; kep.style.transform = 'translateY(' + (-oran * 100) + '%)'; }
        function ac() {
            if (acik) return; acik = true; P.cal();
            ayarla(1, true); uc.classList.add('uc-kalkti');
            setTimeout(function () { uc.classList.add('uc-yaklas'); P.ac(); }, az ? 200 : 1500);
            setTimeout(function () { P.kapat(1000); }, az ? 500 : 2600);
        }
        kep.addEventListener('pointerdown', function (e) { if (acik) return; e.preventDefault(); P.cal(); s = { y: e.clientY, o: oran, h: pen.clientHeight }; try { kep.setPointerCapture(e.pointerId); } catch (x) { } uc.classList.add('uc-tutuldu'); });
        kep.addEventListener('pointermove', function (e) { if (!s) return; ayarla(s.o + (s.y - e.clientY) / s.h); });
        function birak() { if (!s) return; s = null; uc.classList.remove('uc-tutuldu'); if (oran > .4) ac(); else ayarla(0, true); }
        kep.addEventListener('pointerup', birak); kep.addEventListener('pointercancel', birak);
        dugme.addEventListener('click', ac);
        return true;
    }

    var hazir = false;
    if (perdeAcik && dugme && zarf.hasAttribute('data-zarf-bekle')) {
        var f = { arama: arama, mesaj: mesaj, bugu: bugu, yapboz: yapboz, salla: salla, ufle: ufle, kazi: kazi, calan: calan, isik: isik, kumsal: kumsal, ucak: ucak }[stil];
        hazir = f ? f() : false;
        if (hazir) window.PremiumAcilis = true;
    }

    /* ================= Gün batımından geceye (kahraman) ================= */
    function gungece() {
        var gg = document.querySelector('[data-gungece]');
        if (!gg) return;
        var kaydir = gg.querySelector('[data-gg-kaydir]'), dokundu = false;
        function ayarla(g) { gg.style.setProperty('--g', g.toFixed(3)); kaydir.value = Math.round(g * 100); }
        kaydir.addEventListener('input', function () { dokundu = true; gg.style.setProperty('--g', (kaydir.value / 100).toFixed(3)); });
        acilinca(function (anlik) {
            if (az) { ayarla(1); return; }
            var bas = performance.now() + (anlik ? 400 : 900), sure = 5200;
            (function oyna(z) {
                if (dokundu) return;
                var u = sinirla((z - bas) / sure, 0, 1);
                ayarla(yumusak(u));
                if (u < 1) requestAnimationFrame(oyna); else gg.classList.add('gg-bitti');
            })(performance.now());
        });
    }
    if (stil === 'gungece') gungece();
})();

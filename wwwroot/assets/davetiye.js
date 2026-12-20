/* ÇevikPos Online Davetiye — zarf, müzik, geri sayım, galeri, LCV */
(function () {
    'use strict';

    var muzik = document.querySelector('[data-muzik]');
    var muzikDugme = document.querySelector('[data-muzik-dugme]');

    function muzikDurumu(caliyor) {
        if (muzikDugme) muzikDugme.setAttribute('aria-pressed', caliyor ? 'true' : 'false');
    }
    var bildirimGosterildi = false;
    function cal() {
        if (!muzik) return;
        var s = muzik.play();
        if (s && s.then) s.then(function () {
            muzikDurumu(true);
            var b = document.querySelector('[data-muzik-bildirim]');
            if (b && !bildirimGosterildi) { bildirimGosterildi = true; b.hidden = false; setTimeout(function () { b.hidden = true; }, 4200); }
        }, function () { muzikDurumu(false); });
    }
    var hareketAz = window.matchMedia && window.matchMedia('(prefers-reduced-motion: reduce)').matches;

    // Başlıkları harflere böl: her harf sırayla belirir
    document.querySelectorAll('.bolum-baslik').forEach(function (b) { b.setAttribute('data-harf', ''); });
    document.querySelectorAll('[data-harf]').forEach(function (el) {
        var metin = el.textContent.replace(/\s+/g, ' ').trim();
        var gecikme = parseFloat(el.getAttribute('data-harf-gecikme') || '0');
        el.setAttribute('aria-label', metin);
        el.textContent = '';
        // Harfler kelime kutularına konur: satır kelimenin ortasından bölünmez
        var sira = 0;
        metin.split(' ').forEach(function (kelime, k) {
            if (k > 0) { el.appendChild(document.createTextNode(' ')); sira++; }
            var kutu = document.createElement('span');
            kutu.className = 'kelime';
            kutu.setAttribute('aria-hidden', 'true');
            Array.from(kelime).forEach(function (h) {
                var s = document.createElement('span');
                s.className = 'harf';
                s.style.setProperty('--i', sira++);
                if (gecikme) s.style.setProperty('--hg', gecikme + 's');
                s.textContent = h;
                kutu.appendChild(s);
            });
            el.appendChild(kutu);
        });
    });
    if (muzik && muzikDugme) {
        muzikDugme.hidden = false;
        muzikDugme.addEventListener('click', function () {
            if (muzik.paused) cal(); else { muzik.pause(); muzikDurumu(false); }
        });
    }

    // Bölümler ekrana girince yumuşakça belirsin
    var gozlemci = 'IntersectionObserver' in window ? new IntersectionObserver(function (girdiler) {
        girdiler.forEach(function (g) {
            if (g.isIntersecting) { g.target.classList.add('gorundu'); gozlemci.unobserve(g.target); }
        });
    }, { rootMargin: '0px 0px -8% 0px' }) : null;
    function gozle(b) {
        if (gozlemci) gozlemci.observe(b); else b.classList.add('gorundu');
        // Güvenlik: gözlemci bir nedenle tetiklenmezse içerik gizli kalmasın
        setTimeout(function () { b.classList.add('gorundu'); }, 4000);
    }

    // Zarf: dokununca açılır, müzik bu dokunuşla başlar (tarayıcılar kendiliğinden çalmaya izin vermez)
    var zarf = document.querySelector('[data-zarf]');
    var sahneVar = !!document.querySelector('[data-sahne]');
    var acBolumleri = function (anlik) {
        anlik = anlik === true;
        document.body.classList.add('acildi');
        if (anlik && sahneVar) document.body.classList.add('sahne-anlik');
        document.querySelectorAll('.bolum, [data-anim], .susleme-ciz, [data-harf]:not(.giris-harf)').forEach(gozle);
        // Kahramandaki isimler perde kalkarken yazılır
        document.querySelectorAll('.giris-harf').forEach(function (el) {
            var g = anlik && sahneVar ? 0 : parseFloat(el.getAttribute('data-harf-gecikme') || '0');
            el.querySelectorAll('.harf').forEach(function (h) { h.style.setProperty('--hg', (0.45 + g) + 's'); });
            requestAnimationFrame(function () { el.classList.add('gorundu'); });
        });
        yapraklariBaslat();
        daktiloBaslat();
        sahneBaslat(anlik);
    };
    if (zarf && !zarf.hidden) {
        var ac = zarf.querySelector('[data-zarf-ac]');
        ac.focus({ preventScroll: true });
        // Premium bekleyen açılışlar: deneyimi davetiye-premium.js oynatır, bitince DavetiyePerde.kapat çağırır
        var bekle = zarf.hasAttribute('data-zarf-bekle');
        if (bekle) {
            window.DavetiyePerde = {
                cal: cal,
                ac: function () { zarf.classList.add('acildi'); window.scrollTo(0, 0); },
                kapat: function (sure) {
                    if (zarf.classList.contains('kapaniyor')) return;
                    sure = sure || 900;
                    zarf.classList.add('acildi', 'kapaniyor');
                    zarf.style.setProperty('--kapanis', sure + 'ms');
                    setTimeout(function () { zarf.hidden = true; }, sure);
                    setTimeout(acBolumleri, Math.round(sure * 0.35));
                }
            };
        }
        ac.addEventListener('click', function () {
            if (bekle && window.PremiumAcilis) return;
            cal();
            zarf.classList.add('acildi');
            window.scrollTo(0, 0);
            var sure = parseInt(zarf.getAttribute('data-zarf'), 10) || 950;
            setTimeout(function () { zarf.hidden = true; }, sure);
            // Uzun açılış sahnelerinde kahraman animasyonları perde kalkarken başlasın
            setTimeout(acBolumleri, Math.max(0, sure - 1300));
        });
    } else {
        acBolumleri(true);
    }

    // Geri sayım
    var gs = document.querySelector('[data-geri-sayim]');
    var sayac = document.querySelector('[data-sayac]');
    if (gs && sayac) {
        var hedef = Date.parse(gs.getAttribute('data-geri-sayim'));
        var yaz = function (s, v) { var e = sayac.querySelector('[data-' + s + ']'); if (e) e.textContent = v; };
        var iki = function (n) { return n < 10 ? '0' + n : '' + n; };
        var halka = function (k, oran) {
            var c = sayac.querySelector('[data-halka="' + k + '"]');
            if (c) c.style.strokeDashoffset = String(1 - oran);
        };
        var guncelle = function () {
            var kalan = Math.max(0, hedef - Date.now());
            if (kalan === 0) {
                sayac.hidden = true;
                var b = document.querySelector('[data-bugun]');
                if (b) b.hidden = false;
                return false;
            }
            var sn = Math.floor(kalan / 1000);
            yaz('gun', Math.floor(sn / 86400));
            yaz('saat', iki(Math.floor(sn % 86400 / 3600)));
            yaz('dakika', iki(Math.floor(sn % 3600 / 60)));
            yaz('saniye', iki(sn % 60));
            halka('gun', Math.min(1, Math.floor(sn / 86400) / 100));
            halka('saat', Math.floor(sn % 86400 / 3600) / 24);
            halka('dakika', Math.floor(sn % 3600 / 60) / 60);
            halka('saniye', (sn % 60) / 60);
            return true;
        };
        if (!isNaN(hedef) && guncelle()) {
            var zamanlayici = setInterval(function () { if (!guncelle()) clearInterval(zamanlayici); }, 1000);
        }
    }

    // ---------- Parçacıklar: imza düzenine göre yaprak, yıldız, kelebek, kıvılcım, konfeti, toz ----------
    function yapraklariBaslat() {
        var tuval = document.querySelector('[data-yapraklar]');
        if (!tuval || hareketAz || tuval.dataset.basladi) return;
        tuval.dataset.basladi = '1';
        var tur = tuval.getAttribute('data-yapraklar') || 'yaprak';
        var ctx = tuval.getContext('2d');
        var oran = Math.min(window.devicePixelRatio || 1, 2);
        var en, boy;
        var boyutla = function () {
            en = tuval.clientWidth; boy = tuval.clientHeight;
            tuval.width = en * oran; tuval.height = boy * oran;
            ctx.setTransform(oran, 0, 0, oran, 0, 0);
        };
        boyutla();
        window.addEventListener('resize', boyutla);
        var R = Math.random;
        var mobil = en < 600;
        var renkler = {
            yaprak: [['#fde2e4', '#f7b9c4'], ['#fff6f0', '#f3d1c8'], ['#fbe4d8', '#eab8a6'], ['#ffffff', '#f6dfe3']],
            yesil: [['#a9c49a', '#5f8a5c'], ['#c8d9b4', '#7fa070'], ['#8fb08a', '#4d744f'], ['#d9e4c6', '#9bb68a']],
            konfeti: ['#ff6b8b', '#ffc34d', '#5cc8ff', '#8be28b', '#b38cff', '#ff9f5a'],
            begonvil: [['#f46bb0', '#b8166e'], ['#ff9fcf', '#d6338c'], ['#e4479a', '#9e1360'], ['#ffc6e3', '#e061a6']],
            kalp: ['#f4a7a3', '#f7c6b8', '#b9d3b0', '#f9dccf', '#e98d8f']
        };
        var sayi = { yaprak: mobil ? 16 : 28, yesil: mobil ? 14 : 24, yildiz: mobil ? 70 : 120, kivilcim: mobil ? 26 : 44, konfeti: mobil ? 60 : 100, toz: mobil ? 26 : 40, parilti: mobil ? 34 : 56, begonvil: mobil ? 14 : 24, kar: mobil ? 70 : 120, kabarcik: mobil ? 26 : 42, pul: mobil ? 22 : 36, kalp: mobil ? 12 : 20 }[tur] || 20;
        var parcalar = [];
        var yeni = function (ilk) {
            var p = { x: R() * en, y: ilk ? R() * boy - (tur === 'kivilcim' ? 0 : boy) : -30 - R() * 120, a: R() * 6.28, ev: R() * 6.28 };
            if (tur === 'yildiz') {
                p.y = R() * boy; p.b = .4 + R() * 1.3; p.dev = .01 + R() * .04; p.op = .25 + R() * .6;
            } else if (tur === 'kivilcim') {
                p.y = ilk ? R() * boy : boy + 10 + R() * 60; p.b = .8 + R() * 2; p.hy = -(.35 + R() * .9); p.hx = -.2 + R() * .4; p.dev = .05 + R() * .08; p.op = .5 + R() * .5; p.omur = 0;
            } else if (tur === 'konfeti') {
                p.r = renkler.konfeti[Math.floor(R() * 6)]; p.b = 4 + R() * 5; p.hy = 1 + R() * 1.6; p.hx = -.5 + R(); p.da = (-.5 + R()) * .2; p.dev = .05 + R() * .1; p.op = .9;
                if (ilk === 'patla') { p.x = en / 2 + (-.5 + R()) * 60; p.y = boy * .55; var aci = -Math.PI / 2 + (-.5 + R()) * 2.2, h = 6 + R() * 10; p.vx = Math.cos(aci) * h; p.vy = Math.sin(aci) * h; }
                else if (ilk) { p.y = -R() * boy; }
            } else if (tur === 'parilti') {
                var altin = document.body.classList.contains('stil-sehzade') || document.body.classList.contains('stil-deco');
                var pr = altin ? ['#ffe7a3', '#f3c969', '#fff6dc'] : ['#ffffff', '#f6c9cf', '#f3d9a8'];
                p.r = pr[Math.floor(R() * 3)]; p.y = ilk ? R() * boy : -10; p.b = 2 + R() * 5; p.hy = .08 + R() * .25; p.hx = -.1 + R() * .2; p.dev = .02 + R() * .05; p.op = .5 + R() * .5;
            } else if (tur === 'kar') {
                p.y = ilk ? R() * boy : -10; p.b = .8 + R() * 2.6; p.hy = .35 + p.b * .28; p.hx = -.2 + R() * .4; p.dev = .01 + R() * .02; p.op = .45 + R() * .5;
            } else if (tur === 'kabarcik') {
                p.y = ilk ? R() * boy : boy + 10 + R() * 40; p.b = 2 + R() * 7; p.hy = -(.4 + R() * .9); p.hx = 0; p.dev = .02 + R() * .04; p.op = .35 + R() * .45;
            } else if (tur === 'pul') {
                p.y = ilk ? R() * boy - boy : -20; p.b = 3 + R() * 4; p.hy = .5 + R() * .8; p.hx = -.2 + R() * .4; p.dev = .05 + R() * .07; p.op = .7 + R() * .3;
            } else if (tur === 'kalp') {
                p.r = renkler.kalp[Math.floor(R() * renkler.kalp.length)]; p.y = ilk ? R() * boy - boy : -20; p.b = 6 + R() * 7; p.hy = .4 + R() * .6; p.hx = -.2 + R() * .4; p.da = (-.5 + R()) * .02; p.dev = .02 + R() * .03; p.op = .7 + R() * .3;
            } else if (tur === 'toz') {
                p.y = R() * boy; p.b = .8 + R() * 2.2; p.hy = -.05 - R() * .15; p.hx = -.15 + R() * .3; p.dev = .01 + R() * .02; p.op = .15 + R() * .35;
            } else {
                var liste = renkler[tur] || renkler.yaprak;
                p.r = liste[Math.floor(R() * liste.length)]; p.b = 7 + R() * 9; p.hy = .5 + R() * 1.1; p.hx = -.3 + R() * .6;
                p.da = (-.5 + R()) * .04; p.dev = .02 + R() * .03; p.sal = .6 + R() * 1.4; p.op = .45 + R() * .4; p.altin = tur === 'yaprak' && R() < .14;
            }
            return p;
        };
        for (var i = 0; i < sayi; i++) parcalar.push(yeni(true));
        if (tur === 'konfeti') for (var k = 0; k < (mobil ? 90 : 140); k++) parcalar.push(yeni('patla'));

        // Kelebekler (botanik) ve kayan yıldızlar (gece)
        var kelebekler = [];
        if (tur === 'yesil') for (var c = 0; c < 3; c++) kelebekler.push({ x: R() * en, y: boy * (.2 + R() * .6), t: R() * 100, h: .6 + R() * .5, r: ['#e8a87c', '#f2d0a4', '#c9a0dc'][c] });
        var kayan = null, sonrakiKayan = 1500;

        var yaprakCiz = function (p) {
            ctx.save(); ctx.translate(p.x, p.y); ctx.rotate(p.a); ctx.scale(Math.cos(p.ev), 1); ctx.globalAlpha = p.op;
            if (p.altin) { ctx.fillStyle = '#e8c87c'; ctx.beginPath(); ctx.arc(0, 0, p.b * .18, 0, 6.28); ctx.fill(); }
            else {
                var g = ctx.createLinearGradient(0, -p.b, 0, p.b); g.addColorStop(0, p.r[0]); g.addColorStop(1, p.r[1]); ctx.fillStyle = g;
                ctx.beginPath();
                if (tur === 'yesil') { ctx.moveTo(0, -p.b * 1.2); ctx.quadraticCurveTo(p.b * .75, 0, 0, p.b * 1.2); ctx.quadraticCurveTo(-p.b * .75, 0, 0, -p.b * 1.2); }
                else { ctx.moveTo(0, -p.b); ctx.bezierCurveTo(p.b * .9, -p.b * .6, p.b * .55, p.b * .8, 0, p.b); ctx.bezierCurveTo(-p.b * .55, p.b * .8, -p.b * .9, -p.b * .6, 0, -p.b); }
                ctx.fill();
                if (tur === 'yesil') { ctx.strokeStyle = 'rgba(255,255,255,.35)'; ctx.lineWidth = .8; ctx.beginPath(); ctx.moveTo(0, -p.b); ctx.lineTo(0, p.b); ctx.stroke(); }
            }
            ctx.restore();
        };
        var parlakNokta = function (x, y, r, renk, op) {
            ctx.globalAlpha = op; var g = ctx.createRadialGradient(x, y, 0, x, y, r * 4); g.addColorStop(0, renk); g.addColorStop(1, 'rgba(0,0,0,0)');
            ctx.fillStyle = g; ctx.beginPath(); ctx.arc(x, y, r * 4, 0, 6.28); ctx.fill();
        };
        var son = 0;
        var kare = function (t) {
            var dt = Math.min(3, (t - son) / 16.7 || 1); son = t;
            ctx.clearRect(0, 0, en, boy);
            for (var i = 0; i < parcalar.length; i++) {
                var p = parcalar[i];
                p.ev += (p.dev || .02) * dt;
                if (tur === 'yildiz') {
                    var op = p.op * (.55 + .45 * Math.sin(p.ev));
                    ctx.globalAlpha = op; ctx.fillStyle = '#fff8e6'; ctx.beginPath(); ctx.arc(p.x, p.y, p.b, 0, 6.28); ctx.fill();
                    if (p.b > 1.3) { ctx.globalAlpha = op * .5; ctx.fillRect(p.x - p.b * 3, p.y - .3, p.b * 6, .6); ctx.fillRect(p.x - .3, p.y - p.b * 3, .6, p.b * 6); }
                    continue;
                }
                if (tur === 'kivilcim') {
                    p.y += p.hy * dt; p.x += (p.hx + Math.sin(p.ev) * .4) * dt;
                    parlakNokta(p.x, p.y, p.b, '#ffd27a', p.op * (.6 + .4 * Math.sin(p.ev * 3)));
                    if (p.y < -20) parcalar[i] = yeni(false);
                    continue;
                }
                if (tur === 'parilti') {
                    p.y += p.hy * dt; p.x += p.hx * dt;
                    var sk = Math.max(0, Math.sin(p.ev)), r = p.b * (.25 + sk * .75);
                    parlakNokta(p.x, p.y, r * .35, p.r, p.op * sk * .7);
                    ctx.globalAlpha = p.op * (.2 + sk * .8); ctx.fillStyle = p.r; ctx.beginPath();
                    ctx.moveTo(p.x, p.y - r * 2); ctx.quadraticCurveTo(p.x, p.y, p.x + r * 2, p.y); ctx.quadraticCurveTo(p.x, p.y, p.x, p.y + r * 2);
                    ctx.quadraticCurveTo(p.x, p.y, p.x - r * 2, p.y); ctx.quadraticCurveTo(p.x, p.y, p.x, p.y - r * 2); ctx.fill();
                    if (p.y > boy + 10) parcalar[i] = yeni(false);
                    continue;
                }
                if (tur === 'kar') {
                    p.y += p.hy * dt; p.x += (p.hx + Math.sin(p.ev) * .5) * dt;
                    ctx.globalAlpha = p.op; ctx.fillStyle = '#ffffff'; ctx.beginPath(); ctx.arc(p.x, p.y, p.b, 0, 6.28); ctx.fill();
                    if (p.y > boy + 10) parcalar[i] = yeni(false);
                    continue;
                }
                if (tur === 'kabarcik') {
                    p.y += p.hy * dt; p.x += Math.sin(p.ev) * .45 * dt;
                    ctx.globalAlpha = p.op; ctx.strokeStyle = 'rgba(255,255,255,.85)'; ctx.lineWidth = 1; ctx.beginPath(); ctx.arc(p.x, p.y, p.b, 0, 6.28); ctx.stroke();
                    ctx.fillStyle = 'rgba(255,255,255,.18)'; ctx.fill();
                    ctx.fillStyle = 'rgba(255,255,255,.9)'; ctx.beginPath(); ctx.arc(p.x - p.b * .35, p.y - p.b * .35, p.b * .22, 0, 6.28); ctx.fill();
                    if (p.y < -20) parcalar[i] = yeni(false);
                    continue;
                }
                if (tur === 'pul') {
                    p.y += p.hy * dt; p.x += (p.hx + Math.sin(p.ev * .5) * .3) * dt;
                    var yuz = Math.cos(p.ev);
                    ctx.save(); ctx.translate(p.x, p.y); ctx.scale(Math.max(.12, Math.abs(yuz)), 1); ctx.globalAlpha = p.op;
                    var gp = ctx.createRadialGradient(-p.b * .3, -p.b * .3, 0, 0, 0, p.b); gp.addColorStop(0, '#fff6d0'); gp.addColorStop(.5, '#f0c35a'); gp.addColorStop(1, '#a8741f');
                    ctx.fillStyle = gp; ctx.beginPath(); ctx.arc(0, 0, p.b, 0, 6.28); ctx.fill(); ctx.restore();
                    if (yuz > .92) parlakNokta(p.x, p.y, p.b * .4, 'rgba(255,240,200,.9)', p.op * .8);
                    if (p.y > boy + 20) parcalar[i] = yeni(false);
                    continue;
                }
                if (tur === 'kalp') {
                    p.y += p.hy * dt; p.x += (p.hx + Math.sin(p.ev) * .6) * dt; p.a += p.da * dt;
                    ctx.save(); ctx.translate(p.x, p.y); ctx.rotate(p.a + Math.sin(p.ev) * .3); ctx.globalAlpha = p.op; ctx.fillStyle = p.r;
                    ctx.shadowColor = 'rgba(120,70,60,.25)'; ctx.shadowBlur = 4; ctx.shadowOffsetY = 2;
                    var s2 = p.b; ctx.beginPath(); ctx.moveTo(0, s2 * .35); ctx.bezierCurveTo(-s2 * 1.1, -s2 * .35, -s2 * .45, -s2 * 1.05, 0, -s2 * .45); ctx.bezierCurveTo(s2 * .45, -s2 * 1.05, s2 * 1.1, -s2 * .35, 0, s2 * .35); ctx.fill(); ctx.restore();
                    if (p.y > boy + 20) parcalar[i] = yeni(false);
                    continue;
                }
                if (tur === 'toz') {
                    p.y += p.hy * dt; p.x += (p.hx + Math.sin(p.ev) * .2) * dt;
                    parlakNokta(p.x, p.y, p.b * .6, 'rgba(255,236,200,.9)', p.op);
                    if (p.y < -10 || p.x < -10 || p.x > en + 10) { parcalar[i] = yeni(true); parcalar[i].y = boy + 5; }
                    continue;
                }
                if (tur === 'konfeti') {
                    if (p.vx !== undefined) { p.x += p.vx * dt; p.y += p.vy * dt; p.vy += .25 * dt; p.vx *= Math.pow(.97, dt); if (p.vy > p.hy) { delete p.vx; } }
                    else { p.y += p.hy * dt; p.x += (p.hx + Math.sin(p.ev) * .8) * dt; }
                    p.a += p.da * dt;
                    ctx.save(); ctx.translate(p.x, p.y); ctx.rotate(p.a); ctx.scale(1, Math.cos(p.ev * 2)); ctx.globalAlpha = p.op; ctx.fillStyle = p.r;
                    ctx.fillRect(-p.b / 2, -p.b / 4, p.b, p.b / 2); ctx.restore();
                    if (p.y > boy + 20) { if (i >= sayi) { parcalar.splice(i, 1); i--; } else parcalar[i] = yeni(false); }
                    continue;
                }
                p.a += p.da * dt; p.y += p.hy * dt; p.x += (p.hx + Math.sin(p.ev) * p.sal * .5) * dt;
                if (p.y > boy + 30 || p.x < -40 || p.x > en + 40) parcalar[i] = yeni(false);
                yaprakCiz(p);
            }
            for (var j = 0; j < kelebekler.length; j++) {
                var b = kelebekler[j]; b.t += .016 * dt;
                b.x += Math.cos(b.t * .7 + j) * b.h * dt; b.y += Math.sin(b.t * 1.3 + j * 2) * b.h * .6 * dt;
                if (b.x < -20) b.x = en + 20; if (b.x > en + 20) b.x = -20; if (b.y < 20) b.y = 20; if (b.y > boy - 20) b.y = boy - 20;
                var kanat = Math.abs(Math.sin(b.t * 14));
                ctx.save(); ctx.translate(b.x, b.y); ctx.rotate(Math.cos(b.t * .7 + j) * .4); ctx.globalAlpha = .85; ctx.fillStyle = b.r;
                for (var s = -1; s <= 1; s += 2) {
                    ctx.save(); ctx.scale(s * (.25 + kanat * .75), 1);
                    ctx.beginPath(); ctx.ellipse(6, -4, 6, 4.5, -.5, 0, 6.28); ctx.fill();
                    ctx.beginPath(); ctx.ellipse(4.5, 3.5, 4, 3, .5, 0, 6.28); ctx.fill(); ctx.restore();
                }
                ctx.fillStyle = '#4a3b2a'; ctx.fillRect(-.8, -6, 1.6, 12); ctx.restore();
            }
            if (tur === 'yildiz') {
                sonrakiKayan -= 16.7 * dt;
                if (!kayan && sonrakiKayan <= 0) { kayan = { x: en * (.3 + R() * .7), y: boy * R() * .4, u: 0 }; sonrakiKayan = 3500 + R() * 4000; }
                if (kayan) {
                    kayan.u += .022 * dt; var kx = kayan.x - kayan.u * 260, ky = kayan.y + kayan.u * 140;
                    var g2 = ctx.createLinearGradient(kx, ky, kx + 90, ky - 48); g2.addColorStop(0, 'rgba(255,248,230,.95)'); g2.addColorStop(1, 'rgba(255,248,230,0)');
                    ctx.globalAlpha = Math.sin(Math.min(1, kayan.u) * Math.PI); ctx.strokeStyle = g2; ctx.lineWidth = 1.6; ctx.beginPath(); ctx.moveTo(kx, ky); ctx.lineTo(kx + 90, ky - 48); ctx.stroke();
                    if (kayan.u >= 1) kayan = null;
                }
            }
            ctx.globalAlpha = 1;
            if (!document.hidden) requestAnimationFrame(kare);
        };
        document.addEventListener('visibilitychange', function () { if (!document.hidden) requestAnimationFrame(kare); });
        requestAnimationFrame(kare);
    }

    // ---------- Sahneli açılış: gelin arabası, balonlar, vapur; ardından kamera gökyüzüne kayar ----------
    function sahneBaslat(anlik) {
        var s = document.querySelector('[data-sahne]');
        if (!s || s.dataset.basladi) return;
        s.dataset.basladi = '1';
        var svg = s.querySelector('.sahne-svg');
        // Kamera, sahnenin data-ust biriminden başlayan bölümünde durur (ufuk altta görünür kalsın)
        var olc = function () {
            var k = svg.clientWidth / 400, ust = parseFloat(s.getAttribute('data-ust') || '0') * k;
            s.style.setProperty('--son', Math.max(0, svg.clientHeight - s.clientHeight - ust) + 'px');
        };
        olc(); window.addEventListener('resize', olc);
        var araba = s.querySelector('#aAraba');
        if (anlik || hareketAz) { s.classList.add('son'); if (araba) araba.style.opacity = 0; return; }
        requestAnimationFrame(function () { requestAnimationFrame(function () { s.classList.add('oynat'); }); });
        if (araba) arabaSur(s, araba);
    }

    function arabaSur(s, araba) {
        var on = s.querySelector('#aOnPlan'), kemer = s.querySelector('#aKemer'), iz = s.querySelector('#aIz');
        var kemerZ = parseFloat(kemer.getAttribute('data-z')), gecti = false;
        on.appendChild(araba);
        var NS = 'http://www.w3.org/2000/svg', yapraklar = [], renk = ['#ffffff', '#fbe1e4', '#fff3e6', '#f7d2d8'];
        var cx = function (z) { return 206 + 58 * Math.sin(z * 0.33 + 0.4) / Math.pow(z, 0.55) - 30 / z; };
        var sure = 4800, bas = null, z0 = 1.85, z1 = 34;
        var kare = function (t) {
            if (bas === null) bas = t;
            var u = Math.min(1, (t - bas) / sure);
            var z = z0 + (z1 - z0) * Math.pow(u, 1.7);
            var y = 900 + 500 / z, x = cx(z), sc = 1 / z;
            y += Math.sin(t / 55) * 0.8 * sc;
            araba.setAttribute('transform', 'translate(' + x.toFixed(2) + ' ' + y.toFixed(2) + ') scale(' + sc.toFixed(4) + ')');
            araba.style.opacity = z > 22 ? Math.max(0, 1 - (z - 22) / 10) : 1;
            if (!gecti && z > kemerZ) { gecti = true; on.insertBefore(araba, kemer); }
            // arkasından savrulan yapraklar
            if (z < 14 && yapraklar.length < 80) {
                for (var k = 0; k < 2; k++) {
                    var e = document.createElementNS(NS, 'ellipse');
                    e.setAttribute('fill', renk[Math.floor(Math.random() * renk.length)]);
                    iz.appendChild(e);
                    yapraklar.push({ e: e, x: x + (Math.random() - .5) * 170 * sc, y: y - (30 + Math.random() * 70) * sc, vx: (Math.random() - .5) * 1.6, vy: .6 + Math.random() * 1.4, r: (2.5 + Math.random() * 3) * Math.max(sc, .25), a: Math.random() * 180, omur: 0 });
                }
            }
            for (var i = yapraklar.length - 1; i >= 0; i--) {
                var p = yapraklar[i];
                p.omur += 16; p.x += p.vx; p.y += p.vy; p.vy += .02; p.r *= 1.006; p.a += 4;
                p.e.setAttribute('cx', p.x.toFixed(1)); p.e.setAttribute('cy', p.y.toFixed(1));
                p.e.setAttribute('rx', p.r.toFixed(2)); p.e.setAttribute('ry', (p.r * (.35 + .25 * Math.abs(Math.sin(p.a / 30)))).toFixed(2));
                p.e.setAttribute('opacity', Math.max(0, 1 - p.omur / 1800).toFixed(2));
                if (p.omur > 1800) { p.e.remove(); yapraklar.splice(i, 1); }
            }
            if (u < 1 || yapraklar.length) requestAnimationFrame(kare);
        };
        setTimeout(function () { requestAnimationFrame(kare); }, 150);
    }

    // ---------- Daktilo yazısı (mektup düzeni) ----------
    function daktiloBaslat() {
        document.querySelectorAll('[data-daktilo]').forEach(function (el) {
            if (el.dataset.yazildi) return; el.dataset.yazildi = '1';
            var metin = el.textContent.trim();
            if (hareketAz) return;
            el.textContent = ''; el.classList.add('yaziyor');
            var i = 0;
            setTimeout(function yaz() {
                el.textContent = metin.slice(0, ++i);
                if (i < metin.length) setTimeout(yaz, 45 + Math.random() * 70); else el.classList.remove('yaziyor');
            }, 700);
        });
    }

    // Masaüstünde kapak fotoğrafı arka plana bulanık yayılır
    var kahramanFoto = document.querySelector('.sin-foto img');
    if (kahramanFoto) document.body.style.setProperty('--arka', 'url("' + kahramanFoto.currentSrc.replace(/"/g, '') + '")');
    if (kahramanFoto && !kahramanFoto.currentSrc) kahramanFoto.addEventListener('load', function () {
        document.body.style.setProperty('--arka', 'url("' + kahramanFoto.currentSrc.replace(/"/g, '') + '")');
    });

    // Kaydırmaya bağlı efektler: kapak paralaksı, program çizgisinin dolması
    var paralaks = document.querySelector('[data-paralaks]');
    var akis = document.querySelector('[data-akis]');
    var akisDolgu = document.querySelector('[data-akis-dolgu]');
    if ((paralaks || akis) && !hareketAz) {
        var bekliyor = false;
        var guncelleKaydir = function () {
            bekliyor = false;
            var y = window.scrollY;
            if (paralaks && y < window.innerHeight * 1.2) paralaks.style.transform = 'translate3d(0,' + (y * .35) + 'px,0)';
            if (akis && akisDolgu) {
                var r = akis.getBoundingClientRect();
                var o = Math.max(0, Math.min(1, (window.innerHeight * .75 - r.top) / r.height));
                akis.style.setProperty('--dolgu', (o * 100) + '%');
            }
        };
        window.addEventListener('scroll', function () { if (!bekliyor) { bekliyor = true; requestAnimationFrame(guncelleKaydir); } }, { passive: true });
        guncelleKaydir();
    }

    // Fotoğraf şeridi: ortadaki büyür, noktalar güncellenir, kendiliğinden kayar
    document.querySelectorAll('[data-serit]').forEach(function (serit) {
        var ogeler = Array.prototype.slice.call(serit.children);
        var noktalar = serit.parentNode.querySelectorAll('[data-serit-noktalar] i');
        var aktifSira = 0, dokundu = false;
        var isaretle = function () {
            var orta = serit.scrollLeft + serit.clientWidth / 2, en = Infinity;
            ogeler.forEach(function (o, i) {
                var f = Math.abs(o.offsetLeft + o.offsetWidth / 2 - orta);
                if (f < en) { en = f; aktifSira = i; }
            });
            ogeler.forEach(function (o, i) { o.classList.toggle('aktif', i === aktifSira); });
            noktalar.forEach(function (n, i) { n.classList.toggle('aktif', i === aktifSira); });
        };
        serit.addEventListener('scroll', function () { requestAnimationFrame(isaretle); }, { passive: true });
        ['pointerdown', 'touchstart', 'wheel'].forEach(function (e) { serit.addEventListener(e, function () { dokundu = true; }, { passive: true }); });
        isaretle();
        if (!hareketAz && ogeler.length > 1) setInterval(function () {
            if (dokundu || document.hidden) return;
            var r = serit.getBoundingClientRect();
            if (r.bottom < 0 || r.top > window.innerHeight) return;
            var hedef = ogeler[(aktifSira + 1) % ogeler.length];
            serit.scrollTo({ left: hedef.offsetLeft - (serit.clientWidth - hedef.offsetWidth) / 2, behavior: 'smooth' });
        }, 3800);
    });

    // Harita yalnızca istenince yüklensin (sayfa hızlı açılır, Google'a gereksiz istek gitmez)
    document.querySelectorAll('[data-harita]').forEach(function (h) {
        h.querySelector('[data-harita-ac]').addEventListener('click', function () {
            var f = document.createElement('iframe');
            f.src = h.getAttribute('data-harita');
            f.title = 'Harita';
            f.loading = 'lazy';
            f.referrerPolicy = 'no-referrer-when-downgrade';
            h.replaceChildren(f);
        });
    });

    // Takvim menüsü dışarı tıklayınca kapansın
    document.addEventListener('click', function (e) {
        document.querySelectorAll('.takvim-menu[open]').forEach(function (m) {
            if (!m.contains(e.target)) m.removeAttribute('open');
        });
    });

    // Galeri ışık kutusu
    var kutu = document.querySelector('[data-isik-kutusu]');
    if (kutu && typeof kutu.showModal === 'function') {
        var ogeler = Array.prototype.slice.call(document.querySelectorAll('[data-galeri]'));
        var gorsel = kutu.querySelector('[data-isik-gorsel]');
        var sira = 0;
        var goster = function (i) {
            sira = (i + ogeler.length) % ogeler.length;
            gorsel.src = ogeler[sira].querySelector('img').src;
        };
        ogeler.forEach(function (o, i) {
            o.addEventListener('click', function () { goster(i); kutu.showModal(); });
        });
        kutu.addEventListener('click', function (e) {
            var ik = e.target.getAttribute && e.target.getAttribute('data-ik');
            if (ik === 'kapat' || e.target === kutu) kutu.close();
            else if (ik) goster(sira + parseInt(ik, 10));
        });
        document.addEventListener('keydown', function (e) {
            if (!kutu.open) return;
            if (e.key === 'ArrowRight') goster(sira + 1);
            if (e.key === 'ArrowLeft') goster(sira - 1);
        });
        var baslangicX = null;
        kutu.addEventListener('touchstart', function (e) { baslangicX = e.touches[0].clientX; }, { passive: true });
        kutu.addEventListener('touchend', function (e) {
            if (baslangicX === null) return;
            var fark = e.changedTouches[0].clientX - baslangicX;
            if (Math.abs(fark) > 50) goster(sira + (fark < 0 ? 1 : -1));
            baslangicX = null;
        });
    }

    // Hatırlatıcı: iPhone takvim dosyasını açar, Android'de Google Takvim daha sorunsuz
    if (/android/i.test(navigator.userAgent)) {
        document.querySelectorAll('[data-hatirlatici]').forEach(function (a) {
            a.href = a.getAttribute('data-hatirlatici');
            a.target = '_blank';
            a.rel = 'noopener';
        });
    }

    // IBAN kopyala
    document.querySelectorAll('[data-iban]').forEach(function (d) {
        d.addEventListener('click', function () {
            var metin = d.getAttribute('data-iban');
            var bitti = function () {
                var eski = d.textContent;
                d.textContent = 'Kopyalandı ✓';
                setTimeout(function () { d.textContent = eski; }, 1800);
            };
            if (navigator.clipboard && window.isSecureContext) {
                navigator.clipboard.writeText(metin).then(bitti, function () { window.prompt('IBAN', metin); });
            } else {
                window.prompt('IBAN', metin);
            }
        });
    });

    // Kişi sayısı: − / + düğmeleri
    document.querySelectorAll('[data-adim]').forEach(function (a) {
        var girdi = a.querySelector('input');
        var enAz = parseInt(girdi.min, 10) || 1;
        var enCok = parseInt(girdi.max, 10) || 20;
        a.querySelectorAll('[data-adim-deger]').forEach(function (b) {
            b.addEventListener('click', function () {
                var v = (parseInt(girdi.value, 10) || enAz) + parseInt(b.getAttribute('data-adim-deger'), 10);
                girdi.value = Math.min(enCok, Math.max(enAz, v));
            });
        });
    });

    // Anı albümü: açılışa kalan süre
    document.querySelectorAll('[data-album-sayac]').forEach(function (el) {
        var hedefZaman = Date.parse(el.getAttribute('data-album-sayac'));
        var yazAlbum = function () {
            var kalan = Math.max(0, hedefZaman - Date.now());
            if (!kalan) { el.textContent = 'Yükleme açıldı, sayfayı yenileyin.'; return false; }
            var dk = Math.floor(kalan / 60000);
            el.textContent = Math.floor(dk / 1440) + ' gün ' + Math.floor(dk % 1440 / 60) + ' saat ' + (dk % 60) + ' dakika kaldı';
            return true;
        };
        if (!isNaN(hedefZaman) && yazAlbum()) {
            var z = setInterval(function () { if (!yazAlbum()) clearInterval(z); }, 30000);
        }
    });

    // Anı albümü: seçilen fotoğraflar telefonda küçültülüp yüklenir (5-10 MB → ~400 KB)
    var albumFormu = document.querySelector('[data-album-form]');
    if (albumFormu) {
        var secici = albumFormu.querySelector('[data-album-dosya]');
        var secimYazi = albumFormu.querySelector('[data-album-secim]');
        var gonder = albumFormu.querySelector('[data-album-gonder]');
        secici.addEventListener('change', function () {
            var n = secici.files ? secici.files.length : 0;
            secimYazi.textContent = n ? n + ' fotoğraf seçildi' : 'Fotoğraf seç';
        });
        var kucult = function (dosya) {
            return new Promise(function (tamam) {
                if (!/^image\/(jpeg|png|webp)$/.test(dosya.type) || typeof createImageBitmap !== 'function') return tamam(dosya);
                createImageBitmap(dosya, { imageOrientation: 'from-image' }).then(function (bmp) {
                    var oran = Math.min(1, 1800 / Math.max(bmp.width, bmp.height));
                    if (oran === 1 && dosya.size < 1500000) return tamam(dosya);
                    var c = document.createElement('canvas');
                    c.width = Math.round(bmp.width * oran);
                    c.height = Math.round(bmp.height * oran);
                    c.getContext('2d').drawImage(bmp, 0, 0, c.width, c.height);
                    c.toBlob(function (b) {
                        tamam(b ? new File([b], dosya.name.replace(/\.[^.]+$/, '') + '.jpg', { type: 'image/jpeg' }) : dosya);
                    }, 'image/jpeg', 0.85);
                }, function () { tamam(dosya); });
            });
        };
        var hazir = false;
        albumFormu.addEventListener('submit', function (e) {
            if (hazir) return;
            if (gonder) { gonder.disabled = true; gonder.textContent = 'Hazırlanıyor…'; }
            if (!secici.files || !secici.files.length || typeof DataTransfer === 'undefined') return;
            e.preventDefault();
            hazir = true;
            Promise.all(Array.prototype.map.call(secici.files, kucult)).then(function (liste) {
                var dt = new DataTransfer();
                liste.forEach(function (f) { dt.items.add(f); });
                secici.files = dt.files;
            }).then(null, function () { }).then(function () {
                if (gonder) gonder.textContent = 'Yükleniyor…';
                albumFormu.submit();
            });
        });
    }

    // LCV: "Katılamayacağım" seçilince kişi sayısı gizlensin
    var form = document.querySelector('[data-lcv-form]');
    if (form) {
        var kisi = form.querySelector('[data-kisi-alani]');
        var uygula = function () {
            var s = form.querySelector('input[name="Form.Geliyor"]:checked');
            kisi.hidden = !!s && s.value === 'false';
        };
        form.querySelectorAll('input[name="Form.Geliyor"]').forEach(function (r) { r.addEventListener('change', uygula); });
        uygula();
        form.addEventListener('submit', function () {
            var d = form.querySelector('button[type=submit]');
            if (d) { d.disabled = true; d.textContent = 'Gönderiliyor…'; }
        });
    }

    // ---------- Vitrin: kategori sekmelerinde görünen bölümü işaretle ----------
    var sekme = document.querySelector('.kategori-sekme');
    if (sekme && 'IntersectionObserver' in window) {
        var gozcu = new IntersectionObserver(function (girdiler) {
            girdiler.forEach(function (g) {
                if (!g.isIntersecting) return;
                sekme.querySelectorAll('a').forEach(function (a) {
                    var aktif = a.getAttribute('href') === '#' + g.target.id;
                    a.classList.toggle('aktif', aktif);
                    if (aktif) sekme.scrollTo({ left: a.offsetLeft - 22, behavior: 'smooth' });
                });
            });
        }, { rootMargin: '-40% 0px -55% 0px' });
        document.querySelectorAll('.kategori').forEach(function (k) { gozcu.observe(k); });
    }
})();

/* Müzik düğmesi ilk ekranda bir düğmenin/bağlantının üstüne binerse boş bir köşeye geçer */
(function () {
    'use strict';
    var m = document.querySelector('[data-muzik-dugme]');
    if (!m || !m.getBoundingClientRect) return;
    var konumlar = [[], ['md-ust'], ['md-sol'], ['md-ust', 'md-sol']];
    var secim = 'a[href],button,input,select,textarea,summary,[role="button"],[data-zarf-ac]';
    function cakisiyor() {
        var mb = m.getBoundingClientRect();
        if (!mb.width) return false;
        var l = document.querySelectorAll(secim);
        for (var i = 0; i < l.length; i++) {
            var e = l[i];
            if (e === m || m.contains(e) || e.contains(m)) continue;
            var b = e.getBoundingClientRect();
            if (!b.width || !b.height) continue;
            if (b.right <= mb.left + 4 || b.left >= mb.right - 4 || b.bottom <= mb.top + 4 || b.top >= mb.bottom - 4) continue;
            var s = getComputedStyle(e);
            if (s.visibility === 'hidden' || +s.opacity === 0) continue;
            return true;
        }
        return false;
    }
    function uygula(k) { m.classList.remove('md-ust', 'md-sol'); k.forEach(function (c) { m.classList.add(c); }); }
    var kahraman = document.querySelector('.sin-kahraman');
    function ilkEkran() {
        if (kahraman) return kahraman.getBoundingClientRect().bottom > window.innerHeight * 0.5;
        return window.scrollY <= window.innerHeight * 0.6;
    }
    var bekliyor = false;
    function yerlestir() {
        bekliyor = false;
        if (m.hidden) return;
        // Yalnızca ilk ekranda (kahraman bölümü ekranı kaplarken): aşağıda kaydırırken düğme yerinde kalır
        if (!ilkEkran()) { uygula([]); return; }
        for (var i = 0; i < konumlar.length; i++) { uygula(konumlar[i]); if (!cakisiyor()) return; }
        uygula([]);
    }
    function iste() { if (!bekliyor) { bekliyor = true; requestAnimationFrame(yerlestir); } }
    window.addEventListener('scroll', iste, { passive: true });
    window.addEventListener('resize', iste);
    document.addEventListener('click', function () { setTimeout(iste, 60); }, true);
    if (window.MutationObserver) new MutationObserver(iste).observe(m, { attributes: true, attributeFilter: ['hidden'] });
    // Açılış animasyonları düğmeleri sonradan gösterir: ilk ekrandayken kısa aralıklarla yeniden bakılır
    setInterval(function () { if (ilkEkran()) iste(); }, 700);
})();

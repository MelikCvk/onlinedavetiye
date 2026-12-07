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
    var acBolumleri = function () {
        document.body.classList.add('acildi');
        document.querySelectorAll('.bolum, [data-anim], .susleme-ciz, [data-harf]:not(.giris-harf)').forEach(gozle);
        // Kahramandaki isimler perde kalkarken yazılır
        document.querySelectorAll('.giris-harf').forEach(function (el) {
            var g = parseFloat(el.getAttribute('data-harf-gecikme') || '0');
            el.querySelectorAll('.harf').forEach(function (h) { h.style.setProperty('--hg', (0.45 + g) + 's'); });
            requestAnimationFrame(function () { el.classList.add('gorundu'); });
        });
        yapraklariBaslat();
    };
    if (zarf && !zarf.hidden) {
        var ac = zarf.querySelector('[data-zarf-ac]');
        ac.focus({ preventScroll: true });
        ac.addEventListener('click', function () {
            cal();
            zarf.classList.add('acildi');
            window.scrollTo(0, 0);
            setTimeout(function () { zarf.hidden = true; }, parseInt(zarf.getAttribute('data-zarf'), 10) || 950);
            acBolumleri();
        });
    } else {
        acBolumleri();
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

    // ---------- Yağan yapraklar (sinematik düzen) ----------
    function yapraklariBaslat() {
        var tuval = document.querySelector('[data-yapraklar]');
        if (!tuval || hareketAz || tuval.dataset.basladi) return;
        tuval.dataset.basladi = '1';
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
        var renkler = [['#fde2e4', '#f7b9c4'], ['#fff6f0', '#f3d1c8'], ['#fbe4d8', '#eab8a6'], ['#ffffff', '#f6dfe3']];
        var sayi = en < 600 ? 16 : 28;
        var yapraklar = [];
        var yeni = function (ilk) {
            var r = renkler[Math.floor(Math.random() * renkler.length)];
            return {
                x: Math.random() * en, y: ilk ? Math.random() * boy - boy : -30 - Math.random() * 120,
                b: 7 + Math.random() * 9, hy: .5 + Math.random() * 1.1, hx: -.3 + Math.random() * .6,
                a: Math.random() * 6.28, da: (-.5 + Math.random()) * .04, ev: Math.random() * 6.28, dev: .02 + Math.random() * .03,
                sal: .6 + Math.random() * 1.4, r: r, op: .45 + Math.random() * .4, altin: Math.random() < .14
            };
        };
        for (var i = 0; i < sayi; i++) yapraklar.push(yeni(true));
        var ciz = function (p) {
            ctx.save();
            ctx.translate(p.x, p.y);
            ctx.rotate(p.a);
            ctx.scale(Math.cos(p.ev), 1);
            ctx.globalAlpha = p.op;
            if (p.altin) {
                ctx.fillStyle = '#e8c87c';
                ctx.beginPath(); ctx.arc(0, 0, p.b * .18, 0, 6.28); ctx.fill();
            } else {
                var g = ctx.createLinearGradient(0, -p.b, 0, p.b);
                g.addColorStop(0, p.r[0]); g.addColorStop(1, p.r[1]);
                ctx.fillStyle = g;
                ctx.beginPath();
                ctx.moveTo(0, -p.b);
                ctx.bezierCurveTo(p.b * .9, -p.b * .6, p.b * .55, p.b * .8, 0, p.b);
                ctx.bezierCurveTo(-p.b * .55, p.b * .8, -p.b * .9, -p.b * .6, 0, -p.b);
                ctx.fill();
            }
            ctx.restore();
        };
        var son = 0;
        var kare = function (t) {
            var dt = Math.min(3, (t - son) / 16.7 || 1); son = t;
            ctx.clearRect(0, 0, en, boy);
            for (var i = 0; i < yapraklar.length; i++) {
                var p = yapraklar[i];
                p.ev += p.dev * dt; p.a += p.da * dt;
                p.y += p.hy * dt; p.x += (p.hx + Math.sin(p.ev) * p.sal * .5) * dt;
                if (p.y > boy + 30 || p.x < -40 || p.x > en + 40) yapraklar[i] = yeni(false);
                ciz(p);
            }
            if (!document.hidden) requestAnimationFrame(kare);
        };
        document.addEventListener('visibilitychange', function () { if (!document.hidden) requestAnimationFrame(kare); });
        requestAnimationFrame(kare);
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
})();

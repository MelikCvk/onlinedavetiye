/* ÇevikPos Online Davetiye — zarf, müzik, geri sayım, galeri, LCV */
(function () {
    'use strict';

    var muzik = document.querySelector('[data-muzik]');
    var muzikDugme = document.querySelector('[data-muzik-dugme]');

    function muzikDurumu(caliyor) {
        if (muzikDugme) muzikDugme.setAttribute('aria-pressed', caliyor ? 'true' : 'false');
    }
    function cal() {
        if (!muzik) return;
        var s = muzik.play();
        if (s && s.then) s.then(function () { muzikDurumu(true); }, function () { muzikDurumu(false); });
    }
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
    var acBolumleri = function () { document.querySelectorAll('.bolum').forEach(gozle); };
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
            return true;
        };
        if (!isNaN(hedef) && guncelle()) {
            var zamanlayici = setInterval(function () { if (!guncelle()) clearInterval(zamanlayici); }, 1000);
        }
    }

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

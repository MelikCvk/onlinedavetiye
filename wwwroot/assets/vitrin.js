(function () {
    'use strict';
    var d = document;
    d.documentElement.classList.add('js-hazir');

    // Sürekli animasyonlar (altın parıltı, nabız, hero topları): ekran dışındayken durur.
    // Açılışı yormamak için ilk dokunuş/kaydırma/tuşta, en geç sayfa yüklendikten 3 sn sonra başlar.
    var surekli = d.querySelectorAll('em, .v-serit b, .v-dugme-altin, .v-rozet span, .v-hero-zemin i');
    var animasyonBasladi = false;
    var animasyonGuncelle = function (e) { e.classList.toggle('oynat', animasyonBasladi && e._gorunur !== false); };
    var animasyonBaslat = function () {
        if (animasyonBasladi) return;
        animasyonBasladi = true;
        surekli.forEach(animasyonGuncelle);
    };
    if ('IntersectionObserver' in window) {
        var animasyonGozcu = new IntersectionObserver(function (girdiler) {
            girdiler.forEach(function (g) { g.target._gorunur = g.isIntersecting; animasyonGuncelle(g.target); });
        }, { rootMargin: '100px 0px' });
        surekli.forEach(function (e) { animasyonGozcu.observe(e); });
    }
    ['pointerdown', 'touchstart', 'scroll', 'wheel', 'keydown'].forEach(function (o) {
        window.addEventListener(o, animasyonBaslat, { passive: true, once: true });
    });
    var yuklenince = function () { setTimeout(animasyonBaslat, 3000); };
    if (d.readyState === 'complete') yuklenince(); else window.addEventListener('load', yuklenince);

    // Üst bar gölgesi ve yüzen WhatsApp butonu
    var ust = d.querySelector('.v-ust'), yuzen = d.querySelector('.v-yuzen'), hero = d.querySelector('.v-hero, .v-sayfa-hero');
    var kaydir = function () {
        var y = window.scrollY;
        if (ust) ust.classList.toggle('golgeli', y > 8);
        if (yuzen) yuzen.classList.toggle('gorunur', y > (hero ? hero.offsetHeight * .6 : 200));
    };

    // Mobil menü
    var menuAc = d.querySelector('.v-menu-ac');
    if (menuAc && ust) {
        var menuyuKapat = function () { ust.classList.remove('menu-acik'); menuAc.setAttribute('aria-expanded', 'false'); menuAc.setAttribute('aria-label', 'Menüyü aç'); };
        menuAc.addEventListener('click', function () {
            var acik = ust.classList.toggle('menu-acik');
            menuAc.setAttribute('aria-expanded', acik ? 'true' : 'false');
            menuAc.setAttribute('aria-label', acik ? 'Menüyü kapat' : 'Menüyü aç');
        });
        d.querySelectorAll('.v-menu a').forEach(function (a) { a.addEventListener('click', menuyuKapat); });
        d.addEventListener('keydown', function (e) { if (e.key === 'Escape') menuyuKapat(); });
    }
    window.addEventListener('scroll', kaydir, { passive: true });
    kaydir();

    // Belirme animasyonu
    var ogeler = d.querySelectorAll('[data-v]');
    if ('IntersectionObserver' in window) {
        var gozcu = new IntersectionObserver(function (girdiler) {
            girdiler.forEach(function (g) {
                if (g.isIntersecting) { g.target.classList.add('gorundu'); gozcu.unobserve(g.target); }
            });
        }, { rootMargin: '0px 0px -8% 0px' });
        ogeler.forEach(function (o, i) {
            if (o.closest('.v-kartlar')) o.style.setProperty('--g', (i % 4) * .07 + 's');
            gozcu.observe(o);
        });
    } else ogeler.forEach(function (o) { o.classList.add('gorundu'); });

    // Telefon maketindeki canlı önizleme: davetiyeyi 390px genişlikte açıp ekrana sığdır
    var ekran = d.querySelector('.v-ekran'), cerceve = d.querySelector('[data-telefon]');
    var olcekle = function () {
        if (!ekran || !cerceve) return;
        var o = ekran.clientWidth / 390;
        cerceve.style.setProperty('--olcek', o);
        cerceve.style.height = (ekran.clientHeight / o) + 'px';
    };
    olcekle();
    window.addEventListener('resize', olcekle);
    // Canlı önizleme dokununca başlar (müzik, animasyon ve fotoğraflar sayfanın açılışını yavaşlatmasın)
    var onizlemeyiBaslat = function (adres) {
        if (!cerceve || !adres) return;
        if (ekran) ekran.classList.add('basladi');
        cerceve.classList.add('yukleniyor');
        cerceve.onload = function () { cerceve.classList.remove('yukleniyor'); };
        cerceve.src = adres;
    };
    var baslat = d.querySelector('[data-baslat]');
    if (baslat && cerceve) baslat.addEventListener('click', function () { onizlemeyiBaslat(cerceve.getAttribute('data-src')); });
    d.querySelectorAll('[data-onizle]').forEach(function (b) {
        b.addEventListener('click', function () {
            if (!cerceve) return;
            var basladi = !!cerceve.getAttribute('src');
            if (basladi && b.getAttribute('aria-selected') === 'true') return;
            d.querySelectorAll('[data-onizle]').forEach(function (x) { x.setAttribute('aria-selected', x === b ? 'true' : 'false'); });
            onizlemeyiBaslat(b.getAttribute('data-onizle'));
        });
    });

    // Tasarım filtresi
    var filtreler = d.querySelectorAll('[data-filtre]'), kartlar = d.querySelectorAll('.v-kart');
    filtreler.forEach(function (f) {
        f.addEventListener('click', function () {
            var tur = f.getAttribute('data-filtre');
            filtreler.forEach(function (x) { x.classList.toggle('aktif', x === f); });
            kartlar.forEach(function (k) {
                var goster = tur === 'hepsi' || k.getAttribute('data-kategori') === tur;
                k.hidden = !goster;
                if (goster) k.classList.add('gorundu');
            });
            var bolum = d.getElementById('tasarimlar');
            var ustSinir = bolum.getBoundingClientRect().top + window.scrollY + 40;
            if (window.scrollY > ustSinir) window.scrollTo({ top: ustSinir, behavior: 'smooth' });
        });
    });
})();

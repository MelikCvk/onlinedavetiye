(function () {
    'use strict';
    var d = document;
    d.documentElement.classList.add('js-hazir');

    // Üst bar gölgesi ve yüzen WhatsApp butonu
    var ust = d.querySelector('.v-ust'), yuzen = d.querySelector('.v-yuzen'), hero = d.querySelector('.v-hero');
    var kaydir = function () {
        var y = window.scrollY;
        if (ust) ust.classList.toggle('golgeli', y > 8);
        if (yuzen && hero) yuzen.classList.toggle('gorunur', y > hero.offsetHeight * .6);
    };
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
    d.querySelectorAll('[data-onizle]').forEach(function (b) {
        b.addEventListener('click', function () {
            if (!cerceve || b.getAttribute('aria-selected') === 'true') return;
            d.querySelectorAll('[data-onizle]').forEach(function (x) { x.setAttribute('aria-selected', x === b ? 'true' : 'false'); });
            cerceve.classList.add('yukleniyor');
            cerceve.onload = function () { cerceve.classList.remove('yukleniyor'); };
            cerceve.src = b.getAttribute('data-onizle');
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

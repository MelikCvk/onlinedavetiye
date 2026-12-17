// Davet sahibi paneli (/{kod}/liste): sekmeler, arama, süzme, satır açma, paylaşım, yazdırma.
(function () {
    var $ = function (s, k) { return (k || document).querySelector(s); };
    var $$ = function (s, k) { return Array.prototype.slice.call((k || document).querySelectorAll(s)); };

    function sekmeAc(ad) {
        $$('[data-sekme]').forEach(function (b) { var a = b.getAttribute('data-sekme') === ad; b.classList.toggle('aktif', a); b.setAttribute('aria-selected', a); });
        $$('[data-bolum]').forEach(function (b) { b.hidden = b.getAttribute('data-bolum') !== ad; });
        try { history.replaceState(null, '', location.pathname + location.search + '#' + ad); } catch (e) { }
    }
    $$('[data-sekme]').forEach(function (b) { b.addEventListener('click', function () { sekmeAc(b.getAttribute('data-sekme')); }); });
    $$('[data-git]').forEach(function (b) { b.addEventListener('click', function () { sekmeAc(b.getAttribute('data-git')); }); });
    var h = location.hash.slice(1);
    if (h && $('[data-sekme="' + h + '"]')) sekmeAc(h);

    // Arama + süzme
    var durum = 'hepsi', ara = $('[data-ara]');
    function uygula() {
        var q = ara ? ara.value.trim().toLocaleLowerCase('tr') : '', n = 0;
        $$('[data-liste] > li').forEach(function (li) {
            var g = (durum === 'hepsi' || li.getAttribute('data-durum') === durum) && (!q || li.getAttribute('data-ad').indexOf(q) >= 0);
            li.hidden = !g; if (g) n++;
        });
        var b = $('[data-bulunamadi]'); if (b) b.hidden = n > 0;
    }
    if (ara) ara.addEventListener('input', uygula);
    $$('[data-suz-sec]').forEach(function (b) {
        b.addEventListener('click', function () {
            durum = b.getAttribute('data-suz-sec');
            $$('[data-suz-sec]').forEach(function (x) { x.classList.toggle('aktif', x === b); });
            uygula();
        });
    });

    // Satır aç/kapat
    $$('[data-ac]').forEach(function (b) {
        b.addEventListener('click', function () {
            var d = b.parentNode.querySelector('.lp-detay'), acik = b.getAttribute('aria-expanded') === 'true';
            b.setAttribute('aria-expanded', !acik); d.hidden = acik; b.parentNode.classList.toggle('acik', !acik);
        });
    });

    // Kopyala
    function kopyala(inp, btn) {
        var bitti = function () { var t = btn.textContent; btn.textContent = 'Kopyalandı ✓'; setTimeout(function () { btn.textContent = t; }, 1600); };
        if (navigator.clipboard && window.isSecureContext) navigator.clipboard.writeText(inp.value).then(bitti, function () { inp.select(); document.execCommand('copy'); bitti(); });
        else { inp.select(); document.execCommand('copy'); bitti(); }
    }
    $$('[data-kopyala]').forEach(function (b) {
        b.addEventListener('click', function () { kopyala(b.getAttribute('data-kopyala') === 'ozel' ? $('[data-ozel-link]') : $('[data-link]'), b); });
    });

    // Kişiye özel link
    var ozAd = $('[data-ozel-ad]'), ozLink = $('[data-ozel-link]'), ozWa = $('[data-ozel-wa]');
    function ozelGuncelle() {
        if (!ozLink) return;
        var ad = ozAd.value.trim(), taban = ozLink.getAttribute('data-taban');
        ozLink.value = ad ? taban + '?ad=' + encodeURIComponent(ad) : taban;
        var metin = (ad ? 'Sevgili ' + ad + ', ' : '') + ozWa.getAttribute('data-metin') + ': ' + ozLink.value;
        ozWa.href = 'https://wa.me/?text=' + encodeURIComponent(metin);
    }
    if (ozAd) { ozAd.addEventListener('input', ozelGuncelle); ozelGuncelle(); }

    // PDF / yazdır
    var y = $('[data-yazdir]');
    if (y) y.addEventListener('click', function () { window.print(); });
})();

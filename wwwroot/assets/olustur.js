// Self-servis düzenleyici: canlı önizleme, tasarım filtresi, fotoğraf yükleme; sipariş sayfasında kopyalama.
(function () {
    'use strict';
    var d = document;

    // Kopyala düğmeleri (sipariş sayfası)
    d.querySelectorAll('[data-o-kopyala]').forEach(function (b) {
        b.addEventListener('click', function () {
            var metin = b.getAttribute('data-o-kopyala'), eski = b.textContent;
            var bitti = function () { b.textContent = 'Kopyalandı ✓'; setTimeout(function () { b.textContent = eski; }, 1800); };
            if (navigator.clipboard) navigator.clipboard.writeText(metin).then(bitti, function () { prompt('Kopyalayın:', metin); });
            else prompt('Kopyalayın:', metin);
        });
    });

    var form = d.querySelector('[data-o-form]');
    if (!form) return;
    var cerceve = d.querySelector('iframe[name="onizleme"]');
    var gonder = form.querySelector('[data-o-gonder]');
    var acikAlani = form.querySelector('[data-o-acik]');
    var panel = d.querySelector('[data-o-onizleme]');
    var degisti = false, bekleyen = null, kaydirma = 0, kirli = false, onizlemede = false;

    // ---- Canlı önizleme: form iframe'e gönderilir (kaydedilmez). acik=1 açılış perdesini atlar.
    function mobil() { return window.matchMedia('(max-width: 999px)').matches; }
    function onizle(acik) {
        clearTimeout(bekleyen);
        if (mobil() && !panel.classList.contains('acik')) { kirli = true; return; }
        kirli = false;
        try { kaydirma = acik ? cerceve.contentWindow.scrollY : 0; } catch (e) { kaydirma = 0; }
        acikAlani.value = acik ? 'true' : 'false';
        onizlemede = true;
        try { form.requestSubmit ? form.requestSubmit(gonder) : gonder.click(); } finally { onizlemede = false; }
    }
    cerceve.addEventListener('load', function () {
        if (acikAlani.value === 'true' && kaydirma) try { cerceve.contentWindow.scrollTo(0, kaydirma); } catch (e) { }
    });
    function sonra() { clearTimeout(bekleyen); bekleyen = setTimeout(function () { onizle(true); }, 700); }
    form.addEventListener('input', function (e) {
        if (e.target.type === 'file' || e.target.name === 'Form.Stil') return;
        degisti = true; sonra(); iletisimGuncelle();
    });
    form.addEventListener('change', function (e) {
        if (e.target.type === 'file') return;
        if (e.target.name === 'Form.Stil') { degisti = true; tasarimSecildi(); onizle(false); return; }
        if (e.target.type === 'checkbox' || e.target.type === 'radio' || e.target.tagName === 'SELECT') sonra();
    });
    var acilis = d.querySelector('[data-o-acilis]');
    if (acilis) acilis.addEventListener('click', function () { onizle(false); });

    // Mobil: önizleme tam ekran açılır
    var ac = d.querySelector('[data-o-ac]'), kapat = d.querySelector('[data-o-kapat]');
    if (ac) ac.addEventListener('click', function () {
        panel.classList.add('acik');
        window.dispatchEvent(new Event('resize'));
        if (kirli || !cerceve.getAttribute('data-yuklendi')) onizle(false);
    });
    if (kapat) kapat.addEventListener('click', function () { panel.classList.remove('acik'); });
    cerceve.addEventListener('load', function () { cerceve.setAttribute('data-yuklendi', '1'); });

    // ---- Tasarım seçimi ve filtre
    var kartlar = form.querySelectorAll('.o-tasarim');
    var filtreler = form.querySelectorAll('[data-o-filtre]');
    function filtrele(f) {
        filtreler.forEach(function (b) { b.setAttribute('aria-pressed', b.getAttribute('data-o-filtre') === f ? 'true' : 'false'); });
        kartlar.forEach(function (k) {
            k.hidden = !(f === 'hepsi' || (f === 'uygun' ? k.getAttribute('data-uygun') === '1' : k.getAttribute('data-paket') === f));
        });
    }
    filtreler.forEach(function (b) { b.addEventListener('click', function () { filtrele(b.getAttribute('data-o-filtre')); }); });
    function secili() { var r = form.querySelector('input[name="Form.Stil"]:checked'); return r ? r.closest('.o-tasarim') : null; }
    var ilk = secili();
    filtrele(ilk && ilk.getAttribute('data-uygun') === '1' ? 'uygun' : 'hepsi');
    if (ilk) { var serit = ilk.parentNode; serit.scrollLeft = ilk.offsetLeft - serit.offsetLeft - (serit.clientWidth - ilk.clientWidth) / 2; }

    function tasarimSecildi() {
        var k = secili(); if (!k) return;
        d.querySelectorAll('[data-o-secili-ad]').forEach(function (e) { e.textContent = k.getAttribute('data-ad'); });
        d.querySelectorAll('[data-o-secili-paket]').forEach(function (e) { e.textContent = k.getAttribute('data-paket-adi'); });
        d.querySelectorAll('[data-o-secili-fiyat]').forEach(function (e) { e.textContent = k.getAttribute('data-fiyat'); });
        ozelAlanlar(); iletisimGuncelle();
    }
    function ozelAlanlar() {
        var r = form.querySelector('input[name="Form.Stil"]:checked'), stil = r ? r.value : '';
        form.querySelectorAll('[data-o-stiller]').forEach(function (e) { e.hidden = e.getAttribute('data-o-stiller').split(' ').indexOf(stil) < 0; });
    }
    ozelAlanlar();

    // "Biz hazırlayalım": mesaja seçilen tasarım ve girilen bilgiler eklenir
    var iletisim = d.querySelector('[data-o-iletisim]');
    function iletisimGuncelle() {
        if (!iletisim) return;
        var k = secili(), deger = function (ad) { var e = form.elements[ad]; return e && e.value ? e.value.trim() : ''; };
        var m = 'Merhaba, ' + iletisim.getAttribute('data-o-tur') + ' davetiyesi için ' + (k ? k.getAttribute('data-ad') : '') + ' tasarımını beğendim. Benim için hazırlar mısınız?';
        var isim = [deger('Form.Isim1'), deger('Form.Isim2')].filter(Boolean).join(' & ');
        if (isim) m += '\nİsimler: ' + isim;
        if (deger('Form.Tarih')) m += '\nTarih: ' + deger('Form.Tarih').replace('T', ' ');
        iletisim.href = iletisim.getAttribute('data-o-iletisim') + encodeURIComponent(m);
    }

    var turDegistir = d.querySelector('[data-o-tur-degistir]');
    if (turDegistir) turDegistir.addEventListener('click', function (e) {
        if (degisti && !confirm('Davet türünü değiştirirseniz girdiğiniz bilgiler silinir. Devam edilsin mi?')) e.preventDefault();
    });
    form.addEventListener('submit', function (e) {
        if (onizlemede || e.submitter === gonder) return;
        degisti = false;
        var onay = form.elements['Form.Onay'];
        var eksik = Array.prototype.filter.call(form.querySelectorAll('[required]'), function (x) { return x.type === 'checkbox' ? !x.checked : !x.value.trim(); });
        if (eksik.length) { e.preventDefault(); eksik[0].focus(); eksik[0].scrollIntoView({ block: 'center' }); alert('Lütfen zorunlu alanları doldurun.'); }
    });
    window.addEventListener('beforeunload', function (e) { if (degisti) { e.preventDefault(); e.returnValue = ''; } });

    // ---- Fotoğraf yükleme: tarayıcıda küçültülür, tek tek gönderilir
    var jeton = form.querySelector('input[name="__RequestVerificationToken"]');
    function kucult(dosya) {
        if (!window.createImageBitmap || dosya.size < 1.5 * 1024 * 1024) return Promise.resolve(dosya);
        return createImageBitmap(dosya).then(function (bmp) {
            var o = Math.min(1, 2000 / Math.max(bmp.width, bmp.height));
            var c = d.createElement('canvas'); c.width = Math.round(bmp.width * o); c.height = Math.round(bmp.height * o);
            c.getContext('2d').drawImage(bmp, 0, 0, c.width, c.height);
            return new Promise(function (tamam) { c.toBlob(function (b) { tamam(b && b.size < dosya.size ? new File([b], 'foto.jpg', { type: 'image/jpeg' }) : dosya); }, 'image/jpeg', .86); });
        }).catch(function () { return dosya; });
    }
    function yukle(dosya) {
        return kucult(dosya).then(function (f) {
            var v = new FormData();
            v.append('dosya', f);
            v.append('__RequestVerificationToken', jeton.value);
            ['Tur', 'Id', 'A'].forEach(function (ad) { if (form.elements[ad]) v.append(ad, form.elements[ad].value); });
            return fetch('/olustur?handler=Yukle', { method: 'POST', body: v, credentials: 'same-origin' })
                .then(function (r) { return r.json().catch(function () { return { hata: 'Yükleme başarısız (' + r.status + ').' }; }); });
        });
    }
    function durum(tur, metin, hata) {
        var e = form.querySelector('[data-o-durum="' + tur + '"]');
        if (e) { e.textContent = metin || ''; e.classList.toggle('hata', !!hata); }
    }
    var kapakYol = form.querySelector('[data-o-kapak-yol]'), kapakKutu = form.querySelector('[data-o-kapak-kutu]');
    var kapakKaldir = form.querySelector('[data-o-kapak-kaldir]'), ornekNot = d.querySelector('[data-o-ornek-not]');
    function kapakAyarla(yol) {
        kapakYol.value = yol || '';
        kapakKutu.innerHTML = '';
        if (yol) { var i = d.createElement('img'); i.src = yol; i.alt = ''; kapakKutu.appendChild(i); }
        kapakKaldir.hidden = !yol;
        if (ornekNot) ornekNot.hidden = !!yol;
        degisti = true; onizle(true);
    }
    form.querySelector('[data-o-dosya="kapak"]').addEventListener('change', function (e) {
        var f = e.target.files[0]; e.target.value = '';
        if (!f) return;
        durum('kapak', 'Yükleniyor…');
        yukle(f).then(function (r) {
            if (r.yol) { durum('kapak', ''); kapakAyarla(r.yol); } else durum('kapak', r.hata, true);
        }, function () { durum('kapak', 'Bağlantı hatası, tekrar deneyin.', true); });
    });
    kapakKaldir.addEventListener('click', function () { kapakAyarla(''); });

    var galeri = form.querySelector('[data-o-galeri]'), ekle = form.querySelector('[data-o-galeri-ekle]');
    var azami = +galeri.getAttribute('data-azami');
    function galeriSayisi() { return galeri.querySelectorAll('.o-galeri-oge').length; }
    function ekleDurumu() { ekle.hidden = galeriSayisi() >= azami; }
    function galeriyeEkle(yol) {
        var s = d.createElement('span'); s.className = 'o-galeri-oge';
        s.innerHTML = '<img alt=""><input type="hidden" name="Form.Galeri"><button type="button" aria-label="Fotoğrafı kaldır" data-o-galeri-sil>×</button>';
        s.querySelector('img').src = yol; s.querySelector('input').value = yol;
        galeri.insertBefore(s, ekle); ekleDurumu();
    }
    galeri.addEventListener('click', function (e) {
        if (!e.target.matches('[data-o-galeri-sil]')) return;
        e.target.closest('.o-galeri-oge').remove(); ekleDurumu(); degisti = true; onizle(true);
    });
    form.querySelector('[data-o-dosya="galeri"]').addEventListener('change', function (e) {
        var dosyalar = Array.prototype.slice.call(e.target.files, 0, Math.max(0, azami - galeriSayisi())); e.target.value = '';
        if (!dosyalar.length) return;
        var i = 0, hata = null;
        (function sonraki() {
            if (i >= dosyalar.length) { durum('galeri', hata || '', !!hata); degisti = true; onizle(true); return; }
            durum('galeri', 'Yükleniyor… (' + (i + 1) + '/' + dosyalar.length + ')');
            yukle(dosyalar[i++]).then(function (r) { if (r.yol) galeriyeEkle(r.yol); else hata = r.hata; sonraki(); },
                function () { hata = 'Bağlantı hatası, tekrar deneyin.'; sonraki(); });
        })();
    });
    ekleDurumu();

    // İlk önizleme (masaüstünde hemen; mobilde "Önizle"ye basınca)
    iletisimGuncelle();
    onizle(false);
})();

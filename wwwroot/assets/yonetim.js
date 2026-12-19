/* ÇevikPos Davetiye yönetim paneli — küçük yardımcılar */
(function () {
    'use strict';

    // Mobilde yatay menü: açık sayfa görünür alanda olsun
    var aktif = document.querySelector('.yan-menu a.aktif');
    if (aktif && window.innerWidth < 1024) aktif.scrollIntoView({ block: 'nearest', inline: 'center' });

    // Kayıt hatalıysa ilk hatalı alanı göster
    var ilkHata = Array.prototype.find.call(document.querySelectorAll('.field-validation-error'), function (h) {
        return h.textContent.trim() !== '';
    });
    if (ilkHata) {
        var hataAlani = ilkHata.closest('.alan') || ilkHata;
        hataAlani.scrollIntoView({ block: 'center' });
        var hataGirdi = hataAlani.querySelector('input, textarea, select');
        if (hataGirdi) hataGirdi.focus({ preventScroll: true });
    }

    // Silme onayı
    document.querySelectorAll('form[data-onay]').forEach(function (f) {
        f.addEventListener('submit', function (e) {
            if (!window.confirm(f.getAttribute('data-onay'))) e.preventDefault();
        });
    });

    // "Kaydedildi" uyarısı birkaç saniye sonra kaybolur
    document.querySelectorAll('[data-kaybol]').forEach(function (u) {
        setTimeout(function () { u.style.opacity = '0'; }, 4000);
        setTimeout(function () { u.remove(); }, 4500);
    });

    // Karakter sayacı
    document.querySelectorAll('[data-sayac]').forEach(function (g) {
        var s = document.createElement('span');
        s.className = 'sayac';
        g.insertAdjacentElement('afterend', s);
        var yaz = function () { s.textContent = g.value.length + ' / ' + g.getAttribute('maxlength'); };
        g.addEventListener('input', yaz);
        yaz();
    });

    // Panoya kopyala
    document.querySelectorAll('[data-kopyala]').forEach(function (d) {
        d.addEventListener('click', function () {
            var metin = d.getAttribute('data-kopyala');
            var bitti = function () {
                var eski = d.textContent;
                d.textContent = 'Kopyalandı ✓';
                setTimeout(function () { d.textContent = eski; }, 1600);
            };
            if (navigator.clipboard && window.isSecureContext) {
                navigator.clipboard.writeText(metin).then(bitti, function () { window.prompt('Kopyalayın:', metin); });
            } else {
                window.prompt('Kopyalayın:', metin);
            }
        });
    });

    // Yanıt listesi filtresi
    document.querySelectorAll('[data-filtre]').forEach(function (f) {
        f.querySelectorAll('[data-filtre-sec]').forEach(function (d) {
            d.addEventListener('click', function () {
                var s = d.getAttribute('data-filtre-sec');
                f.querySelectorAll('[data-filtre-sec]').forEach(function (x) { x.classList.toggle('aktif', x === d); });
                document.querySelectorAll('[data-yanit]').forEach(function (y) {
                    y.hidden = s !== 'hepsi' && y.getAttribute('data-yanit') !== s;
                });
            });
        });
    });

    // Hazır mesajlar (bilgi isteme, teslim): WhatsApp bağlantısı metne ve telefona göre güncellenir
    var numara = function (n) {
        var r = (n || '').replace(/\D/g, '');
        if (r.indexOf('00') === 0) r = r.slice(2);
        if (r.length === 11 && r[0] === '0') r = '90' + r.slice(1);
        else if (r.length === 10 && r[0] === '5') r = '90' + r;
        return r.length >= 10 && r.length <= 15 ? r : '';
    };
    var metinKutusu = document.querySelector('[data-mesaj-metni]');
    if (metinKutusu) {
        var wa = document.querySelector('[data-mesaj-whatsapp]');
        var tel = document.querySelector('[data-mesaj-telefon]');
        var guncelle = function () {
            if (!wa) return;
            var no = tel ? numara(tel.value) : (wa.getAttribute('data-telefon') || '');
            wa.href = 'https://wa.me/' + no + '?text=' + encodeURIComponent(metinKutusu.value);
        };
        metinKutusu.addEventListener('input', guncelle);
        if (tel) tel.addEventListener('input', guncelle);
        guncelle();
        var kopyalaDugme = document.querySelector('[data-mesaj-kopyala]');
        if (kopyalaDugme) kopyalaDugme.addEventListener('click', function () {
            var bitti = function () {
                var eski = kopyalaDugme.textContent;
                kopyalaDugme.textContent = 'Kopyalandı ✓';
                setTimeout(function () { kopyalaDugme.textContent = eski; }, 1600);
            };
            if (navigator.clipboard && window.isSecureContext) navigator.clipboard.writeText(metinKutusu.value).then(bitti);
            else { metinKutusu.select(); document.execCommand('copy'); bitti(); }
        });
    }

    var form = document.querySelector('[data-davetiye-formu]') || document.querySelector('[data-sablon-formu]');
    if (!form) return;

    // Tür değişince başlık ve davet metni (değiştirilmemişse) yeni türe göre dolsun
    var ustBaslik = form.querySelector('[data-ust-baslik]');
    var davetMetni = form.querySelector('[data-davet-metni]');
    var isim2 = form.querySelector('[data-isim2]');
    var turler = form.querySelectorAll('input[name="Form.Tur"]');
    var hazirMi = function (deger, ozellik) {
        if (!deger.trim()) return true;
        return Array.prototype.some.call(turler, function (t) { return t.getAttribute(ozellik) === deger.trim(); });
    };
    var ciftUygula = function (t) {
        if (isim2 && t.hasAttribute('data-cift')) isim2.querySelector('label').textContent = t.getAttribute('data-cift') === '1' ? 'İkinci isim' : 'İkinci isim (isteğe bağlı)';
    };
    turler.forEach(function (t) {
        if (t.checked) ciftUygula(t);
        t.addEventListener('change', function () {
            if (ustBaslik && hazirMi(ustBaslik.value, 'data-baslik')) ustBaslik.value = t.getAttribute('data-baslik');
            if (davetMetni && hazirMi(davetMetni.value, 'data-metin')) {
                davetMetni.value = t.getAttribute('data-metin');
                davetMetni.dispatchEvent(new Event('input'));
            }
            ciftUygula(t);
        });
    });

    // Bağlantı adı boşsa isimlerden öner (sunucu da aynı şeyi yapar)
    var kod = form.querySelector('[data-kod]');
    var kisaKod = function (s) {
        var harita = { 'İ': 'i', 'I': 'i', 'ı': 'i', 'Ş': 's', 'ş': 's', 'Ğ': 'g', 'ğ': 'g', 'Ü': 'u', 'ü': 'u', 'Ö': 'o', 'ö': 'o', 'Ç': 'c', 'ç': 'c' };
        return s.replace(/[İIıŞşĞğÜüÖöÇç]/g, function (h) { return harita[h]; }).toLowerCase()
            .replace(/[^a-z0-9]+/g, '-').replace(/^-+|-+$/g, '').slice(0, 50);
    };
    if (kod && !kod.value) {
        var oneri = function () {
            var adlar = Array.prototype.map.call(form.querySelectorAll('[data-isim]'), function (g) { return g.value; }).join(' ');
            kod.placeholder = kisaKod(adlar) || 'elif-can';
        };
        form.querySelectorAll('[data-isim]').forEach(function (g) { g.addEventListener('input', oneri); });
        oneri();
    }

    // Kapak önizleme
    form.querySelectorAll('input[type=file][data-onizleme]').forEach(function (g) {
        g.addEventListener('change', function () {
            var dosya = g.files && g.files[0];
            var hedef = form.querySelector('[data-onizleme-hedef]');
            if (!dosya || !/^image\//.test(dosya.type) || !hedef) return;
            var img = document.createElement('img');
            img.src = URL.createObjectURL(dosya);
            img.alt = '';
            hedef.replaceChildren(img);
        });
    });

    // Fotoğrafları yüklemeden önce küçült: telefon fotoğrafları 5-10 MB olur, 1800 px JPEG'e iner (~300-500 KB)
    var AZAMI = 1800;
    var kucult = function (dosya) {
        return new Promise(function (tamam) {
            if (!/^image\/(jpeg|png|webp)$/.test(dosya.type) || typeof createImageBitmap !== 'function') return tamam(dosya);
            createImageBitmap(dosya, { imageOrientation: 'from-image' }).then(function (bmp) {
                var oran = Math.min(1, AZAMI / Math.max(bmp.width, bmp.height));
                if (oran === 1 && dosya.size < 1500000) return tamam(dosya);
                var c = document.createElement('canvas');
                c.width = Math.round(bmp.width * oran);
                c.height = Math.round(bmp.height * oran);
                c.getContext('2d').drawImage(bmp, 0, 0, c.width, c.height);
                c.toBlob(function (b) {
                    if (!b) return tamam(dosya);
                    tamam(new File([b], dosya.name.replace(/\.[^.]+$/, '') + '.jpg', { type: 'image/jpeg' }));
                }, 'image/jpeg', 0.85);
            }, function () { tamam(dosya); });
        });
    };
    var kucultulecek = form.querySelectorAll('input[type=file][data-kucult]');
    var kaydet = form.querySelector('[data-kaydet]');
    var hazirlaniyor = false;
    form.addEventListener('submit', function (e) {
        if (hazirlaniyor) return; // ikinci gönderim: dosyalar küçültüldü
        var dosyaVar = Array.prototype.some.call(kucultulecek, function (g) { return g.files && g.files.length; });
        if (!dosyaVar || typeof DataTransfer === 'undefined') { if (kaydet) kaydet.textContent = 'Kaydediliyor…'; return; }
        e.preventDefault();
        hazirlaniyor = true;
        if (kaydet) { kaydet.disabled = true; kaydet.textContent = 'Fotoğraflar hazırlanıyor…'; }
        Promise.all(Array.prototype.map.call(kucultulecek, function (g) {
            return Promise.all(Array.prototype.map.call(g.files || [], kucult)).then(function (liste) {
                var dt = new DataTransfer();
                liste.forEach(function (f) { dt.items.add(f); });
                g.files = dt.files;
            });
        })).then(function () {
            if (kaydet) kaydet.textContent = 'Yükleniyor…';
            form.submit();
        }, function () { form.submit(); });
    });
})();

(function () {
    'use strict';
    // ---------- Site içeriği: tekrarlanan satırlar (ekle, sil, sırala) ----------
    document.querySelectorAll('[data-tekrar]').forEach(function (kap) {
        var onek = kap.getAttribute('data-tekrar');
        var sablon = kap.querySelector(':scope > template');
        var ekle = kap.querySelector(':scope > [data-ekle]');
        if (ekle && sablon) ekle.addEventListener('click', function () {
            var parca = sablon.content.cloneNode(true);
            var satir = parca.firstElementChild;
            kap.insertBefore(parca, ekle);
            var ilk = satir && satir.querySelector('input, textarea, select');
            if (ilk) ilk.focus();
        });
        kap.addEventListener('click', function (e) {
            var d = e.target.closest('button'); if (!d) return;
            var satir = d.closest('.tekrar-satir'); if (!satir || satir.parentNode !== kap) return;
            if (d.hasAttribute('data-sil')) satir.remove();
            else if (d.hasAttribute('data-yukari') && satir.previousElementSibling && satir.previousElementSibling.classList.contains('tekrar-satir')) kap.insertBefore(satir, satir.previousElementSibling);
            else if (d.hasAttribute('data-asagi') && satir.nextElementSibling && satir.nextElementSibling.classList.contains('tekrar-satir')) kap.insertBefore(satir.nextElementSibling, satir);
        });
        // Gönderirken satırları 0'dan yeniden numarala
        var form = kap.closest('form');
        if (form) form.addEventListener('submit', function () {
            var desen = new RegExp('^' + onek.replace(/\./g, '\\.') + '\\[(\\d+|__i__)\\]');
            Array.prototype.forEach.call(kap.querySelectorAll(':scope > .tekrar-satir'), function (satir, n) {
                satir.querySelectorAll('[name]').forEach(function (g) { g.name = g.name.replace(desen, onek + '[' + n + ']'); });
            });
        });
    });

    // ---------- Site içeriği: hazır renk temaları ----------
    document.querySelectorAll('[data-tema]').forEach(function (d) {
        d.addEventListener('click', function () {
            var r = d.getAttribute('data-tema').split(',');
            [['RenkVurgu', r[0]], ['RenkKoyu', r[1]], ['RenkZemin', r[2]]].forEach(function (x) {
                var g = document.getElementById(x[0]); if (g) g.value = x[1];
            });
            document.querySelectorAll('[data-tema]').forEach(function (b) { b.classList.toggle('secili', b === d); });
        });
    });
})();

// Mobil: alt sekmedeki "Menü" tüm bölümleri alttan açılan bir panelde gösterir
(function () {
    var ac = document.querySelector('[data-menu-ac]');
    var perde = document.querySelector('[data-menu-kapat]');
    var govde = document.getElementById('yan-govde');
    if (!ac || !perde || !govde) return;
    var ayarla = function (acik) {
        document.body.classList.toggle('menu-acik', acik);
        ac.setAttribute('aria-expanded', acik ? 'true' : 'false');
        perde.hidden = !acik;
    };
    ac.addEventListener('click', function () { ayarla(!document.body.classList.contains('menu-acik')); });
    perde.addEventListener('click', function () { ayarla(false); });
    document.addEventListener('keydown', function (e) { if (e.key === 'Escape') ayarla(false); });
    govde.addEventListener('click', function (e) { if (e.target.closest('a')) ayarla(false); });
    window.addEventListener('pageshow', function () { ayarla(false); });
    if (window.matchMedia) {
        var mq = window.matchMedia('(min-width: 1024px)');
        var kapat = function () { if (mq.matches) ayarla(false); };
        if (mq.addEventListener) mq.addEventListener('change', kapat); else if (mq.addListener) mq.addListener(kapat);
    }
})();

// Davetiye listesinde anlık arama ve "ödeme bekleyenler" süzgeci
(function () {
    var kutu = document.querySelector('[data-liste-ara]');
    var filtre = document.querySelector('[data-odeme-filtre]');
    if (!kutu && !filtre) return;
    var bos = document.querySelector('[data-liste-ara-bos]');
    var satirlar = Array.prototype.slice.call(document.querySelectorAll('.urun-listesi > .urun-satir'));
    var sade = function (m) { return (m || '').toLocaleLowerCase('tr').normalize('NFD').replace(/[\u0300-\u036f]/g, '').replace(/ı/g, 'i'); };
    var metinler = satirlar.map(function (s) { return sade(s.querySelector('.urun-bilgi') ? s.querySelector('.urun-bilgi').textContent : s.textContent); });
    var yalnizBekleyen = false;
    var uygula = function () {
        var parcalar = kutu ? sade(kutu.value).split(/\s+/).filter(Boolean) : [];
        var gorunen = 0;
        satirlar.forEach(function (s, i) {
            var uyar = parcalar.every(function (p) { return metinler[i].indexOf(p) !== -1; })
                && (!yalnizBekleyen || s.getAttribute('data-odeme') === 'bekliyor');
            s.hidden = !uyar;
            if (uyar) gorunen++;
        });
        if (bos) bos.hidden = gorunen > 0;
    };
    if (kutu) kutu.addEventListener('input', uygula);
    if (filtre) filtre.addEventListener('click', function () {
        yalnizBekleyen = !yalnizBekleyen;
        filtre.setAttribute('aria-pressed', yalnizBekleyen ? 'true' : 'false');
        filtre.textContent = yalnizBekleyen ? 'Tüm davetiyeleri göster' : 'Yalnızca ödeme bekleyenleri göster';
        uygula();
        var liste = document.querySelector('.urun-listesi');
        if (yalnizBekleyen && liste && liste.scrollIntoView) liste.scrollIntoView({ behavior: 'smooth', block: 'start' });
    });
})();

// Düzenleme formu: "Tamamı ödendi" ödenen tutarı ücrete eşitler
(function () {
    var tamam = document.querySelector('[data-odeme-tamam]');
    if (!tamam) return;
    var ucret = document.querySelector('[data-odeme-ucret]');
    var odenen = document.querySelector('[data-odeme-odenen]');
    tamam.addEventListener('click', function () {
        if (!ucret || !odenen) return;
        if (!ucret.value) { ucret.focus(); return; }
        odenen.value = ucret.value;
        odenen.dispatchEvent(new Event('input', { bubbles: true }));
    });
})();

// Tasarım paketleri: arama ve canlı sayaçlar
(function () {
    var form = document.querySelector('.tp-form');
    if (!form) return;
    var ara = form.querySelector('[data-tp-ara]');
    var satirlar = form.querySelectorAll('.tp-satir');
    if (ara) ara.addEventListener('input', function () {
        var q = ara.value.trim().toLocaleLowerCase('tr');
        satirlar.forEach(function (s) { s.hidden = q.length > 0 && s.getAttribute('data-tp-ad').indexOf(q) < 0; });
    });
    function say() {
        var sayi = {};
        form.querySelectorAll('.tp-secim input:checked').forEach(function (i) { sayi[i.value] = (sayi[i.value] || 0) + 1; });
        form.querySelectorAll('[data-tp-say]').forEach(function (e) { e.querySelector('b').textContent = sayi[e.getAttribute('data-tp-say')] || 0; });
    }
    form.addEventListener('change', say);
})();

// İşaretlenince açılan kutular (ör. ek etkinlik)
(function () {
    'use strict';
    document.querySelectorAll('[data-ac-kutu]').forEach(function (c) {
        var k = document.querySelector('[data-kutu="' + c.getAttribute('data-ac-kutu') + '"]');
        if (!k) return;
        var esitle = function () { k.hidden = !c.checked; };
        c.addEventListener('change', function () { esitle(); if (c.checked) { var i = k.querySelector('input'); if (i && !i.value) i.focus(); } });
        esitle();
    });
})();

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
    window.addEventListener('hashchange', function () { var x = location.hash.slice(1); if (x && $('[data-sekme="' + x + '"]')) sekmeAc(x); });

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

    // PDF / yazdır: body sınıfı hangi baskı görünümünün çıkacağını seçer
    window.lpYazdir = function (tur) {
        document.body.classList.remove('yaz-liste', 'yaz-masa', 'yaz-masraf', 'yaz-qr');
        document.body.classList.add('yaz-' + tur);
        window.print();
    };
    var y = $('[data-yazdir]');
    if (y) y.addEventListener('click', function () { window.lpYazdir('liste'); });
    $$('[data-yazdir-tur="qr"]').forEach(function (b) { b.addEventListener('click', function () { window.lpYazdir('qr'); }); });

    // Sekme çubuğu yatay kaydırılıyorsa aktif sekme görünsün
    $$('[data-sekme]').forEach(function (b) {
        b.addEventListener('click', function () { if (b.scrollIntoView) b.scrollIntoView({ block: 'nearest', inline: 'center', behavior: 'smooth' }); });
    });
})();

// ---------- Masa düzeni + masraf defteri (otomatik kayıt) ----------
(function () {
    var veriEl = document.getElementById('lp-plan-veri');
    if (!veriEl) return;
    var V; try { V = JSON.parse(veriEl.textContent); } catch (e) { return; }
    var $ = function (s, k) { return (k || document).querySelector(s); };
    var $$ = function (s, k) { return Array.prototype.slice.call((k || document).querySelectorAll(s)); };
    var plan = V.plan || {}; plan.masalar = plan.masalar || []; plan.masraflar = plan.masraflar || []; plan.butce = plan.butce || 0; plan.surum = plan.surum || 0;
    var gelenler = V.gelenler || [];
    var TL = new Intl.NumberFormat('tr-TR', { style: 'currency', currency: 'TRY', maximumFractionDigits: 2 });
    var tl = function (n) { return TL.format(n || 0).replace(/,00(?=\D*$)/, ''); };

    // Güvenli DOM üretici: metin her zaman textContent ile yazılır
    function el(etiket, ozellik, cocuklar) {
        var e = document.createElement(etiket);
        if (ozellik) Object.keys(ozellik).forEach(function (k) {
            var v = ozellik[k];
            if (v == null || v === false) return;
            if (k === 'metin') e.textContent = v;
            else if (k === 'sinif') e.className = v;
            else if (k.slice(0, 2) === 'on') e.addEventListener(k.slice(2), v);
            else e.setAttribute(k, v === true ? '' : v);
        });
        (cocuklar || []).forEach(function (c) { if (c != null) e.appendChild(typeof c === 'string' ? document.createTextNode(c) : c); });
        return e;
    }
    function yeniId() { return Math.random().toString(36).slice(2, 10) + Date.now().toString(36).slice(-4); }
    function sayi(v) { // "12.500,50" ya da "12500.5" → 12500.5
        v = String(v == null ? '' : v).trim().replace(/[₺\s]/g, '');
        if (!v) return 0;
        if (v.indexOf(',') >= 0) v = v.replace(/\./g, '').replace(',', '.');
        else if (/^\d{1,3}(\.\d{3})+$/.test(v)) v = v.replace(/\./g, '');
        var n = parseFloat(v); return isFinite(n) && n >= 0 ? Math.round(n * 100) / 100 : NaN;
    }

    // ---- Kayıt ----
    var zamanlayici = null, kaydediliyor = false, bekleyen = false;
    function durum(metin, tur) { $$('[data-kayit-durum]').forEach(function (p) { p.textContent = metin; p.className = 'lp-kayit' + (tur ? ' ' + tur : ''); }); }
    function degisti() { durum('Kaydediliyor…'); bekleyen = true; clearTimeout(zamanlayici); zamanlayici = setTimeout(kaydet, 600); }
    function kaydet() {
        if (kaydediliyor) { zamanlayici = setTimeout(kaydet, 400); return; }
        kaydediliyor = true; bekleyen = false;
        fetch(V.adres, { method: 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify(plan), credentials: 'same-origin' })
            .then(function (r) { return r.json().catch(function () { return {}; }).then(function (j) { return { r: r, j: j }; }); })
            .then(function (x) {
                kaydediliyor = false;
                if (x.r.ok) {
                    plan.surum = x.j.surum;
                    if (!bekleyen) durum('Kaydedildi ✓ ' + new Date().toLocaleTimeString('tr-TR', { hour: '2-digit', minute: '2-digit' }), 'tamam');
                } else if (x.r.status === 409 && x.j.plan) {
                    plan = x.j.plan; plan.masalar = plan.masalar || []; plan.masraflar = plan.masraflar || [];
                    ciz(); durum('Plan başka bir cihazda değiştirilmiş; en güncel hali yüklendi. Son değişikliğinizi kontrol edin.', 'uyari');
                } else { durum('Kaydedilemedi. Bağlantınızı kontrol edin; tekrar deneniyor…', 'hata'); bekleyen = true; zamanlayici = setTimeout(kaydet, 4000); }
            })
            .catch(function () { kaydediliyor = false; bekleyen = true; durum('İnternet bağlantısı yok; bağlanınca kaydedilecek…', 'hata'); zamanlayici = setTimeout(kaydet, 4000); });
    }
    window.addEventListener('beforeunload', function (e) { if (bekleyen || kaydediliyor) { e.preventDefault(); e.returnValue = ''; } });

    // ================= MASALAR =================
    var acikMasa = null; // misafir ekleme paneli açık olan masa
    function oturan() { var m = {}; plan.masalar.forEach(function (t) { t.misafirler.forEach(function (g) { if (g.yanitId) m[g.yanitId] = t; }); }); return m; }
    function dolu(t) { return t.misafirler.reduce(function (a, g) { return a + (g.kisi || 1); }, 0); }
    function bekleyenler() { var o = oturan(); return gelenler.filter(function (g) { return !o[g.id]; }); }

    function masaCiz() {
        var kap = $('[data-masalar]'); if (!kap) return;
        var bek = bekleyenler(), topKap = 0, topDolu = 0;
        plan.masalar.forEach(function (t) { topKap += t.kapasite; topDolu += dolu(t); });
        var bekKisi = bek.reduce(function (a, g) { return a + g.kisi; }, 0);
        var oz = $('[data-masa-ozet]'); oz.textContent = '';
        [[plan.masalar.length, 'masa'], [topDolu + ' / ' + topKap, 'dolu sandalye'], [bekKisi, 'kişi yerleşmedi']].forEach(function (k, i) {
            oz.appendChild(el('div', { sinif: 'lp-kart' + (i === 2 && bekKisi ? ' lp-kart-uyari' : '') }, [el('b', { metin: String(k[0]) }), el('span', { metin: k[1] })]));
        });
        $('[data-hizli]').hidden = plan.masalar.length > 0;
        $('[data-otomatik]').hidden = !plan.masalar.length || !bek.length;
        $('[data-yazdir-tur="masa"]').hidden = !plan.masalar.length;

        // Yerleşmeyenler
        var bk = $('[data-bekleyen]'); bk.textContent = '';
        if (gelenler.length && plan.masalar.length) {
            if (bek.length) {
                bk.appendChild(el('p', { sinif: 'lp-bekleyen-baslik', metin: 'Masası belli olmayan misafirler (' + bek.length + ')' }));
                var ul = el('div', { sinif: 'lp-bekleyen-liste' });
                bek.forEach(function (g) { ul.appendChild(el('span', { sinif: 'lp-etiket' }, [g.ad, el('i', { metin: g.kisi + ' kişi' })])); });
                bk.appendChild(ul);
            } else bk.appendChild(el('p', { sinif: 'lp-bekleyen-tamam', metin: '✓ LCV ile katılan herkesin masası belli.' }));
        } else if (!gelenler.length && plan.masalar.length) {
            bk.appendChild(el('p', { sinif: 'lp-bekleyen-baslik', metin: 'LCV yanıtı gelince “geliyorum” diyenler burada listelenir; şimdilik misafirleri elle ekleyebilirsiniz.' }));
        }

        kap.textContent = '';
        plan.masalar.forEach(function (t, i) { kap.appendChild(masaKarti(t, i)); });
    }

    function masaKarti(t, i) {
        var d = dolu(t), oran = Math.min(100, Math.round(d / t.kapasite * 100)), asim = d > t.kapasite;
        var kart = el('article', { sinif: 'lp-masa' + (asim ? ' asim' : d === t.kapasite ? ' tam' : '') });
        var ad = el('input', { sinif: 'lp-masa-ad', value: t.ad, maxlength: '40', 'aria-label': 'Masa adı',
            onchange: function () { t.ad = ad.value.trim() || ('Masa ' + (i + 1)); ad.value = t.ad; degisti(); } });
        var kapI = el('input', { sinif: 'lp-masa-kap', type: 'number', min: '1', max: '100', value: String(t.kapasite), inputmode: 'numeric', 'aria-label': 'Kapasite',
            onchange: function () { var n = parseInt(kapI.value, 10); t.kapasite = Math.max(1, Math.min(100, isFinite(n) ? n : t.kapasite)); kapI.value = t.kapasite; degisti(); masaCiz(); } });
        var sil = el('button', { type: 'button', sinif: 'lp-ikon-d', 'aria-label': t.ad + ' masasını sil', title: 'Masayı sil', metin: '×',
            onclick: function () {
                if (t.misafirler.length && !confirm('“' + t.ad + '” silinsin mi? Masadaki misafirler yerleşmemiş listesine döner.')) return;
                plan.masalar.splice(plan.masalar.indexOf(t), 1); if (acikMasa === t.id) acikMasa = null; degisti(); masaCiz();
            } });
        kart.appendChild(el('div', { sinif: 'lp-masa-ust' }, [ad, el('label', { sinif: 'lp-masa-kapasite' }, [kapI, el('span', { metin: 'kişilik' })]), sil]));
        kart.appendChild(el('div', { sinif: 'lp-dolum', title: d + ' / ' + t.kapasite }, [el('i', { style: 'width:' + oran + '%' })]));
        kart.appendChild(el('p', { sinif: 'lp-masa-durum', metin: asim ? (d + ' / ' + t.kapasite + ' · kapasite ' + (d - t.kapasite) + ' kişi aşıldı') : (d + ' / ' + t.kapasite + ' · ' + (t.kapasite - d ? (t.kapasite - d) + ' boş sandalye' : 'masa dolu')) }));

        var ul = el('ul', { sinif: 'lp-masa-liste' });
        t.misafirler.forEach(function (g) {
            ul.appendChild(el('li', null, [
                el('span', { metin: g.ad }), el('i', { metin: g.kisi > 1 ? g.kisi + ' kişi' : '1 kişi' }),
                el('button', { type: 'button', sinif: 'lp-ikon-d', 'aria-label': g.ad + ' kişisini masadan çıkar', title: 'Masadan çıkar', metin: '×',
                    onclick: function () { t.misafirler.splice(t.misafirler.indexOf(g), 1); degisti(); masaCiz(); } })
            ]));
        });
        if (t.misafirler.length) kart.appendChild(ul);

        if (acikMasa === t.id) kart.appendChild(ekleFormu(t));
        else kart.appendChild(el('button', { type: 'button', sinif: 'lp-d lp-d-ikincil lp-tam lp-masa-ekle', metin: '+ Misafir ekle',
            onclick: function () { acikMasa = t.id; masaCiz(); var s = $('[data-ekle-sec]'); if (s) s.focus(); } }));
        return kart;
    }

    function ekleFormu(t) {
        var bek = bekleyenler();
        var kutu = el('div', { sinif: 'lp-ekle' });
        if (bek.length) {
            var sec = el('select', { sinif: 'lp-girdi', 'data-ekle-sec': true, 'aria-label': 'LCV yanıtından misafir seçin' }, [el('option', { value: '', metin: 'LCV listesinden seçin…' })]);
            bek.forEach(function (g) { sec.appendChild(el('option', { value: g.id, metin: g.ad + ' · ' + g.kisi + ' kişi' })); });
            sec.addEventListener('change', function () {
                var g = gelenler.filter(function (x) { return x.id === sec.value; })[0]; if (!g) return;
                t.misafirler.push({ yanitId: g.id, ad: g.ad, kisi: g.kisi }); degisti(); masaCiz();
                var s2 = $('[data-ekle-sec]'); if (s2) s2.focus();
            });
            kutu.appendChild(sec);
            kutu.appendChild(el('p', { sinif: 'lp-ekle-veya', metin: 'ya da listede olmayan birini yazın' }));
        }
        var adI = el('input', { sinif: 'lp-girdi', placeholder: 'Ad soyad', maxlength: '60', 'aria-label': 'Misafir adı' });
        var kisiI = el('input', { sinif: 'lp-girdi lp-kisi', type: 'number', min: '1', max: '20', value: '1', inputmode: 'numeric', 'aria-label': 'Kişi sayısı' });
        function elleEkle() {
            var a = adI.value.trim(); if (!a) { adI.focus(); return; }
            var k = parseInt(kisiI.value, 10); k = Math.max(1, Math.min(20, isFinite(k) ? k : 1));
            t.misafirler.push({ yanitId: null, ad: a.slice(0, 60), kisi: k }); degisti(); masaCiz();
            var yeni = $$('.lp-ekle input[aria-label="Misafir adı"]')[0]; if (yeni) yeni.focus();
        }
        adI.addEventListener('keydown', function (e) { if (e.key === 'Enter') { e.preventDefault(); elleEkle(); } });
        kutu.appendChild(el('div', { sinif: 'lp-ekle-satir' }, [adI, kisiI, el('button', { type: 'button', sinif: 'lp-d lp-d-ana', metin: 'Ekle', onclick: elleEkle })]));
        kutu.appendChild(el('button', { type: 'button', sinif: 'lp-ekle-kapat', metin: 'Bitti', onclick: function () { acikMasa = null; masaCiz(); } }));
        return kutu;
    }

    function masaEkle(kapasite) {
        var son = plan.masalar[plan.masalar.length - 1];
        plan.masalar.push({ id: yeniId(), ad: 'Masa ' + (plan.masalar.length + 1), kapasite: kapasite || (son ? son.kapasite : 10), misafirler: [] });
    }
    var me = $('[data-masa-ekle]');
    if (me) me.addEventListener('click', function () {
        if (plan.masalar.length >= 150) { alert('En fazla 150 masa eklenebilir.'); return; }
        masaEkle(); degisti(); masaCiz();
        var kartlar = $$('.lp-masa'); var k = kartlar[kartlar.length - 1]; if (k) { k.scrollIntoView({ behavior: 'smooth', block: 'center' }); var i = $('.lp-masa-ad', k); if (i) i.select(); }
    });
    var ho = $('[data-hizli-olustur]');
    if (ho) ho.addEventListener('click', function () {
        var n = Math.max(1, Math.min(150, parseInt($('[data-hizli-adet]').value, 10) || 0)), k = Math.max(1, Math.min(100, parseInt($('[data-hizli-kapasite]').value, 10) || 10));
        for (var i = 0; i < n; i++) masaEkle(k);
        degisti(); masaCiz();
    });
    var ot = $('[data-otomatik]');
    if (ot) ot.addEventListener('click', function () {
        var bek = bekleyenler().slice().sort(function (a, b) { return b.kisi - a.kisi; }), sigmadi = [];
        bek.forEach(function (g) {
            var t = plan.masalar.filter(function (m) { return m.kapasite - dolu(m) >= g.kisi; })[0];
            if (t) t.misafirler.push({ yanitId: g.id, ad: g.ad, kisi: g.kisi }); else sigmadi.push(g.ad);
        });
        degisti(); masaCiz();
        if (sigmadi.length) alert(sigmadi.length + ' misafire boş yer kalmadı: ' + sigmadi.join(', ') + '. Masa ekleyin ya da kapasiteyi artırın.');
    });

    // ================= MASRAF DEFTERİ =================
    var duzenlenen = null;
    var form = $('[data-masraf-form]');
    var katSec = $('[data-kategori]');
    (V.kategoriler || []).forEach(function (k) { katSec.appendChild(el('option', { value: k, metin: k })); });

    function masrafCiz() {
        var top = 0, ode = 0;
        plan.masraflar.forEach(function (k) { top += k.tutar; ode += Math.min(k.odenen, k.tutar); });
        var kalan = top - ode, butce = plan.butce || 0;
        var oz = $('[data-masraf-ozet]'); oz.textContent = '';
        var butceI = el('input', { sinif: 'lp-butce-girdi', inputmode: 'decimal', value: butce ? new Intl.NumberFormat('tr-TR', { maximumFractionDigits: 2 }).format(butce) : '', placeholder: 'Bütçe girin', 'aria-label': 'Toplam bütçe (₺)',
            onchange: function () { var n = sayi(butceI.value); if (isNaN(n)) { butceI.value = butce || ''; return; } plan.butce = n; degisti(); masrafCiz(); } });
        oz.appendChild(el('div', { sinif: 'lp-kart lp-kart-ana' }, [el('b', { metin: tl(top) }), el('span', { metin: 'toplam masraf' })]));
        oz.appendChild(el('div', { sinif: 'lp-kart' }, [el('b', { metin: tl(ode) }), el('span', { metin: 'ödendi' })]));
        oz.appendChild(el('div', { sinif: 'lp-kart' + (kalan > 0 ? ' lp-kart-uyari' : '') }, [el('b', { metin: tl(kalan) }), el('span', { metin: 'kalan ödeme' })]));
        oz.appendChild(el('label', { sinif: 'lp-kart lp-kart-butce' }, [butceI, el('span', { metin: 'bütçe (₺) · dokunup yazın' })]));
        if (butce > 0) {
            var oran = Math.round(top / butce * 100), asti = top > butce;
            oz.appendChild(el('div', { sinif: 'lp-butce-cubuk' + (asti ? ' asim' : '') }, [
                el('div', { sinif: 'lp-dolum' }, [el('i', { style: 'width:' + Math.min(100, oran) + '%' })]),
                el('p', { metin: asti ? ('Bütçe ' + tl(top - butce) + ' aşıldı (%' + oran + ')') : ('Bütçenin %' + oran + '’i planlandı · ' + tl(butce - top) + ' kaldı') })
            ]));
        }

        var liste = $('[data-masraf-liste]'); liste.textContent = '';
        if (!plan.masraflar.length) {
            liste.appendChild(el('div', { sinif: 'lp-bos' }, [el('b', { metin: 'Henüz masraf yok' }), el('p', { metin: 'Salon, yemek, fotoğrafçı… Her kalemi ekleyin; toplam, ödenen ve kalan otomatik hesaplanır.' })]));
            $('[data-yazdir-tur="masraf"]').hidden = true; return;
        }
        $('[data-yazdir-tur="masraf"]').hidden = false;
        gruplar().forEach(function (gr) {
            var grTop = gr.kalemler.reduce(function (a, k) { return a + k.tutar; }, 0);
            var bolum = el('div', { sinif: 'lp-masraf-grup' }, [el('h3', null, [gr.ad, el('span', { metin: tl(grTop) })])]);
            gr.kalemler.forEach(function (k) {
                var kal = Math.max(0, k.tutar - k.odenen), tam = kal === 0 && k.tutar > 0;
                bolum.appendChild(el('div', { sinif: 'lp-masraf' + (tam ? ' odendi' : '') }, [
                    el('div', { sinif: 'lp-masraf-bilgi' }, [
                        el('b', { metin: k.ad }),
                        el('small', { metin: tam ? 'Tamamı ödendi' : (k.odenen > 0 ? tl(k.odenen) + ' ödendi · ' + tl(kal) + ' kaldı' : 'Ödeme yapılmadı') }),
                        k.not ? el('small', { sinif: 'lp-masraf-not', metin: k.not }) : null
                    ]),
                    el('b', { sinif: 'lp-masraf-tutar', metin: tl(k.tutar) }),
                    el('div', { sinif: 'lp-masraf-dugme' }, [
                        tam ? null : el('button', { type: 'button', sinif: 'lp-mini', metin: 'Ödendi', title: 'Tamamı ödendi olarak işaretle', onclick: function () { k.odenen = k.tutar; degisti(); masrafCiz(); } }),
                        el('button', { type: 'button', sinif: 'lp-mini', metin: 'Düzenle', onclick: function () { duzenle(k); } }),
                        el('button', { type: 'button', sinif: 'lp-mini sil', metin: 'Sil', 'aria-label': k.ad + ' masrafını sil',
                            onclick: function () { if (!confirm('“' + k.ad + '” silinsin mi?')) return; plan.masraflar.splice(plan.masraflar.indexOf(k), 1); if (duzenlenen === k) formuSifirla(); degisti(); masrafCiz(); } })
                    ])
                ]));
            });
            liste.appendChild(bolum);
        });
    }
    function gruplar() {
        var sira = V.kategoriler || [], g = {};
        plan.masraflar.forEach(function (k) { (g[k.kategori] = g[k.kategori] || []).push(k); });
        return Object.keys(g).sort(function (a, b) { return sira.indexOf(a) - sira.indexOf(b); }).map(function (a) { return { ad: a, kalemler: g[a] }; });
    }
    function formuSifirla() {
        duzenlenen = null; form.reset(); $('[data-masraf-baslik]').textContent = 'Masraf ekle';
        $('[data-masraf-kaydet]').textContent = 'Ekle'; $('[data-masraf-vazgec]').hidden = true; $('[data-masraf-hata]').hidden = true;
    }
    function duzenle(k) {
        duzenlenen = k; form.ad.value = k.ad; form.kategori.value = k.kategori;
        form.tutar.value = String(k.tutar).replace('.', ','); form.odenen.value = k.odenen ? String(k.odenen).replace('.', ',') : ''; form.not.value = k.not || '';
        $('[data-masraf-baslik]').textContent = 'Masrafı düzenle'; $('[data-masraf-kaydet]').textContent = 'Kaydet'; $('[data-masraf-vazgec]').hidden = false;
        form.scrollIntoView({ behavior: 'smooth', block: 'center' }); form.ad.focus();
    }
    if (form) {
        form.addEventListener('submit', function (e) {
            e.preventDefault();
            var hata = $('[data-masraf-hata]'), ad = form.ad.value.trim(), tutar = sayi(form.tutar.value), odenen = sayi(form.odenen.value);
            var mesaj = !ad ? 'Masrafın adını yazın.' : (isNaN(tutar) || tutar <= 0) ? 'Tutarı rakamla yazın (örn. 25.000).' : isNaN(odenen) ? 'Ödenen tutarı rakamla yazın.' : odenen > tutar ? 'Ödenen tutar, toplam tutardan fazla olamaz.' : (!duzenlenen && plan.masraflar.length >= 400) ? 'En fazla 400 masraf kalemi eklenebilir.' : '';
            if (mesaj) { hata.textContent = mesaj; hata.hidden = false; return; }
            var k = duzenlenen || { id: yeniId() };
            k.ad = ad.slice(0, 80); k.kategori = form.kategori.value; k.tutar = tutar; k.odenen = odenen; k.not = form.not.value.trim().slice(0, 200);
            if (!duzenlenen) plan.masraflar.push(k);
            formuSifirla(); degisti(); masrafCiz();
        });
        $('[data-masraf-vazgec]').addEventListener('click', formuSifirla);
    }

    // ================= YAZDIRMA =================
    function yazdirHazirla(tur) {
        var k = $('[data-yazdir-js]'); k.textContent = '';
        var isim = document.body.getAttribute('data-isimler'), tarih = document.body.getAttribute('data-tarih');
        if (tur === 'masa') {
            k.appendChild(el('h1', { metin: 'Masa düzeni' }));
            k.appendChild(el('p', { metin: isim + ' · ' + tarih }));
            var izgara = el('div', { sinif: 'lp-yaz-masalar' });
            plan.masalar.forEach(function (t) {
                var ul = el('ol'); t.misafirler.forEach(function (g) { ul.appendChild(el('li', { metin: g.ad + (g.kisi > 1 ? ' (' + g.kisi + ' kişi)' : '') })); });
                izgara.appendChild(el('div', { sinif: 'lp-yaz-masa' }, [el('h2', { metin: t.ad }), el('small', { metin: dolu(t) + ' / ' + t.kapasite + ' kişi' }), ul]));
            });
            k.appendChild(izgara);
            var hepsi = []; plan.masalar.forEach(function (t) { t.misafirler.forEach(function (g) { hepsi.push([g.ad, t.ad, g.kisi]); }); });
            if (hepsi.length) {
                hepsi.sort(function (a, b) { return a[0].localeCompare(b[0], 'tr'); });
                k.appendChild(el('h1', { sinif: 'lp-yaz-yeni', metin: 'Kim hangi masada?' }));
                k.appendChild(el('p', { metin: 'Karşılama için alfabetik liste' }));
                var tb = el('tbody'); hepsi.forEach(function (r) { tb.appendChild(el('tr', null, [el('td', { metin: r[0] }), el('td', { metin: r[1] }), el('td', { metin: String(r[2]) })])); });
                k.appendChild(el('table', null, [el('thead', null, [el('tr', null, [el('th', { metin: 'Misafir' }), el('th', { metin: 'Masa' }), el('th', { metin: 'Kişi' })])]), tb]));
            }
        } else if (tur === 'masraf') {
            var top = 0, ode = 0; plan.masraflar.forEach(function (m) { top += m.tutar; ode += Math.min(m.odenen, m.tutar); });
            k.appendChild(el('h1', { metin: 'Masraf defteri' }));
            k.appendChild(el('p', { metin: isim + ' · ' + tarih + ' · Toplam ' + tl(top) + ' · Ödenen ' + tl(ode) + ' · Kalan ' + tl(top - ode) + (plan.butce ? ' · Bütçe ' + tl(plan.butce) : '') }));
            var tb2 = el('tbody');
            gruplar().forEach(function (gr) {
                tb2.appendChild(el('tr', { sinif: 'lp-yaz-grup' }, [el('td', { colspan: '5', metin: gr.ad })]));
                gr.kalemler.forEach(function (m) { tb2.appendChild(el('tr', null, [el('td', { metin: m.ad }), el('td', { metin: tl(m.tutar) }), el('td', { metin: tl(m.odenen) }), el('td', { metin: tl(Math.max(0, m.tutar - m.odenen)) }), el('td', { metin: m.not || '' })])); });
            });
            k.appendChild(el('table', null, [el('thead', null, [el('tr', null, ['Kalem', 'Tutar', 'Ödenen', 'Kalan', 'Not'].map(function (b) { return el('th', { metin: b }); }))]), tb2]));
        }
        k.appendChild(el('p', { sinif: 'lp-yazdir-alt', metin: 'Online Davetiye · ÇevikPos — ' + new Date().toLocaleString('tr-TR') }));
    }
    $$('[data-yazdir-tur="masa"], [data-yazdir-tur="masraf"]').forEach(function (b) {
        b.addEventListener('click', function () { var tur = b.getAttribute('data-yazdir-tur'); yazdirHazirla(tur); window.lpYazdir(tur); });
    });

    function ciz() { masaCiz(); masrafCiz(); }
    ciz();
})();

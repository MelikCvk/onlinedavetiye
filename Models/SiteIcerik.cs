namespace DavetiyeWeb.Models;

/// <summary>
/// Tanıtım sayfasının (ana sayfa) yönetim panelinden düzenlenen tüm içeriği. App_Data/site.json'da saklanır.
/// Başlıklarda *yıldız içindeki* kelimeler altın italik vurguyla gösterilir.
/// </summary>
public sealed class SiteIcerik
{
    // ---------- Genel ----------
    public string SiteAdi { get; set; } = SiteVarsayilan.SiteAdi;
    public string SiteAltAdi { get; set; } = SiteVarsayilan.SiteAltAdi;
    public string? LogoYolu { get; set; }
    public string SayfaBasligi { get; set; } = SiteVarsayilan.Baslik;
    public string SayfaAciklamasi { get; set; } = SiteVarsayilan.Aciklama;
    public string? PaylasimGorseli { get; set; }
    public string UstMenuDugmesi { get; set; } = "Bilgi al";
    public List<SiteLink> Menu { get; set; } =
    [
        new() { Ad = "Tasarımlar", Adres = "#tasarimlar" }, new() { Ad = "Özellikler", Adres = "#ozellikler" },
        new() { Ad = "Nasıl çalışır", Adres = "#nasil" }, new() { Ad = "SSS", Adres = "#sss" }
    ];

    // ---------- Renkler ----------
    public string RenkVurgu { get; set; } = "#b8893b";
    public string RenkKoyu { get; set; } = "#1d1712";
    public string RenkZemin { get; set; } = "#faf6f0";

    // ---------- Bölüm sırası ----------
    public List<string> BolumSirasi { get; set; } = [.. SiteBolumleri.Liste.Select(b => b.Kod)];

    // ---------- İletişim ----------
    /// <summary>Yalnızca rakam, ülke koduyla (905xxxxxxxxx). Boşsa düğmeler site içi "Bilgi al" formuna gider.</summary>
    public string WhatsApp { get; set; } = "";
    public string WhatsAppMesaji { get; set; } = "Merhaba, online davetiye hakkında bilgi almak istiyorum.";
    /// <summary>Tasarım kartındaki "Bunu istiyorum" mesajı. {tur}, {tasarim}, {link} yer tutucuları kullanılabilir.</summary>
    public string TasarimMesaji { get; set; } = "Merhaba, {tur} için “{tasarim}” tasarımıyla davetiye yaptırmak istiyorum: {link}";
    /// <summary>"whatsapp": numara varsa WhatsApp'ı açar, yoksa form. "form": tüm düğmeler site içi "Bilgi al" formuna gider.</summary>
    public string IletisimYontemi { get; set; } = "whatsapp";
    /// <summary>Eski sürümden kalan dış iletişim linki; artık kullanılmıyor (site içi forma geçildi).</summary>
    public string? IletisimLinki { get; set; }
    public string FormBaslik { get; set; } = "Bilgi *alın*";
    public string FormMetin { get; set; } = "Formu doldurun, en kısa sürede sizi arayalım ya da WhatsApp'tan yazalım.";
    public string FormTesekkur { get; set; } = "Talebiniz bize ulaştı. En kısa sürede sizinle iletişime geçeceğiz.";
    /// <summary>KVKK metinlerindeki veri sorumlusu (şirket yoksa işletme sahibinin adı soyadı).</summary>
    public string VeriSorumlusu { get; set; } = VarsayilanVeriSorumlusu;
    /// <summary>Panelde boş bırakılırsa kullanılan veri sorumlusu.</summary>
    public const string VarsayilanVeriSorumlusu = "Melik Çevik";
    /// <summary>KVKK yazılı başvuru adresi; boşsa iletişim adresi kullanılır.</summary>
    public string VeriSorumlusuAdres { get; set; } = "";
    /// <summary>KVKK başvuru e-postası; boşsa iletişim e-postası kullanılır.</summary>
    public string KvkkEposta { get; set; } = "";
    /// <summary>Google Search Console "HTML etiketi" doğrulama kodu (yalnızca content değeri).</summary>
    public string GoogleDogrulama { get; set; } = "";
    /// <summary>İletişim kutusunda (ek sayfalar) gösterilen bilgiler; boş olanlar gizlenir.</summary>
    public string Telefon { get; set; } = "";
    public string Eposta { get; set; } = "";
    public string Adres { get; set; } = "";
    public string CalismaSaatleri { get; set; } = "";
    public string Instagram { get; set; } = "";

    // ---------- Hero ----------
    public string HeroRozet { get; set; } = SiteVarsayilan.Rozet;
    public string HeroBaslik { get; set; } = "Davetiyeniz açıldığı an *büyülesin.*";
    public string HeroMetin { get; set; } = "Müzikli, animasyonlu, size özel bir davetiye sayfası. Linki WhatsApp'tan paylaşın; katılım yanıtları ve misafir fotoğrafları tek ekranda toplansın.";
    public string HeroDugme1 { get; set; } = "Tasarımları inceleyin";
    public string HeroDugme2 { get; set; } = "WhatsApp'tan yazın";
    public List<string> HeroMaddeler { get; set; } = ["Aynı gün teslim", "Uygulama gerekmez", "LCV ve anı albümü dahil"];
    public bool HeroTelefon { get; set; } = true;
    public string HeroTelefonNotu { get; set; } = "Canlı önizleme · ekrana dokunup davetiyeyi açın";
    public List<SiteOnizleme> HeroOnizlemeler { get; set; } =
    [
        new() { Ad = "Düğün", Kod = "ornek-araba" }, new() { Ad = "Nişan", Kod = "ornek-nisan" }, new() { Ad = "Kına", Kod = "ornek-kina" },
        new() { Ad = "Sünnet", Kod = "ornek-sunnet" }, new() { Ad = "Doğum günü", Kod = "ornek-dogumgunu" },
        new() { Ad = "Bebek", Kod = "ornek-bebek-leylek" }, new() { Ad = "Mezuniyet", Kod = "ornek-mezuniyet-kep" },
        new() { Ad = "Asker", Kod = "ornek-asker-bayrak" }, new() { Ad = "Açılış", Kod = "ornek-acilis-makas" }
    ];
    public int OnizlemeSurumu { get; set; }

    // ---------- Rakam şeridi ----------
    public bool SeritGoster { get; set; } = true;
    /// <summary>Değerde {tasarim} ve {kategori} yer tutucuları gerçek sayılarla değişir.</summary>
    public List<SiteDegerEtiket> Serit { get; set; } =
    [
        new() { Deger = "{tasarim}", Etiket = "canlı tasarım" }, new() { Deger = "{kategori}", Etiket = "davet türü" },
        new() { Deger = "1 link", Etiket = "sınırsız paylaşım" }, new() { Deger = "Aynı gün", Etiket = "teslim" }
    ];

    // ---------- Tasarımlar ----------
    public bool TasarimGoster { get; set; } = true;
    public string TasarimEtiket { get; set; } = "Canlı örnekler";
    public string TasarimBaslik { get; set; } = "Her davet için *imza* bir tasarım";
    public string TasarimMetin { get; set; } = "Bir karta dokunun, davetiye telefonunuzda açılsın. Sesi açmayı unutmayın.";
    public string TasarimDugme { get; set; } = "Bunu istiyorum";
    /// <summary>Vitrine eklenen yeni demoların bir kez kayıtlı kategorilere işlenmesi için (bkz. SiteDeposu.Gecir).</summary>
    public int KategoriSurumu { get; set; }
    public List<SiteKategori> Kategoriler { get; set; } =
    [
        new() { Ad = "Düğün", Kodlar = "ornek-araba, ornek, ornek-kapadokya, ornek-bogaz, ornek-gece, ornek-editoryal, ornek-botanik, ornek-mektup, ornek-kemer, ornek-klasik, ornek-deco, ornek-ege, ornek-kis, ornek-plak, ornek-kitap, ornek-saat, ornek-fener, ornek-bilet" },
        new() { Ad = "Nişan & Söz", Kodlar = "ornek-nisan, ornek-nisan-botanik, ornek-soz, ornek-nisan-sampanya, ornek-nisan-kagit, ornek-soz-kurdele, ornek-soz-cini, ornek-nisan-polaroid, ornek-nisan-vitray, ornek-soz-kahve, ornek-soz-ferman, ornek-nisan-origami, ornek-nisan-kafes, ornek-nisan-yildiz, ornek-soz-kilit, ornek-soz-oya" },
        new() { Ad = "Kına", Kodlar = "ornek-kina, ornek-kina-sinematik, ornek-kina-duvak, ornek-kina-desen, ornek-kina-bohca, ornek-kina-tepsi, ornek-kina-ayna, ornek-kina-nar, ornek-kina-kandil" },
        new() { Ad = "Sünnet", Kodlar = "ornek-sunnet, ornek-masal, ornek-sunnet-uzay, ornek-sunnet-karinca, ornek-sunnet-kale, ornek-sunnet-dino, ornek-sunnet-cizgi, ornek-sunnet-tren, ornek-sunnet-pelerin" },
        new() { Ad = "Doğum Günü", Kodlar = "ornek-dogumgunu, ornek-dogumgunu-masal, ornek-30-yas, ornek-dogumgunu-neon, ornek-dogumgunu-okyanus, ornek-dogumgunu-piksel, ornek-dogumgunu-hediye, ornek-dogumgunu-sihir, ornek-dogumgunu-dondurma, ornek-dogumgunu-maske, ornek-dogumgunu-yildizkiz, ornek-dogumgunu-robot" },
        new() { Ad = "Bebek", Kodlar = "ornek-bebek-cinsiyet, ornek-bebek-leylek, ornek-bebek-dis, ornek-bebek-mevlit, ornek-bebek-besik" },
        new() { Ad = "Mezuniyet", Kodlar = "ornek-mezuniyet-kep, ornek-mezuniyet-diploma, ornek-mezuniyet-tahta, ornek-mezuniyet-yillik, ornek-mezuniyet-madalya" },
        new() { Ad = "Asker Uğurlama", Kodlar = "ornek-asker-bayrak, ornek-asker-kunye, ornek-asker-mektup, ornek-asker-kamuflaj, ornek-asker-davul" },
        new() { Ad = "Açılış & Kurumsal", Kodlar = "ornek-acilis-makas, ornek-acilis-tabela, ornek-acilis-kepenk, ornek-kurumsal-gala, ornek-kurumsal-lansman" }
    ];

    // ---------- Özellikler ----------
    public bool OzellikGoster { get; set; } = true;
    public string OzellikEtiket { get; set; } = "Hepsi dahil";
    public string OzellikBaslik { get; set; } = "Bir davetiyeden *fazlası*";
    public string OzellikMetin { get; set; } = "Misafirlerinizi etkileyen bir açılış, sizi yoran işlerden kurtaran araçlar.";
    public List<SiteKart> Ozellikler { get; set; } =
    [
        new() { Ikon = "muzik", Baslik = "Müzikli, animasyonlu açılış", Metin = "Davetiye bir dokunuşla açılır: zarf, perde, yüzük kutusu ya da gelin arabası… Sizin şarkınız ya da hazır müziklerimiz çalar.", Genis = true },
        new() { Ikon = "tik", Baslik = "Katılım takibi (LCV)", Metin = "Misafir “Katılacağım” der, kişi sayısını yazar; liste anında size gelir, Excel'e aktarılır." },
        new() { Ikon = "kamera", Baslik = "Anı albümü", Metin = "Misafirler o gün çektikleri fotoğrafları davetiyeden size gönderir; tek tıkla indirirsiniz." },
        new() { Ikon = "kisi", Baslik = "Kişiye özel karşılama", Metin = "Linke misafirin adını ekleyin; davetiye “Sevgili Ahmet Bey,” diye açılsın." },
        new() { Ikon = "saat", Baslik = "Geri sayım, konum, hatırlatıcı", Metin = "Büyük güne kalan süre, tek dokunuşla yol tarifi, iPhone ve Android takvim hatırlatıcısı." },
        new() { Ikon = "hediye", Baslik = "Hediye / IBAN", Metin = "Takı göndermek isteyenler için IBAN, tek dokunuşla kopyalanır." },
        new() { Ikon = "baglanti", Baslik = "Size özel bağlantı", Metin = "onlinedavetiye.cevikpos.com/isimleriniz — WhatsApp'ta fotoğraflı önizlemeyle paylaşılır." }
    ];

    // ---------- Karşılaştırma ----------
    public bool KarsilastirmaGoster { get; set; } = true;
    public string KarsilastirmaEtiket { get; set; } = "Neden online?";
    public string KarsilastirmaBaslik { get; set; } = "Kağıt mı, *online* mı?";
    public string KarsilastirmaSol { get; set; } = "Kağıt davetiye";
    public string KarsilastirmaSag { get; set; } = "Online davetiye";
    public List<SiteKarsilastirma> Karsilastirma { get; set; } =
    [
        new() { Konu = "Hazırlık", Sol = "Tasarım, baskı ve kargo bekler", Sag = "Aynı gün hazır" },
        new() { Konu = "Dağıtım", Sol = "Elden ya da postayla tek tek", Sag = "Tek link, WhatsApp'tan saniyeler içinde" },
        new() { Konu = "Katılım yanıtı", Sol = "Telefonla tek tek sorulur", Sag = "Otomatik liste, kişi sayısıyla" },
        new() { Konu = "Değişiklik", Sol = "Yeniden baskı gerekir", Sag = "Anında güncellenir" },
        new() { Konu = "Deneyim", Sol = "Sessiz bir kart", Sag = "Müzik, animasyon, geri sayım, konum" }
    ];

    // ---------- Adımlar ----------
    public bool AdimGoster { get; set; } = true;
    public string AdimEtiket { get; set; } = "3 adımda";
    public string AdimBaslik { get; set; } = "Nasıl *çalışır?*";
    public List<SiteKart> Adimlar { get; set; } =
    [
        new() { Baslik = "Tasarımı seçin", Metin = "Örneklerden beğendiğinizi seçin, “Bunu istiyorum” ile bize yazın." },
        new() { Baslik = "Bilgileri gönderin", Metin = "İsimler, tarih, mekân, fotoğraflar ve istediğiniz müzik. Gerisini biz hazırlarız." },
        new() { Baslik = "Linki paylaşın", Metin = "Davetiyeniz aynı gün hazır. Misafirlerinize gönderin, yanıtları size özel sayfadan izleyin." }
    ];

    // ---------- Paketler ----------
    public bool PaketGoster { get; set; }
    public string PaketEtiket { get; set; } = "Paketler";
    public string PaketBaslik { get; set; } = "Size uygun *paketi* seçin";
    public string PaketMetin { get; set; } = "Tüm paketlerde müzikli açılış, geri sayım, konum ve katılım takibi dahildir.";
    public string PaketNotu { get; set; } = "Fiyatlara KDV dahildir. Özel istekleriniz için bize yazın.";
    /// <summary>Paket düğmesinin WhatsApp mesajı; {paket} paket adıyla değişir.</summary>
    public string PaketMesaji { get; set; } = "Merhaba, {paket} paketi hakkında bilgi almak istiyorum.";
    public const string PremiumOzellikleri = "20 premium tasarım, her biri bambaşka bir deneyim\nHikâye modu, kaydırdıkça sinema, telefonu eğince derinlik\nGelen arama, mesajlaşma, şimdi çalıyor, kazı kazan\nBuğulu cam, el feneri, kumsala yazı, uçak penceresi\nTelefonu salla, mumları üfle, harita, video kapak ve daha fazlası\nİmza paketindeki her şey\nKişiye özel karşılama\nÖncelikli teslim";
    /// <summary>Premium paketin önceki metinleri; kayıtlı sitede bunlardan biri varsa yenisiyle değiştirilir.</summary>
    public static readonly string[] EskiPremiumOzellikleri =
    [
        "8 premium tasarım: Gelin Arabası, Kapadokya, Boğaz Gecesi, Yıldızlı Gece, Art Deco, Yüzük, Şehzade, Al Duvak\nSinematik açılış sahneleri\nİmza paketindeki her şey\nKişiye özel karşılama\nÖncelikli teslim",
        "8 premium tasarım: Çiçekli Kameriye, Bağ Evi, Karlı Dağ Evi, Söz ve Yüzük, Kırmızı Güller, Beyaz At, Dönme Dolap, Pembe Bulutlar\nGerçek fotoğraflı sinematik kapaklar\nİmza paketindeki her şey\nKişiye özel karşılama\nÖncelikli teslim",
        "16 premium tasarım, her biri bambaşka bir deneyim\nHikâye modu, kaydırdıkça sinema, telefonu eğince derinlik\nGelen arama, mesajlaşma, buğulu cam, kazı kazan\nTelefonu salla, mumları üfle, son yapboz parçası\nHarita yolculuğu, kalp atışı, video kapak ve daha fazlası\nİmza paketindeki her şey\nKişiye özel karşılama\nÖncelikli teslim"
    ];
    public List<SitePaket> Paketler { get; set; } =
    [
        new() { Ad = "Klasik", Aciklama = "Şık ve sade bir davetiye", Fiyat = "", FiyatNotu = "", Dugme = "Bilgi al",
            Ozellikler = "8 klasik tasarım (Altın Çerçeve, Dantel, Mermer…)\nMüzikli açılış\nGeri sayım ve konum\nKatılım takibi (LCV)" },
        new() { Ad = "İmza", Aciklama = "En çok tercih edilen", Fiyat = "", FiyatNotu = "", Dugme = "Bunu istiyorum", Onerilen = true,
            Ozellikler = "Tüm imza tasarımlar (Nişan, Kına, Sünnet, Doğum günü, Bebek, Mezuniyet…)\nAnimasyonlu açılış sahnesi\nKendi şarkınız\nKatılım takibi ve anı albümü\nHediye / IBAN" },
        new() { Ad = "Premium", Aciklama = "Her biri bambaşka bir deneyim", Fiyat = "", FiyatNotu = "", Dugme = "Bilgi al",
            Ozellikler = PremiumOzellikleri }
    ];

    // ---------- SSS ----------
    public bool SssGoster { get; set; } = true;
    public string SssEtiket { get; set; } = "Merak edilenler";
    public string SssBaslik { get; set; } = "Sıkça sorulan *sorular*";
    public List<SiteSoru> Sorular { get; set; } =
    [
        new() { Soru = "Davetiyem ne kadar sürede hazır olur?", Cevap = "Bilgileriniz ve fotoğraflarınız bize ulaştıktan sonra davetiyenizi genellikle aynı gün hazırlayıp linkini gönderiyoruz." },
        new() { Soru = "Misafirlerin uygulama indirmesi gerekiyor mu?", Cevap = "Hayır. Davetiye bir web sayfasıdır; WhatsApp'tan gelen linke dokunan herkes telefonunda hemen açar." },
        new() { Soru = "Müziği kendim seçebilir miyim?", Cevap = "Evet. Hazır müziklerimizden birini seçebilir ya da kendi şarkınızı MP3 olarak gönderebilirsiniz." },
        new() { Soru = "Fotoğrafım yoksa ne olur?", Cevap = "Gelin Arabası, Kapadokya, Boğaz, Şehzade ve Parti gibi illüstrasyonlu tasarımlarımız fotoğrafsız da çok şık görünür." },
        new() { Soru = "Katılım yanıtlarını nasıl göreceğim?", Cevap = "Size özel bir link veriyoruz. Kimin kaç kişiyle geleceğini anlık görür, listeyi Excel'e aktarabilirsiniz." },
        new() { Soru = "Davetiye ne kadar süre yayında kalır?", Cevap = $"Etkinliğinizden {Davetiye.SaklamaGunu} gün sonra yayından kaldırılır; fotoğraflar ve misafir yanıtları silinir." },
        new() { Soru = "Sonradan değişiklik yapılabilir mi?", Cevap = "Evet. Saat, mekân ya da metin değişirse güncelleriz; link aynı kalır, misafirleriniz hep son hâli görür." }
    ];

    // ---------- Son çağrı ----------
    public bool CagriGoster { get; set; } = true;
    public string CagriUst { get; set; } = "En özel gününüze yakışan bir davet";
    public string CagriBaslik { get; set; } = "Hemen başlayalım";
    public string CagriMetin { get; set; } = "Tasarımınızı seçin, bilgilerinizi gönderin; davetiyeniz aynı gün hazır.";
    public string CagriDugme { get; set; } = "WhatsApp'tan yazın";
    /// <summary>Boşsa ilk demonun kapak fotoğrafı kullanılır.</summary>
    public string? CagriGorseli { get; set; }

    // ---------- Alt bilgi ----------
    public string AltMetin { get; set; } = SiteVarsayilan.AltMetin;
    public List<SiteLink> AltLinkler { get; set; } =
    [
        new() { Ad = "Tasarımlar", Adres = "#tasarimlar" }, new() { Ad = "SSS", Adres = "#sss" }, new() { Ad = "Bilgi al", Adres = "/bilgi-al" }
    ];
    public bool YuzenDugme { get; set; } = true;
}

/// <summary>Ana sayfada sırası değiştirilebilen bölümler (giriş ekranı her zaman en üstte).</summary>
public static class SiteBolumleri
{
    public static readonly IReadOnlyList<(string Kod, string Ad)> Liste =
    [
        ("serit", "Rakam şeridi"), ("tasarimlar", "Tasarımlar"), ("ozellikler", "Özellikler"), ("karsilastirma", "Karşılaştırma tablosu"),
        ("adimlar", "Nasıl çalışır"), ("paketler", "Paketler"), ("sss", "Sıkça sorulan sorular"), ("cagri", "Son çağrı")
    ];

    /// <summary>Kayıtlı sırayı doğrular; eksik bölümleri sona ekler.</summary>
    public static List<string> Duzelt(IEnumerable<string>? sira)
    {
        var gecerli = Liste.Select(b => b.Kod).ToList();
        var sonuc = (sira ?? []).Where(gecerli.Contains).Distinct().ToList();
        // Sonradan eklenen bölüm, varsayılan sıradaki kendinden önceki bölümün hemen arkasına yerleşir
        foreach (var eksik in gecerli.Except(sonuc).ToList())
        {
            var once = gecerli.Take(gecerli.IndexOf(eksik)).LastOrDefault(sonuc.Contains);
            sonuc.Insert(once is null ? 0 : sonuc.IndexOf(once) + 1, eksik);
        }
        return sonuc;
    }

    /// <summary>Hazır renk temaları: (ad, vurgu, koyu, zemin).</summary>
    public static readonly IReadOnlyList<(string Ad, string Vurgu, string Koyu, string Zemin)> Temalar =
    [
        ("Altın", "#b8893b", "#1d1712", "#faf6f0"), ("Gül kurusu", "#b9786c", "#3b2328", "#fbf3ee"), ("Zümrüt", "#2f8f6b", "#10231c", "#f3f7f4"),
        ("Lacivert & altın", "#c9a052", "#0f2259", "#f5f6fb"), ("Lavanta", "#8b5cf6", "#1e1035", "#f8f5ff"), ("Bordo", "#a3243b", "#2a0a12", "#fbf5f2")
    ];
}

public sealed class SitePaket
{
    public string Ad { get; set; } = "";
    public string Aciklama { get; set; } = "";
    /// <summary>Serbest metin (ör. "₺1.490"); boşsa "Fiyat için yazın" gösterilir.</summary>
    public string Fiyat { get; set; } = "";
    public string FiyatNotu { get; set; } = "";
    /// <summary>Her satır bir madde.</summary>
    public string Ozellikler { get; set; } = "";
    public string Dugme { get; set; } = "";
    public bool Onerilen { get; set; }
}

public sealed class SiteOnizleme { public string Ad { get; set; } = ""; public string Kod { get; set; } = ""; }
public sealed class SiteDegerEtiket { public string Deger { get; set; } = ""; public string Etiket { get; set; } = ""; }
public sealed class SiteKategori { public string Ad { get; set; } = ""; public string Kodlar { get; set; } = ""; }
public sealed class SiteKart { public string Ikon { get; set; } = ""; public string Baslik { get; set; } = ""; public string Metin { get; set; } = ""; public bool Genis { get; set; } }
public sealed class SiteKarsilastirma { public string Konu { get; set; } = ""; public string Sol { get; set; } = ""; public string Sag { get; set; } = ""; }
public sealed class SiteSoru { public string Soru { get; set; } = ""; public string Cevap { get; set; } = ""; }
public sealed class SiteLink { public string Ad { get; set; } = ""; public string Adres { get; set; } = ""; }

/// <summary>Varsayılan metinler ve eski sürüm değerleri (geçiş için).</summary>
public static class SiteVarsayilan
{
    public const string SiteAdi = "Sahrelya";
    public const string SiteAltAdi = "Online Davetiye";
    public const string AltMetin = "© {yil} Sahrelya · Bir ÇevikPos markasıdır";
    public const string Baslik = "Sahrelya | Online Davetiye: Müzikli Düğün, Nişan, Kına";
    // Sahrelya markasından önceki varsayılanlar (SiteDeposu.MarkayiGuncelle bir kez yenisine çevirir)
    public const string OncekiSiteAdi = "Online Davetiye";
    public const string OncekiSiteAltAdi = "ÇevikPos";
    public const string OncekiAltMetin = "© {yil} ÇevikPos · Online Davetiye";
    public const string OncekiBaslik = "Online Davetiye | Müzikli Dijital Düğün, Nişan, Kına Davetiyesi";
    public const string EskiBaslik = "Online Davetiye · Müzikli, animasyonlu davetiyeler · ÇevikPos";
    public const string Rozet = "Online davetiye · Düğün · Nişan · Kına · Sünnet";
    public const string EskiRozet = "Düğün · Nişan · Kına · Sünnet · Doğum günü";
    public static readonly string[] DavetTurleri = ["Düğün", "Nişan", "Kına", "Söz", "Sünnet", "Doğum günü", "Bebek", "Mezuniyet", "Asker Uğurlama", "Açılış & Kurumsal", "Mevlit", "Diğer"];
    public const string EskiAciklama = "Düğün, nişan, kına, sünnet ve doğum günü için müzikli, animasyonlu online davetiye. Linki WhatsApp'tan paylaşın; katılım yanıtları ve misafir fotoğrafları tek ekranda.";
    public const string Aciklama = "Düğün, nişan, sünnet, doğum günü, bebek, mezuniyet, asker uğurlama ve açılış için müzikli, animasyonlu online davetiye. Linki WhatsApp'tan paylaşın, katılımı tek ekrandan takip edin.";
}

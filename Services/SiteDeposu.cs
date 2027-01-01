using System.Net;
using System.Text.Json;
using System.Text.RegularExpressions;
using DavetiyeWeb.Models;
using Microsoft.AspNetCore.Html;

namespace DavetiyeWeb.Services;

/// <summary>Tanıtım sayfası içeriği (App_Data/site.json). Dosya yoksa varsayılan içerik kullanılır.</summary>
public sealed partial class SiteDeposu(VeriYollari yollar, AyarDeposu ayarlar, ILogger<SiteDeposu> log)
{
    private readonly Lock _kilit = new();
    private SiteIcerik? _icerik;
    private string Dosya => Path.Combine(yollar.Kok, "site.json");

    public SiteIcerik Oku()
    {
        lock (_kilit)
        {
            if (_icerik is not null) return _icerik;
            if (File.Exists(Dosya))
            {
                try { _icerik = JsonSerializer.Deserialize<SiteIcerik>(File.ReadAllText(Dosya), DavetiyeDeposu.JsonSecenekleri); }
                catch (JsonException ex) { log.LogError(ex, "site.json okunamadı; varsayılan içerik kullanılıyor."); }
            }
            // Önceki sürümde WhatsApp numarası panel ayarlarındaydı
            _icerik ??= new SiteIcerik { WhatsApp = ayarlar.Oku().WhatsApp };
            Gecir(_icerik);
            AcilisFiyatlariniUygula(_icerik);
            PaketleriGuncelle(_icerik);
            PremiumMetniniGuncelle(_icerik);
            MarkayiGuncelle(_icerik);
            return _icerik;
        }
    }

    /// <summary>Eski kayıtları günceller: dış site (cevikpos.com) iletişim linkleri site içi forma, eski varsayılan başlıklar yenisine.</summary>
    private static void Gecir(SiteIcerik s)
    {
        s.IletisimLinki = null;
        foreach (var l in s.AltLinkler.Concat(s.Menu))
            if (l.Adres.Contains("cevikpos.com/#iletisim", StringComparison.OrdinalIgnoreCase)) { l.Adres = "/bilgi-al"; if (l.Ad == "İletişim") l.Ad = "Bilgi al"; }
        if (s.SayfaBasligi == SiteVarsayilan.EskiBaslik) s.SayfaBasligi = SiteVarsayilan.Baslik;
        if (s.HeroRozet == SiteVarsayilan.EskiRozet) s.HeroRozet = SiteVarsayilan.Rozet;
        if (s.SayfaAciklamasi == SiteVarsayilan.EskiAciklama) s.SayfaAciklamasi = SiteVarsayilan.Aciklama;
        if (s.IletisimYontemi is not ("whatsapp" or "form")) s.IletisimYontemi = "whatsapp";
        foreach (var k in s.Ozellikler)
            k.Metin = k.Metin.Replace("onlinedavetiye.cevikpos.com/", "sahrelya.com.tr/", StringComparison.OrdinalIgnoreCase);
        YeniDemolariEkle(s);
        YeniOnizlemeleriEkle(s);
        VeriSorumlusunuDoldur(s);
    }

    /// <summary>Yeni tasarım demoları, kayıtlı vitrin kategorilerine (ada göre) bir kez eklenir; sonradan panelden çıkarılan kod geri gelmez.</summary>
    private static readonly (string Ad, string Kodlar)[][] _demoPaketleri =
    [
        [
            ("Düğün", "ornek-deco, ornek-ege, ornek-kis"),
            ("Nişan & Söz", "ornek-nisan-sampanya, ornek-nisan-kagit, ornek-soz-kurdele, ornek-soz-cini"),
            ("Kına", "ornek-kina-duvak, ornek-kina-desen"),
            ("Sünnet", "ornek-sunnet-uzay, ornek-sunnet-karinca"),
            ("Doğum Günü", "ornek-dogumgunu-neon, ornek-dogumgunu-okyanus")
        ],
        [
            ("Düğün", "ornek-plak, ornek-kitap"),
            ("Nişan & Söz", "ornek-nisan-polaroid, ornek-nisan-vitray, ornek-soz-kahve, ornek-soz-ferman"),
            ("Kına", "ornek-kina-bohca, ornek-kina-tepsi"),
            ("Sünnet", "ornek-sunnet-kale, ornek-sunnet-dino"),
            ("Doğum Günü", "ornek-dogumgunu-piksel, ornek-dogumgunu-hediye")
        ],
        [
            ("Düğün", "ornek-saat, ornek-fener, ornek-bilet"),
            ("Nişan & Söz", "ornek-nisan-origami, ornek-nisan-kafes, ornek-nisan-yildiz, ornek-soz-kilit, ornek-soz-oya"),
            ("Kına", "ornek-kina-ayna, ornek-kina-nar, ornek-kina-kandil"),
            ("Sünnet", "ornek-sunnet-cizgi, ornek-sunnet-tren"),
            ("Doğum Günü", "ornek-dogumgunu-sihir, ornek-dogumgunu-dondurma")
        ],
        [
            ("Sünnet", "ornek-sunnet-pelerin"),
            ("Doğum Günü", "ornek-dogumgunu-maske, ornek-dogumgunu-yildizkiz, ornek-dogumgunu-robot")
        ],
        [
            ("Bebek", "ornek-bebek-cinsiyet, ornek-bebek-leylek, ornek-bebek-dis, ornek-bebek-mevlit, ornek-bebek-besik"),
            ("Mezuniyet", "ornek-mezuniyet-kep, ornek-mezuniyet-diploma, ornek-mezuniyet-tahta, ornek-mezuniyet-yillik, ornek-mezuniyet-madalya"),
            ("Asker Uğurlama", "ornek-asker-bayrak, ornek-asker-kunye, ornek-asker-mektup, ornek-asker-kamuflaj, ornek-asker-davul"),
            ("Açılış & Kurumsal", "ornek-acilis-makas, ornek-acilis-tabela, ornek-acilis-kepenk, ornek-kurumsal-gala, ornek-kurumsal-lansman")
        ],
        [
            ("Düğün", "ornek-cerceve, ornek-dantel, ornek-minimal, ornek-suluboya, ornek-mermer, ornek-monogram")
        ],
        [
            ("Düğün", "ornek-saray, ornek-bagevi, ornek-dagevi"),
            ("Nişan & Söz", "ornek-teras"),
            ("Kına", "ornek-kinagecesi"),
            ("Sünnet", "ornek-alay"),
            ("Doğum Günü", "ornek-lunapark"),
            ("Bebek", "ornek-bulut")
        ],
        [
            ("Düğün", "ornek-hikaye, ornek-sinema, ornek-derinlik"),
            ("Nişan & Söz", "ornek-harita"),
            ("Kına", "ornek-nabiz"),
            ("Sünnet", "ornek-video"),
            ("Doğum Günü", "ornek-mozaik"),
            ("Bebek", "ornek-karanlikoda")
        ],
        [
            ("Düğün", "ornek-arama, ornek-yapboz"),
            ("Nişan & Söz", "ornek-mesaj, ornek-bugu"),
            ("Kına", "ornek-gungece"),
            ("Sünnet", "ornek-salla"),
            ("Doğum Günü", "ornek-ufle"),
            ("Bebek", "ornek-kazi")
        ],
        [
            ("Düğün", "ornek-calan, ornek-ucak"),
            ("Nişan & Söz", "ornek-kumsal"),
            ("Kına", "ornek-isik")
        ],
        [
            ("Düğün", "ornek-tezhip, ornek-telkari, ornek-kubbe"),
            ("Nişan & Söz", "ornek-nisan-ebru, ornek-nisan-kilim, ornek-soz-hat"),
            ("Kına", "ornek-kina-sirma, ornek-kina-yazma")
        ]
    ];

    /// <summary>Sonradan eklenen davet türleri: vitrinde kategorisi yoksa bir kez oluşturulur (panelden silinirse geri gelmez).</summary>
    private static readonly HashSet<string> _yeniKategoriler = new(StringComparer.OrdinalIgnoreCase) { "Bebek", "Mezuniyet", "Asker Uğurlama", "Açılış & Kurumsal" };

    private static void YeniDemolariEkle(SiteIcerik s)
    {
        for (var surum = s.KategoriSurumu; surum < _demoPaketleri.Length; surum++)
            foreach (var (ad, kodlar) in _demoPaketleri[surum])
            {
                var k = s.Kategoriler.FirstOrDefault(x => string.Equals(x.Ad.Trim(), ad, StringComparison.OrdinalIgnoreCase));
                if (k is null)
                {
                    if (!_yeniKategoriler.Contains(ad)) continue;
                    k = new SiteKategori { Ad = ad, Kodlar = "" };
                    s.Kategoriler.Add(k);
                }
                var mevcut = k.Kodlar.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
                foreach (var kod in kodlar.Split(", "))
                    if (!mevcut.Contains(kod, StringComparer.OrdinalIgnoreCase)) mevcut.Add(kod);
                k.Kodlar = string.Join(", ", mevcut);
            }
        s.KategoriSurumu = Math.Max(s.KategoriSurumu, _demoPaketleri.Length);
    }

    /// <summary>Hero telefonundaki tür düğmelerine yeni davet türleri bir kez eklenir (aynı link varsa atlanır).</summary>
    private static void YeniOnizlemeleriEkle(SiteIcerik s)
    {
        if (s.OnizlemeSurumu >= 1) return;
        foreach (var (ad, kod) in new[] { ("Bebek", "ornek-bebek-leylek"), ("Mezuniyet", "ornek-mezuniyet-kep"), ("Asker", "ornek-asker-bayrak"), ("Açılış", "ornek-acilis-makas") })
            if (!s.HeroOnizlemeler.Any(o => string.Equals(o.Kod.Trim('/'), kod, StringComparison.OrdinalIgnoreCase)))
                s.HeroOnizlemeler.Add(new SiteOnizleme { Ad = ad, Kod = kod });
        s.OnizlemeSurumu = 1;
    }

    /// <summary>KVKK metni sahipsiz kalmasın: boşsa varsayılan veri sorumlusu.</summary>
    private static void VeriSorumlusunuDoldur(SiteIcerik s)
    {
        if (string.IsNullOrWhiteSpace(s.VeriSorumlusu)) s.VeriSorumlusu = SiteIcerik.VarsayilanVeriSorumlusu;
    }

    /// <summary>site.json'un son değişme zamanı (site haritası için).</summary>
    public DateTime SonGuncelleme => File.Exists(Dosya) ? File.GetLastWriteTimeUtc(Dosya) : DateTime.UtcNow;

    /// <summary>
    /// Açılış fiyatlarını bir kez yazar (App_Data/fiyat-surumu.txt ile işaretlenir). Panelden fiyat girilmiş pakete
    /// ve elle değiştirilmiş alt nota dokunulmaz; sonrasında her şey Site içeriği → Paketler ve fiyat'tan düzenlenir.
    /// </summary>
    private void AcilisFiyatlariniUygula(SiteIcerik s)
    {
        var isaret = Path.Combine(yollar.Kok, "fiyat-surumu.txt");
        if (File.Exists(isaret)) return;
        try
        {
            var hepsiBos = s.Paketler.All(p => string.IsNullOrWhiteSpace(p.Fiyat));
            foreach (var p in s.Paketler.Where(p => string.IsNullOrWhiteSpace(p.Fiyat)))
            {
                switch (p.Ad.Trim())
                {
                    case "Klasik": p.Fiyat = "₺999"; if (string.IsNullOrWhiteSpace(p.FiyatNotu)) p.FiyatNotu = "KDV dahil"; break;
                    case "İmza": p.Fiyat = "₺1.499"; if (string.IsNullOrWhiteSpace(p.FiyatNotu)) p.FiyatNotu = "Açılışa özel hediyeli"; break;
                    case "Sahne" or "Premium": p.Fiyat = "₺1.599"; if (string.IsNullOrWhiteSpace(p.FiyatNotu)) p.FiyatNotu = "Tüm premium tasarımlar dahil"; break;
                }
            }
            if (hepsiBos)
            {
                s.PaketGoster = true;
                if (s.PaketNotu == new SiteIcerik().PaketNotu)
                    s.PaketNotu = "Açılış hediyesi: 31 Ocak'a kadar verilen siparişlerde QR kodlu masa kartı tasarımı ücretsiz. Fiyatlara KDV dahildir.";
            }
            File.WriteAllText(Dosya + ".tmp", JsonSerializer.Serialize(s, DavetiyeDeposu.JsonSecenekleri));
            File.Move(Dosya + ".tmp", Dosya, overwrite: true);
            File.WriteAllText(isaret, "1");
            log.LogInformation("Açılış fiyatları uygulandı.");
        }
        catch (Exception ex) { log.LogError(ex, "Açılış fiyatları uygulanamadı."); }
    }

    /// <summary>
    /// Bir kerelik: "Sahne" paketi "Premium" oldu (8 özel tasarım) ve Klasik paketin "Klasik ve Kemer tasarımları"
    /// satırı yeni klasik tasarımlarla güncellendi. Fiyata ve elle yazılmış metinlere dokunulmaz.
    /// </summary>
    private void PaketleriGuncelle(SiteIcerik s)
    {
        var isaret = Path.Combine(yollar.Kok, "paket-surumu.txt");
        if (File.Exists(isaret)) return;
        try
        {
            var degisti = false;
            foreach (var p in s.Paketler)
            {
                if (p.Ad.Trim() == "Sahne")
                {
                    p.Ad = "Premium";
                    if (p.Aciklama == "Sinematik illüstrasyonlu") p.Aciklama = "En özel 8 tasarım";
                    if (p.FiyatNotu == "Sinematik sahneler dahil") p.FiyatNotu = "8 premium tasarım";
                    if (p.Ozellikler.StartsWith("Gelin Arabası, Kapadokya, Boğaz sahneleri")) p.Ozellikler = SiteIcerik.PremiumOzellikleri;
                    degisti = true;
                }
                if (p.Ad.Trim() == "Klasik" && p.Ozellikler.Contains("Klasik ve Kemer tasarımları"))
                {
                    p.Ozellikler = p.Ozellikler.Replace("Klasik ve Kemer tasarımları", "8 klasik tasarım (Altın Çerçeve, Dantel, Mermer…)");
                    degisti = true;
                }
            }
            if (degisti)
            {
                File.WriteAllText(Dosya + ".tmp", JsonSerializer.Serialize(s, DavetiyeDeposu.JsonSecenekleri));
                File.Move(Dosya + ".tmp", Dosya, overwrite: true);
                log.LogInformation("Paketler güncellendi (Sahne → Premium, yeni klasik tasarımlar).");
            }
            File.WriteAllText(isaret, "1");
        }
        catch (Exception ex) { log.LogError(ex, "Paketler güncellenemedi."); }
    }

    // Premium tasarımlar yenilendi: eski tasarım adlarını taşıyan paket metnini bir kez günceller (yönetici değiştirdiyse dokunmaz)
    private void PremiumMetniniGuncelle(SiteIcerik s)
    {
        var isaret = Path.Combine(yollar.Kok, "paket-surumu-5.txt");
        if (File.Exists(isaret)) return;
        try
        {
            var degisti = false;
            foreach (var p in s.Paketler)
            {
                if (SiteIcerik.EskiPremiumOzellikleri.Contains(p.Ozellikler.Replace("\r\n", "\n"))) { p.Ozellikler = SiteIcerik.PremiumOzellikleri; degisti = true; }
                // Eskiyen "8 tasarım" yazıları (elle yazılmış başka metinlere dokunulmaz)
                if (p.Aciklama.Trim() == "En özel 8 tasarım") { p.Aciklama = "Her biri bambaşka bir deneyim"; degisti = true; }
                if (p.FiyatNotu.Trim() == "8 premium tasarım") { p.FiyatNotu = "Tüm premium tasarımlar dahil"; degisti = true; }
            }
            if (degisti)
            {
                File.WriteAllText(Dosya + ".tmp", JsonSerializer.Serialize(s, DavetiyeDeposu.JsonSecenekleri));
                File.Move(Dosya + ".tmp", Dosya, overwrite: true);
                log.LogInformation("Premium paket metni yeni tasarımlarla güncellendi.");
            }
            File.WriteAllText(isaret, "1");
        }
        catch (Exception ex) { log.LogError(ex, "Premium paket metni güncellenemedi."); }
    }

    /// <summary>
    /// Bir kerelik: "Online Davetiye / ÇevikPos" varsayılanları Sahrelya markasına geçer (App_Data/marka-surumu.txt).
    /// Panelden elle değiştirilmiş metinlere dokunulmaz; sonrasında her şey Site içeriği'nden düzenlenir.
    /// </summary>
    private void MarkayiGuncelle(SiteIcerik s)
    {
        var isaret = Path.Combine(yollar.Kok, "marka-surumu.txt");
        if (File.Exists(isaret)) return;
        try
        {
            if (s.SiteAdi?.Trim() == SiteVarsayilan.OncekiSiteAdi)
            {
                s.SiteAdi = SiteVarsayilan.SiteAdi;
                if (s.SiteAltAdi?.Trim() == SiteVarsayilan.OncekiSiteAltAdi) s.SiteAltAdi = SiteVarsayilan.SiteAltAdi;
            }
            if (s.AltMetin?.Trim() == SiteVarsayilan.OncekiAltMetin) s.AltMetin = SiteVarsayilan.AltMetin;
            if (s.SayfaBasligi?.Trim() == SiteVarsayilan.OncekiBaslik) s.SayfaBasligi = SiteVarsayilan.Baslik;
            File.WriteAllText(Dosya + ".tmp", JsonSerializer.Serialize(s, DavetiyeDeposu.JsonSecenekleri));
            File.Move(Dosya + ".tmp", Dosya, overwrite: true);
            var a = ayarlar.Oku().Kopya();
            if (a.MarkaAdi.Trim() == SiteVarsayilan.OncekiSiteAdi) { a.MarkaAdi = Ayarlar.VarsayilanMarka; ayarlar.Kaydet(a); }
            File.WriteAllText(isaret, "1");
            log.LogInformation("Marka Sahrelya olarak güncellendi.");
        }
        catch (Exception ex) { log.LogError(ex, "Marka güncellenemedi."); }
    }

    /// <summary>Kayıttan sonra tetiklenir (güncelleme sayfası bununla yenilenir).</summary>
    public event Action? Kaydedildi;

    public void Kaydet(SiteIcerik icerik)
    {
        VeriSorumlusunuDoldur(icerik);
        lock (_kilit)
        {
            File.WriteAllText(Dosya + ".tmp", JsonSerializer.Serialize(icerik, DavetiyeDeposu.JsonSecenekleri));
            File.Move(Dosya + ".tmp", Dosya, overwrite: true);
            _icerik = icerik;
        }
        Kaydedildi?.Invoke();
    }

    /// <summary>Metni güvenle kodlar; *yıldız içindeki* kısmı &lt;em&gt; ile vurgular.</summary>
    public static IHtmlContent Vurgula(string? metin) =>
        new HtmlString(Yildiz().Replace(WebUtility.HtmlEncode(metin ?? ""), "<em>$1</em>"));

    /// <summary>Vurgu işaretlerini kaldırılmış düz metin (sayfa başlığı vb. için).</summary>
    public static string Duz(string? metin) => (metin ?? "").Replace("*", "");

    /// <summary>Telefon numarasını wa.me biçimine çevirir: "0532 …" → "90532…".</summary>
    public static string NumaraTemizle(string? no)
    {
        var r = new string((no ?? "").Where(char.IsAsciiDigit).ToArray());
        if (r.StartsWith('0')) r = "9" + r;
        else if (r.Length == 10 && r.StartsWith('5')) r = "90" + r;
        return r;
    }

    /// <summary>Kullanıcının girdiği link yalnızca http(s), mailto, tel ya da sayfa içi (#) olabilir.</summary>
    public static string GuvenliLink(string? adres)
    {
        adres = (adres ?? "").Trim();
        if (adres.StartsWith('#') || adres.StartsWith('/') && !adres.StartsWith("//")) return adres;
        return Uri.TryCreate(adres, UriKind.Absolute, out var u) && u.Scheme is "http" or "https" or "mailto" or "tel" ? adres : "#";
    }

    [GeneratedRegex(@"\*([^*\n]+)\*")]
    private static partial Regex Yildiz();
}

using System.Globalization;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using DavetiyeWeb.Models;
using Microsoft.AspNetCore.Html;

namespace DavetiyeWeb.Services;

/// <summary>Sayfa şablonlarında kullanılan küçük yardımcılar.</summary>
public static partial class Gorunum
{
    public static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");

    /// <summary>Türkiye saati (UTC+3, yaz saati uygulaması yok). Sunucu UTC'de çalışsa da doğru saat.</summary>
    public static DateTime TurkiyeSaati() => DateTime.UtcNow.AddHours(3);

    /// <summary>"Cumartesi, 14 Haziran 2027"</summary>
    public static string UzunTarih(DateTime t) => t.ToString("dddd, d MMMM yyyy", Tr);
    public static string KisaTarih(DateTime t) => t.ToString("d MMMM yyyy", Tr);
    /// <summary>Tutar: 1500 → "₺1.500", 1500,5 → "₺1.500,50".</summary>
    public static string Tl(decimal t) => "₺" + t.ToString(t == Math.Floor(t) ? "N0" : "N2", Tr);
    public static string Saat(DateTime t) => t.ToString("HH:mm", Tr);

    /// <summary>Geri sayım için saat dilimli ISO tarih: 2027-06-14T19:00:00+03:00</summary>
    public static string IsoTarih(DateTime t) => t.ToString("yyyy-MM-dd'T'HH:mm:ss", CultureInfo.InvariantCulture) + "+03:00";

    public static string HaritaAdresi(Davetiye d)
    {
        if (GecerliAdres(d.HaritaBaglantisi)) return d.HaritaBaglantisi;
        var sorgu = string.Join(", ", new[] { d.MekanAdi, d.Adres }.Where(s => !string.IsNullOrWhiteSpace(s)));
        return sorgu.Length == 0 ? "" : "https://www.google.com/maps/search/?api=1&query=" + Uri.EscapeDataString(sorgu);
    }

    /// <summary>Sayfaya gömülü küçük harita (API anahtarı gerektirmez).</summary>
    public static string GomuluHarita(Davetiye d)
    {
        var sorgu = string.Join(", ", new[] { d.MekanAdi, d.Adres }.Where(s => !string.IsNullOrWhiteSpace(s)));
        return sorgu.Length == 0 ? "" : "https://maps.google.com/maps?q=" + Uri.EscapeDataString(sorgu) + "&z=15&output=embed";
    }

    public static string GoogleTakvim(Davetiye d, string sayfaAdresi)
    {
        var bas = d.Tarih.AddHours(-3);
        var bit = bas.AddHours(4);
        string F(DateTime t) => t.ToString("yyyyMMdd'T'HHmmss'Z'", CultureInfo.InvariantCulture);
        return "https://calendar.google.com/calendar/render?action=TEMPLATE"
               + "&text=" + Uri.EscapeDataString($"{d.Isimler} · {Turler.Ad(d.Tur)}")
               + "&dates=" + F(bas) + "/" + F(bit)
               + "&location=" + Uri.EscapeDataString(string.Join(", ", new[] { d.MekanAdi, d.Adres }.Where(s => !string.IsNullOrWhiteSpace(s))))
               + "&details=" + Uri.EscapeDataString("Davetiye: " + sayfaAdresi);
    }

    /// <summary>Ek etkinliğin (kına, nikâh…) yol tarifi bağlantısı.</summary>
    public static string EkHaritaAdresi(Davetiye d)
    {
        if (GecerliAdres(d.EkEtkinlikHarita)) return d.EkEtkinlikHarita;
        var sorgu = string.Join(", ", new[] { d.EkEtkinlikMekan, d.EkEtkinlikAdres }.Where(s => !string.IsNullOrWhiteSpace(s)));
        return sorgu.Length == 0 ? "" : "https://www.google.com/maps/search/?api=1&query=" + Uri.EscapeDataString(sorgu);
    }

    public static string EkGoogleTakvim(Davetiye d, string sayfaAdresi)
    {
        if (d.EkEtkinlikTarih is not { } t) return "";
        var bas = t.AddHours(-3);
        var bit = bas.AddHours(4);
        string F(DateTime x) => x.ToString("yyyyMMdd'T'HHmmss'Z'", CultureInfo.InvariantCulture);
        return "https://calendar.google.com/calendar/render?action=TEMPLATE"
               + "&text=" + Uri.EscapeDataString($"{d.Isimler} · {d.EkEtkinlikBaslik}")
               + "&dates=" + F(bas) + "/" + F(bit)
               + "&location=" + Uri.EscapeDataString(string.Join(", ", new[] { d.EkEtkinlikMekan, d.EkEtkinlikAdres }.Where(s => !string.IsNullOrWhiteSpace(s))))
               + "&details=" + Uri.EscapeDataString("Davetiye: " + sayfaAdresi);
    }

    /// <summary>"Eski = Yeni" satırlarını sayfadaki yazı değiştiriciye verilecek çiftlere çevirir.</summary>
    public static List<string[]> YaziCiftleri(string? metin)
    {
        var l = new List<string[]>();
        if (string.IsNullOrWhiteSpace(metin)) return l;
        foreach (var satir in metin.Replace("\r", "").Split('\n'))
        {
            var i = satir.IndexOf('=');
            if (i <= 0) continue;
            var eski = satir[..i].Trim();
            var yeni = satir[(i + 1)..].Trim();
            if (eski.Length > 0 && eski != yeni && l.Count < 60) l.Add([eski, yeni]);
        }
        return l;
    }

    /// <summary>Çok satırlı metni paragraflara böler, HTML olarak kodlar.</summary>
    public static IHtmlContent Paragraflar(string? metin)
    {
        if (string.IsNullOrWhiteSpace(metin)) return HtmlString.Empty;
        var sb = new StringBuilder();
        foreach (var p in metin.Replace("\r", "").Split("\n\n", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            sb.Append("<p>").Append(WebUtility.HtmlEncode(p).Replace("\n", "<br>")).Append("</p>");
        return new HtmlString(sb.ToString());
    }

    /// <summary>"0532 123 45 67" → "905321234567". Geçersizse null.</summary>
    public static string? UluslararasiNumara(string? numara)
    {
        var rakam = Regex.Replace(numara ?? "", @"\D", "");
        if (rakam.StartsWith("00")) rakam = rakam[2..];
        if (rakam.Length == 11 && rakam.StartsWith('0')) rakam = "90" + rakam[1..];
        else if (rakam.Length == 10 && rakam.StartsWith('5')) rakam = "90" + rakam;
        return rakam.Length is >= 10 and <= 15 ? rakam : null;
    }

    public static bool GecerliAdres(string? adres) =>
        Uri.TryCreate(adres, UriKind.Absolute, out var u) && (u.Scheme == Uri.UriSchemeHttps || u.Scheme == Uri.UriSchemeHttp);

    private static string IbanSade(string? iban) =>
        new string((iban ?? "").Where(char.IsLetterOrDigit).ToArray()).ToUpperInvariant();

    /// <summary>TR IBAN: 26 karakter ve mod-97 denetim basamağı doğru.</summary>
    public static bool GecerliIban(string? iban)
    {
        var s = IbanSade(iban);
        if (s.Length != 26 || !s.StartsWith("TR") || !s[2..].All(char.IsDigit)) return false;
        var dizi = s[4..] + s[..4];
        var kalan = 0;
        foreach (var c in dizi)
        {
            var deger = char.IsDigit(c) ? (c - '0').ToString() : (c - 'A' + 10).ToString();
            foreach (var r in deger) kalan = (kalan * 10 + (r - '0')) % 97;
        }
        return kalan == 1;
    }

    /// <summary>"TR12 3456 ..." biçiminde dörder gruplar.</summary>
    public static string IbanBicimle(string? iban)
    {
        var s = IbanSade(iban);
        return string.Join(' ', Enumerable.Range(0, (s.Length + 3) / 4).Select(i => s.Substring(i * 4, Math.Min(4, s.Length - i * 4))));
    }

    /// <summary>Yalnızca sitenin kendi yüklediği dosyalara izin verir.</summary>
    public static bool GuvenliYol(string? yol) =>
        !string.IsNullOrEmpty(yol) && !yol.Contains("..") &&
        (yol.StartsWith(DosyaYukleyici.WebYolu, StringComparison.Ordinal) || MuzikKutuphanesi.KutuphaneYolu(yol) || HazirDosya().IsMatch(yol));

    /// <summary>Uygulamayla gelen demo fotoğrafları ve hazır müzikler.</summary>
    [System.Text.RegularExpressions.GeneratedRegex(@"^/(demo/[a-z0-9-]+\.(jpg|mp4)|muzik/[a-z0-9-]+\.mp3)$")]
    private static partial System.Text.RegularExpressions.Regex HazirDosya();

    /// <summary>Türkçe karakterleri dönüştürüp kısa kod üretir: "Ayşe & Mehmet" → "ayse-mehmet".</summary>
    public static string KisaKod(string? metin)
    {
        var s = (metin ?? "").Trim()
            .Replace('İ', 'i').Replace('I', 'i').Replace('ı', 'i')
            .Replace('Ş', 's').Replace('ş', 's').Replace('Ğ', 'g').Replace('ğ', 'g')
            .Replace('Ü', 'u').Replace('ü', 'u').Replace('Ö', 'o').Replace('ö', 'o')
            .Replace('Ç', 'c').Replace('ç', 'c')
            .ToLowerInvariant();
        s = Regex.Replace(s, "[^a-z0-9]+", "-").Trim('-');
        return s.Length > 50 ? s[..50].Trim('-') : s;
    }

    public static bool GecerliKod(string? kod) => kod is not null && KodDeseni().IsMatch(kod);

    /// <summary>Zamanlamaya dayanıklı karşılaştırma (gizli bağlantı anahtarı için).</summary>
    public static bool EsitMi(string? a, string? b) =>
        a is not null && b is not null &&
        CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(a), Encoding.UTF8.GetBytes(b));

    public static string Ip(HttpContext http) => http.Connection.RemoteIpAddress?.ToString() ?? "bilinmiyor";

    [GeneratedRegex("^[a-z0-9](?:[a-z0-9-]{1,58}[a-z0-9])$")]
    private static partial Regex KodDeseni();
}

/// <summary>Excel'de Türkçe karakterleri doğru açılan, noktalı virgüllü CSV.</summary>
public static class Csv
{
    public static byte[] YanitListesi(IEnumerable<Yanit> yanitlar)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Ad Soyad;Durum;Kişi;Telefon;Not;Yanıt tarihi");
        foreach (var y in yanitlar)
        {
            sb.AppendLine(string.Join(';',
                Hucre(y.Ad), y.Geliyor ? "Katılacak" : "Katılamayacak", y.Geliyor ? y.Kisi.ToString() : "0",
                Hucre(y.Telefon), Hucre(y.Not), y.Tarih.ToString("dd.MM.yyyy HH:mm", Gorunum.Tr)));
        }
        return [.. Encoding.UTF8.GetPreamble(), .. Encoding.UTF8.GetBytes(sb.ToString())];
    }

    private static string Hucre(string? s)
    {
        s = (s ?? "").Replace("\r", " ").Replace("\n", " ");
        // Excel formül enjeksiyonunu önle: =, +, -, @ ile başlayan hücre metin sayılsın
        if (s.Length > 0 && "=+-@".Contains(s[0])) s = "'" + s;
        return "\"" + s.Replace("\"", "\"\"") + "\"";
    }
}

/// <summary>Takvim uygulamaları için .ics dosyası.</summary>
public static class Takvim
{
    public static string Ics(Davetiye d, string sayfaAdresi)
    {
        var bas = d.Tarih.AddHours(-3);
        string F(DateTime t) => t.ToString("yyyyMMdd'T'HHmmss'Z'", CultureInfo.InvariantCulture);
        static string K(string s) => s.Replace("\\", "\\\\").Replace(";", "\\;").Replace(",", "\\,").Replace("\r", "").Replace("\n", "\\n");
        var konum = string.Join(", ", new[] { d.MekanAdi, d.Adres }.Where(s => !string.IsNullOrWhiteSpace(s)));
        return string.Join("\r\n",
            "BEGIN:VCALENDAR", "VERSION:2.0", "PRODID:-//CevikPos//Davetiye//TR", "CALSCALE:GREGORIAN", "METHOD:PUBLISH",
            "BEGIN:VEVENT",
            $"UID:{d.Id}@davetiye.cevikpos.com",
            $"DTSTAMP:{F(DateTime.UtcNow)}",
            $"DTSTART:{F(bas)}",
            $"DTEND:{F(bas.AddHours(4))}",
            $"SUMMARY:{K($"{d.Isimler} · {Turler.Ad(d.Tur)}")}",
            $"LOCATION:{K(konum)}",
            $"DESCRIPTION:{K("Davetiye: " + sayfaAdresi)}",
            $"URL:{sayfaAdresi}",
            "BEGIN:VALARM", "TRIGGER:-P1D", "ACTION:DISPLAY", "DESCRIPTION:Yarın davetimiz var", "END:VALARM",
            "END:VEVENT", "END:VCALENDAR", "");
    }
}

/// <summary>İlk açılışta oluşturulan örnek davetiye (satış demosu olarak da kullanılır).</summary>
/// <summary>
/// Satış demoları (/ornek, /ornek-kemer, /ornek-klasik). Süreleri dolmaz, tarihleri kendiliğinden ileri alınır.
/// <see cref="Surum"/> artırılınca sunucudaki demolar bir kez yeni içerikle güncellenir.
/// </summary>
public static class OrnekDavetiye
{
    public const int Surum = 20;

    /// <summary>Artık sunulmayan tasarımların demo kodları; sürüm güncellemesinde silinir.</summary>
    public static readonly string[] Kaldirilanlar = ["ornek-saray", "ornek-bagevi", "ornek-dagevi", "ornek-teras", "ornek-kinagecesi", "ornek-alay", "ornek-lunapark", "ornek-bulut"];

    public static IReadOnlyList<Davetiye> Liste()
    {
        var tarih = Gorunum.TurkiyeSaati().Date.AddDays(120);
        while (tarih.DayOfWeek != DayOfWeek.Saturday) tarih = tarih.AddDays(1);
        var galeri = Enumerable.Range(1, 10).Select(i => $"/demo/g{i}.jpg").ToList();
        Davetiye Temel(string kod, string stil, string tema, string isim1, string isim2) => new()
        {
            Kod = kod, Yayinda = true, Demo = true, Tur = "dugun", Stil = stil, Tema = tema,
            UstBaslik = "Evleniyoruz", Isim1 = isim1, Isim2 = isim2,
            DavetMetni = "Hayatımızın en güzel gününde, sevgimizi ve mutluluğumuzu en değerli insanlarla paylaşmak istiyoruz.\n\nBu özel günde sizleri de aramızda görmekten onur duyarız.",
            AileMetni = "Ayşe & Mehmet Yılmaz\nZeynep & Ali Demir",
            KapanisMetni = "Sevginizle bu günü daha da anlamlı kılacağınız için şimdiden teşekkür ederiz.",
            Tarih = tarih.AddHours(19),
            MekanAdi = "Boğaziçi Davet Salonu",
            Adres = "Bebek Mahallesi, Cevdet Paşa Caddesi, Beşiktaş / İstanbul",
            Program =
            [
                new() { Saat = "19:00", Baslik = "Karşılama kokteyli" },
                new() { Saat = "20:00", Baslik = "Nikâh töreni" },
                new() { Saat = "20:45", Baslik = "Akşam yemeği" },
                new() { Saat = "22:00", Baslik = "Pasta kesimi ve ilk dans" },
                new() { Saat = "22:30", Baslik = "Eğlence" }
            ],
            KapakYolu = "/demo/kapak.jpg",
            Galeri = galeri,
            MuzikYolu = "/muzik/muzik-kutusu.mp3",
            HediyeMetni = "Varlığınız bizim için en değerli hediyedir. Dilerseniz aşağıdaki hesaba gönderebilirsiniz.",
            Iban = "TR10 9999 9000 0000 0000 0000 00",
            IbanSahibi = "Örnek hesap (demo)",
            AlbumAcik = true,
            LcvAcik = true,
            AzamiKisi = 5,
            LcvNotu = "Lütfen katılım durumunuzu düğünden bir hafta önce bildirin.",
            MusteriNotu = "Satış demosu: müşterilere gösterilebilir. Süresi dolmaz."
        };
        var kemer = Temel("ornek-kemer", "kemer", "gul", "Melisa", "Kerem");
        kemer.KapakYolu = "/demo/kemer-kapak.jpg";
        kemer.MuzikYolu = "/muzik/romantik-piyano.mp3";
        kemer.Galeri = galeri.Take(6).ToList();
        var klasik = Temel("ornek-klasik", "klasik", "altin", "Zeynep", "Emre");
        klasik.KapakYolu = "/demo/s-klasik.jpg";
        klasik.Galeri = galeri.Skip(4).Take(6).ToList();

        // ---------- Klasik paket: hediye/IBAN ve anı albümü İmza paketinde ----------
        Davetiye KlasikDemo(string kod, string stil, string tema, string isim1, string isim2, string kapakYolu, List<string> g)
        {
            var x = Temel(kod, stil, tema, isim1, isim2);
            x.KapakYolu = kapakYolu; x.Galeri = g;
            x.HediyeMetni = ""; x.Iban = ""; x.IbanSahibi = ""; x.AlbumAcik = false;
            return x;
        }
        foreach (var x in new[] { kemer, klasik }) { x.HediyeMetni = ""; x.Iban = ""; x.IbanSahibi = ""; x.AlbumAcik = false; }
        var kCerceve = KlasikDemo("ornek-cerceve", "cerceve", "altin", "Ayşe", "Kerem", "/demo/g9.jpg", [.. galeri.Take(5)]);
        var kDantel = KlasikDemo("ornek-dantel", "dantel", "gul", "Damla", "Onur", "/demo/g4.jpg", [.. galeri.Skip(2).Take(5)]);
        var kMinimal = KlasikDemo("ornek-minimal", "minimal", "zeytin", "Ada", "Cem", "/demo/g2.jpg", [.. galeri.Skip(5).Take(5)]);
        kMinimal.UstBaslik = "Evleniyoruz";
        var kSuluboya = KlasikDemo("ornek-suluboya", "suluboya", "lavanta", "Melis", "Tolga", "/demo/g12.jpg", [.. galeri.Skip(1).Take(5)]);
        kSuluboya.MekanAdi = "Bahçe Davet Evi"; kSuluboya.Adres = "Zekeriyaköy, Sarıyer / İstanbul";
        var kMermer = KlasikDemo("ornek-mermer", "mermer", "altin", "Buse", "Emir", "/demo/g7.jpg", [.. galeri.Skip(3).Take(5)]);
        var kMonogram = KlasikDemo("ornek-monogram", "monogram", "gece", "Sena", "Arda", "/demo/g15.jpg", [.. galeri.Skip(4).Take(5)]);

        List<string> G(params int[] n) => n.Select(i => $"/demo/g{i}.jpg").ToList();
        var gece = Temel("ornek-gece", "gece", "gece", "Defne", "Arda");
        gece.KapakYolu = "/demo/gece-kapak.jpg"; gece.Galeri = G(19, 18, 2, 15, 9, 6); gece.MuzikYolu = "/muzik/kanon.mp3";
        gece.UstBaslik = "Yıldızların altında evleniyoruz";

        var botanik = Temel("ornek-botanik", "botanik", "zeytin", "Ece", "Bora");
        botanik.KapakYolu = "/demo/botanik-kapak.jpg"; botanik.Galeri = G(11, 12, 13, 1, 17, 3); botanik.MuzikYolu = "/muzik/romantik-piyano.mp3";
        botanik.MekanAdi = "Lavanta Bahçe Evi"; botanik.Adres = "Çamlık Yolu No:12, Urla / İzmir";

        var editoryal = Temel("ornek-editoryal", "editoryal", "altin", "Lara", "Deniz");
        editoryal.KapakYolu = "/demo/editoryal-kapak.jpg"; editoryal.Galeri = G(2, 5, 7, 4, 16, 10); editoryal.MuzikYolu = "/muzik/romantik-piyano.mp3";
        editoryal.UstBaslik = "Save the date"; editoryal.MekanAdi = "Galata Loft"; editoryal.Adres = "Kemankeş Mahallesi, Karaköy / İstanbul";

        var kina = Temel("ornek-kina", "lale", "bordo", "Aslı", "Mert");
        kina.Tur = "kina"; kina.UstBaslik = "Kına Gecemize Davetlisiniz"; kina.KapakYolu = "/demo/kina-kapak.jpg"; kina.Galeri = G(14, 15, 16, 13, 8);
        kina.MuzikYolu = "/muzik/kina-gecesi.mp3"; kina.MekanAdi = "Konak Bahçesi"; kina.Adres = "Kuzguncuk Mahallesi, Üsküdar / İstanbul";
        kina.DavetMetni = "Gelinimizin baba ocağından uğurlandığı bu anlamlı gecede, kına yakıp türküler söyleyeceğiz.\n\nBu güzel geceyi sizinle paylaşmaktan mutluluk duyarız.";
        kina.Program =
        [
            new() { Saat = "19:30", Baslik = "Karşılama ve ikram" },
            new() { Saat = "20:30", Baslik = "Gelin alayı" },
            new() { Saat = "21:00", Baslik = "Kına yakma töreni" },
            new() { Saat = "22:00", Baslik = "Eğlence ve müzik" }
        ];

        var mektup = Temel("ornek-mektup", "mektup", "altin", "Selin", "Kaan");
        mektup.KapakYolu = "/demo/mektup-kapak.jpg"; mektup.Galeri = G(17, 1, 19, 9, 12); mektup.MuzikYolu = "/muzik/muzik-kutusu.mp3";
        mektup.UstBaslik = "Bir mektup var size";

        var masal = Temel("ornek-masal", "masal", "altin", "Ali Efe", "");
        masal.Tur = "sunnet"; masal.UstBaslik = "Sünnet Düğünüme Davetlisiniz"; masal.KapakYolu = null; masal.Galeri = []; masal.MuzikYolu = "/muzik/neseli-kutlama.mp3";
        masal.DavetMetni = "Artık kocaman bir delikanlı oluyorum! Bu mutlu günümde sizi de yanımda görmek istiyorum.\n\nGelin, birlikte eğlenelim!";
        masal.AileMetni = "Annesi & Babası\nGül & Murat Kaya";
        masal.MekanAdi = "Masal Bahçesi Davet Salonu"; masal.Adres = "Bağdat Caddesi No:240, Kadıköy / İstanbul";
        masal.HediyeMetni = ""; masal.Iban = ""; masal.IbanSahibi = "";
        masal.Program =
        [
            new() { Saat = "14:00", Baslik = "Karşılama ve ikram" },
            new() { Saat = "15:00", Baslik = "Sünnet töreni" },
            new() { Saat = "16:00", Baslik = "Pasta ve hediyeler" },
            new() { Saat = "16:30", Baslik = "Eğlence ve müzik" }
        ];
        masal.Tarih = tarih.AddDays(1).AddHours(14);
        masal.LcvNotu = "Lütfen kaç kişi geleceğinizi bildirin; çocuklar için ayrı oyun alanı olacak.";

        var araba = Temel("ornek-araba", "araba", "altin", "Gizem", "Kaan");
        araba.KapakYolu = "/demo/araba-kapak.jpg"; araba.Galeri = G(1, 3, 7, 9, 10, 5); araba.MuzikYolu = "/muzik/kanon.mp3";
        araba.MekanAdi = "Kalkan Sahil Davet Bahçesi"; araba.Adres = "Kalkan Mahallesi, Kaş / Antalya";

        var kapadokya = Temel("ornek-kapadokya", "balon", "altin", "Nil", "Efe");
        kapadokya.KapakYolu = "/demo/kapadokya-kapak.jpg"; kapadokya.Galeri = G(12, 11, 13, 17, 19); kapadokya.MuzikYolu = "/muzik/muzik-kutusu.mp3";
        kapadokya.UstBaslik = "Gökyüzünde bir masal başlıyor"; kapadokya.MekanAdi = "Peribacası Kaya Otel"; kapadokya.Adres = "Uçhisar, Nevşehir";

        var bogaz = Temel("ornek-bogaz", "bogaz", "gece", "Ceren", "Ozan");
        bogaz.KapakYolu = "/demo/bogaz-kapak.jpg"; bogaz.Galeri = G(18, 2, 15, 6, 16); bogaz.MuzikYolu = "/muzik/romantik-piyano.mp3";
        bogaz.UstBaslik = "Boğaz'da bir ömür"; bogaz.MekanAdi = "Kuruçeşme Yalı"; bogaz.Adres = "Kuruçeşme Caddesi, Beşiktaş / İstanbul";

        // ---------- Nişan & Söz ----------
        var nisan = Temel("ornek-nisan", "yuzuk", "gul", "İrem", "Burak");
        nisan.Tur = "nisan"; nisan.UstBaslik = "Nişanlanıyoruz"; nisan.KapakYolu = "/demo/g16.jpg"; nisan.Galeri = G(17, 10, 4, 19, 15);
        nisan.MuzikYolu = "/muzik/romantik-piyano.mp3"; nisan.MekanAdi = "Rose Garden Davet Evi"; nisan.Adres = "Florya Caddesi No:18, Bakırköy / İstanbul";
        nisan.DavetMetni = "Ailelerimizin izni ve sevgisiyle, birlikte bir ömre ilk adımı atıyoruz.\n\nYüzüklerimizin takılacağı bu güzel akşamda sizleri de aramızda görmek isteriz.";
        nisan.Program =
        [
            new() { Saat = "19:00", Baslik = "Karşılama" },
            new() { Saat = "19:45", Baslik = "Yüzük töreni" },
            new() { Saat = "20:15", Baslik = "Akşam yemeği" },
            new() { Saat = "21:30", Baslik = "Pasta ve müzik" }
        ];
        nisan.HediyeMetni = ""; nisan.Iban = ""; nisan.IbanSahibi = "";
        nisan.LcvNotu = "Lütfen katılım durumunuzu nişandan bir hafta önce bildirin.";

        var nisanBotanik = Temel("ornek-nisan-botanik", "botanik", "zeytin", "Duru", "Kerem");
        nisanBotanik.Tur = "nisan"; nisanBotanik.UstBaslik = "Nişanımıza Davetlisiniz"; nisanBotanik.KapakYolu = "/demo/g4.jpg"; nisanBotanik.Galeri = G(11, 13, 9, 16);
        nisanBotanik.MuzikYolu = "/muzik/muzik-kutusu.mp3"; nisanBotanik.MekanAdi = "Zeytinlik Bahçe"; nisanBotanik.Adres = "Sığacık Mahallesi, Seferihisar / İzmir";
        nisanBotanik.DavetMetni = nisan.DavetMetni; nisanBotanik.Program = nisan.Program; nisanBotanik.HediyeMetni = ""; nisanBotanik.Iban = ""; nisanBotanik.IbanSahibi = "";

        var soz = Temel("ornek-soz", "mektup", "altin", "Beren", "Yiğit");
        soz.Tur = "soz"; soz.UstBaslik = "Söz kesiyoruz"; soz.KapakYolu = "/demo/g19.jpg"; soz.Galeri = G(4, 16, 17); soz.MuzikYolu = "/muzik/muzik-kutusu.mp3";
        soz.MekanAdi = "Kız evi"; soz.Adres = "Moda Caddesi No:41, Kadıköy / İstanbul";
        soz.DavetMetni = "Büyüklerimizin hayır duasıyla söz kesiyor, ilk adımımızı atıyoruz.\n\nBu samimi akşamda sevdiklerimizi yanımızda görmek isteriz.";
        soz.Program = [new() { Saat = "19:30", Baslik = "Karşılama ve çay" }, new() { Saat = "20:00", Baslik = "Söz yüzükleri" }, new() { Saat = "20:30", Baslik = "Tatlı ikramı" }];
        soz.HediyeMetni = ""; soz.Iban = ""; soz.IbanSahibi = ""; soz.AlbumAcik = false;

        // ---------- Kına ----------
        var kinaSin = Temel("ornek-kina-sinematik", "sinematik", "bordo", "Büşra", "Onur");
        kinaSin.Tur = "kina"; kinaSin.UstBaslik = "Kınamıza Davetlisiniz"; kinaSin.KapakYolu = "/demo/g14.jpg"; kinaSin.Galeri = G(15, 13, 16, 9);
        kinaSin.MuzikYolu = "/muzik/kina-gecesi.mp3"; kinaSin.MekanAdi = kina.MekanAdi; kinaSin.Adres = kina.Adres; kinaSin.DavetMetni = kina.DavetMetni; kinaSin.Program = kina.Program;

        // ---------- Sünnet ----------
        var sunnet = Temel("ornek-sunnet", "sehzade", "altin", "Yusuf Emir", "");
        sunnet.Tur = "sunnet"; sunnet.UstBaslik = "Sünnet Düğünüme Davetlisiniz"; sunnet.KapakYolu = null; sunnet.Galeri = []; sunnet.MuzikYolu = "/muzik/neseli-kutlama.mp3";
        sunnet.DavetMetni = "Şehzademizin erkekliğe ilk adımını attığı bu mutlu günde, sevincimizi sizlerle paylaşmak istiyoruz.\n\nGelin, bu güzel günü birlikte taçlandıralım.";
        sunnet.AileMetni = "Annesi & Babası\nHatice & Ahmet Arslan";
        sunnet.MekanAdi = "Saray Bahçesi Davet Salonu"; sunnet.Adres = "Eyüpsultan Mahallesi, Eyüpsultan / İstanbul";
        sunnet.Program =
        [
            new() { Saat = "13:00", Baslik = "Mevlid-i Şerif" },
            new() { Saat = "14:00", Baslik = "Şehzade alayı" },
            new() { Saat = "15:00", Baslik = "Yemek ikramı" },
            new() { Saat = "16:00", Baslik = "Eğlence, sihirbaz ve müzik" }
        ];
        sunnet.Tarih = tarih.AddDays(1).AddHours(13);
        sunnet.HediyeMetni = "Varlığınız şehzademiz için en güzel hediyedir. Dilerseniz aşağıdaki hesaba altın takabilirsiniz.";
        sunnet.LcvNotu = "Lütfen kaç kişi geleceğinizi bildirin.";
        masal.UstBaslik = "Sünnet Düğünüme Gelir misin?";

        // ---------- Doğum günü ----------
        var parti = Temel("ornek-dogumgunu", "parti", "altin", "Deniz", "");
        parti.Tur = "dogumgunu"; parti.UstBaslik = "7 Yaşıma Giriyorum!"; parti.KapakYolu = null; parti.Galeri = []; parti.MuzikYolu = "/muzik/neseli-kutlama.mp3";
        parti.DavetMetni = "Pastam hazır, balonlar şişti, mumlar yanmayı bekliyor!\n\nDoğum günü partimde seni de görmek istiyorum. Gel, birlikte eğlenelim!";
        parti.AileMetni = "";
        parti.MekanAdi = "Oyun Dünyası Parti Evi"; parti.Adres = "Atatürk Bulvarı No:12, Ataşehir / İstanbul";
        parti.Program = [new() { Saat = "14:00", Baslik = "Hoş geldin!" }, new() { Saat = "14:30", Baslik = "Oyunlar ve animasyon" }, new() { Saat = "15:30", Baslik = "Pasta ve mumlar" }, new() { Saat = "16:00", Baslik = "Hediye açılışı" }];
        parti.Tarih = tarih.AddDays(-5).AddHours(14);
        parti.HediyeMetni = ""; parti.Iban = ""; parti.IbanSahibi = ""; parti.AzamiKisi = 4;
        parti.KapanisMetni = "Seni partimde görmek beni çok mutlu edecek!";
        parti.LcvNotu = "Lütfen kaç kişi geleceğinizi bildirin; anne-babalar da davetli.";

        var dogumMasal = Temel("ornek-dogumgunu-masal", "masal", "altin", "Ela", "");
        dogumMasal.Tur = "dogumgunu"; dogumMasal.UstBaslik = "Prensesin 5. Doğum Günü"; dogumMasal.KapakYolu = null; dogumMasal.Galeri = []; dogumMasal.MuzikYolu = "/muzik/neseli-kutlama.mp3";
        dogumMasal.DavetMetni = "Masal gibi bir gün için geri sayım başladı!\n\nDoğum günümde balonlar, pasta ve bolca kahkaha olacak. Seni de bekliyorum!";
        dogumMasal.AileMetni = ""; dogumMasal.MekanAdi = "Peri Bahçesi"; dogumMasal.Adres = "Caddebostan Sahil Parkı, Kadıköy / İstanbul";
        dogumMasal.Program = parti.Program; dogumMasal.Tarih = tarih.AddDays(-12).AddHours(15); dogumMasal.HediyeMetni = ""; dogumMasal.Iban = ""; dogumMasal.IbanSahibi = "";
        dogumMasal.KapanisMetni = parti.KapanisMetni; dogumMasal.LcvNotu = parti.LcvNotu;

        var otuz = Temel("ornek-30-yas", "editoryal", "altin", "Selin", "");
        otuz.Tur = "dogumgunu"; otuz.UstBaslik = "Otuz yaşıma giriyorum"; otuz.KapakYolu = "/demo/dogum-kapak.jpg";
        otuz.Galeri = ["/demo/dogum-g1.jpg", "/demo/dogum-g2.jpg", "/demo/dogum-g3.jpg", "/demo/dogum-g4.jpg"];
        otuz.MuzikYolu = "/muzik/neseli-kutlama.mp3";
        otuz.DavetMetni = "Otuz yılın şerefine kadeh kaldırıyoruz.\n\nMüzik, kokteyl ve en sevdiğim insanlarla dolu bir gece için seni de aramda görmek isterim.";
        otuz.AileMetni = ""; otuz.MekanAdi = "Rooftop 34"; otuz.Adres = "Asmalımescit Mahallesi, Beyoğlu / İstanbul";
        otuz.Program = [new() { Saat = "21:00", Baslik = "Kokteyl" }, new() { Saat = "22:00", Baslik = "DJ performansı" }, new() { Saat = "00:00", Baslik = "Pasta ve kutlama" }];
        otuz.Tarih = tarih.AddDays(-20).AddHours(21);
        otuz.HediyeMetni = ""; otuz.Iban = ""; otuz.IbanSahibi = "";
        otuz.KapanisMetni = "Dress code: Black & Gold. Görüşmek üzere!";
        otuz.LcvNotu = "Lütfen geleceğini birkaç gün önceden haber ver.";

        // ---------- Ek koleksiyon ----------
        var deco = Temel("ornek-deco", "deco", "altin", "Leyla", "Mert");
        deco.KapakYolu = "/demo/g1.jpg"; deco.Galeri = G(2, 7, 18, 6, 15); deco.MuzikYolu = "/muzik/romantik-piyano.mp3";
        deco.UstBaslik = "The Wedding Of"; deco.MekanAdi = "Pera Palace Balo Salonu"; deco.Adres = "Meşrutiyet Caddesi No:52, Beyoğlu / İstanbul";

        var ege = Temel("ornek-ege", "ege", "altin", "Derin", "Umut");
        ege.KapakYolu = "/demo/s-ege.jpg"; ege.Galeri = G(3, 6, 12, 9, 5); ege.MuzikYolu = "/muzik/muzik-kutusu.mp3";
        ege.UstBaslik = "Denize karşı evleniyoruz"; ege.MekanAdi = "Alaçatı Taş Ev Bahçesi"; ege.Adres = "Hacımemiş Mahallesi, Alaçatı, Çeşme / İzmir";

        var kis = Temel("ornek-kis", "kis", "altin", "Ada", "Emir");
        kis.KapakYolu = "/demo/s-bohca.jpg"; kis.Galeri = G(2, 4, 18, 17); kis.MuzikYolu = "/muzik/muzik-kutusu.mp3";
        kis.UstBaslik = "Bir kış masalı"; kis.MekanAdi = "Uludağ Dağ Evi"; kis.Adres = "Oteller Bölgesi, Uludağ, Bursa";

        var sampanya = Temel("ornek-nisan-sampanya", "sampanya", "gul", "Melis", "Arda");
        sampanya.Tur = "nisan"; sampanya.UstBaslik = "Nişanlanıyoruz"; sampanya.KapakYolu = "/demo/s-sampanya.jpg"; sampanya.Galeri = G(10, 17, 15, 4);
        sampanya.MuzikYolu = "/muzik/romantik-piyano.mp3"; sampanya.MekanAdi = "The Terrace Nişantaşı"; sampanya.Adres = "Abdi İpekçi Caddesi, Şişli / İstanbul";
        sampanya.DavetMetni = nisan.DavetMetni; sampanya.Program = nisan.Program; sampanya.HediyeMetni = ""; sampanya.Iban = ""; sampanya.IbanSahibi = ""; sampanya.LcvNotu = nisan.LcvNotu;

        var kagit = Temel("ornek-nisan-kagit", "kagit", "gul", "Su", "Kaan");
        kagit.Tur = "nisan"; kagit.UstBaslik = "Biz nişanlanıyoruz!"; kagit.KapakYolu = "/demo/s-kagit.jpg"; kagit.Galeri = G(11, 13, 16, 9);
        kagit.MuzikYolu = "/muzik/muzik-kutusu.mp3"; kagit.MekanAdi = "Bahçe Kafe Moda"; kagit.Adres = "Moda Caddesi No:112, Kadıköy / İstanbul";
        kagit.DavetMetni = nisan.DavetMetni; kagit.Program = nisan.Program; kagit.HediyeMetni = ""; kagit.Iban = ""; kagit.IbanSahibi = ""; kagit.LcvNotu = nisan.LcvNotu;

        var kurdele = Temel("ornek-soz-kurdele", "kurdele", "altin", "Zehra", "Furkan");
        kurdele.Tur = "soz"; kurdele.UstBaslik = "Söz kesiyoruz"; kurdele.KapakYolu = "/demo/g17.jpg"; kurdele.Galeri = G(16, 10, 4);
        kurdele.MuzikYolu = "/muzik/muzik-kutusu.mp3"; kurdele.MekanAdi = soz.MekanAdi; kurdele.Adres = soz.Adres; kurdele.DavetMetni = soz.DavetMetni; kurdele.Program = soz.Program;
        kurdele.HediyeMetni = ""; kurdele.Iban = ""; kurdele.IbanSahibi = ""; kurdele.AlbumAcik = false;

        var cini = Temel("ornek-soz-cini", "cini", "altin", "Elif Naz", "Berk");
        cini.Tur = "soz"; cini.UstBaslik = "Söz törenimize davetlisiniz"; cini.KapakYolu = "/demo/g10.jpg"; cini.Galeri = G(17, 16, 15);
        cini.MuzikYolu = "/muzik/romantik-piyano.mp3"; cini.MekanAdi = "Kız evi"; cini.Adres = "İznik Yolu Caddesi No:8, Nilüfer / Bursa"; cini.DavetMetni = soz.DavetMetni; cini.Program = soz.Program;
        cini.HediyeMetni = ""; cini.Iban = ""; cini.IbanSahibi = ""; cini.AlbumAcik = false;

        var duvak = Temel("ornek-kina-duvak", "duvak", "bordo", "Merve", "Can");
        duvak.Tur = "kina"; duvak.UstBaslik = "Kına Gecemize Davetlisiniz"; duvak.KapakYolu = "/demo/s-duvak.jpg"; duvak.Galeri = G(15, 13, 16, 8);
        duvak.MuzikYolu = "/muzik/kina-gecesi.mp3"; duvak.MekanAdi = "Köşk Bahçesi"; duvak.Adres = "Çengelköy Mahallesi, Üsküdar / İstanbul"; duvak.DavetMetni = kina.DavetMetni; duvak.Program = kina.Program;

        var kinadesen = Temel("ornek-kina-desen", "kinadesen", "bordo", "Gamze", "Oğuz");
        kinadesen.Tur = "kina"; kinadesen.UstBaslik = "Kınamıza Davetlisiniz"; kinadesen.KapakYolu = "/demo/s-kinadesen.jpg"; kinadesen.Galeri = G(14, 13, 15, 16);
        kinadesen.MuzikYolu = "/muzik/kina-gecesi.mp3"; kinadesen.MekanAdi = "Han Avlusu"; kinadesen.Adres = "Tahtakale Mahallesi, Eminönü / İstanbul"; kinadesen.DavetMetni = kina.DavetMetni; kinadesen.Program = kina.Program;

        var uzay = Temel("ornek-sunnet-uzay", "uzay", "gece", "Kerem Ali", "");
        uzay.Tur = "sunnet"; uzay.UstBaslik = "Sünnet Düğünüme Davetlisin!"; uzay.KapakYolu = null; uzay.Galeri = []; uzay.MuzikYolu = "/muzik/neseli-kutlama.mp3";
        uzay.DavetMetni = "Büyük gün için geri sayım başladı! Roketim hazır, yerini ayırdım.\n\nSünnet düğünümde seni de yanımda görmek istiyorum. Gel, birlikte uzaya uçalım!";
        uzay.AileMetni = "Annesi & Babası\nSeda & Burak Yıldız"; uzay.MekanAdi = "Galaksi Davet Salonu"; uzay.Adres = "Sahil Yolu No:5, Maltepe / İstanbul";
        uzay.Program = [new() { Saat = "13:00", Baslik = "Karşılama" }, new() { Saat = "14:00", Baslik = "Sünnet töreni" }, new() { Saat = "15:00", Baslik = "Yemek ikramı" }, new() { Saat = "16:00", Baslik = "Eğlence, sihirbaz ve müzik" }];
        uzay.Tarih = tarih.AddDays(1).AddHours(13); uzay.HediyeMetni = sunnet.HediyeMetni; uzay.LcvNotu = sunnet.LcvNotu;

        var karinca = Temel("ornek-sunnet-karinca", "karinca", "altin", "Ömer Asaf", "");
        karinca.Tur = "sunnet"; karinca.UstBaslik = "Sünnet Düğünümüze Davetlisiniz"; karinca.KapakYolu = null; karinca.Galeri = []; karinca.MuzikYolu = "/muzik/neseli-kutlama.mp3";
        karinca.DavetMetni = "Oğlumuzun sünnet düğününde atlıkarınca dönecek, pamuk şekerler dağıtılacak, eğlence hiç bitmeyecek!\n\nBu mutlu günümüzde sizleri de aramızda görmek isteriz.";
        karinca.AileMetni = "Annesi & Babası\nAyşe & Hakan Demir"; karinca.MekanAdi = "Lunapark Bahçe"; karinca.Adres = "Bağlarbaşı Mahallesi, Üsküdar / İstanbul";
        karinca.Program = uzay.Program; karinca.Tarih = tarih.AddDays(1).AddHours(13); karinca.HediyeMetni = sunnet.HediyeMetni; karinca.LcvNotu = sunnet.LcvNotu;

        var neon = Temel("ornek-dogumgunu-neon", "neon", "gece", "Ece", "");
        neon.Tur = "dogumgunu"; neon.UstBaslik = "25 yaşıma giriyorum"; neon.KapakYolu = "/demo/dogum-g1.jpg"; neon.Galeri = ["/demo/dogum-g3.jpg", "/demo/dogum-g2.jpg", "/demo/dogum-kapak.jpg"];
        neon.MuzikYolu = "/muzik/neseli-kutlama.mp3";
        neon.DavetMetni = "Işıklar yanıyor, müzik başlıyor!\n\nYeni yaşımı en sevdiklerimle, sabaha kadar dans ederek kutlamak istiyorum. Sen de gel!";
        neon.AileMetni = ""; neon.MekanAdi = "Neon Lounge"; neon.Adres = "Kalamış Fener Caddesi, Kadıköy / İstanbul";
        neon.Program = [new() { Saat = "21:00", Baslik = "Karşılama kokteyli" }, new() { Saat = "22:00", Baslik = "DJ ve dans" }, new() { Saat = "00:00", Baslik = "Pasta ve kutlama" }];
        neon.Tarih = tarih.AddDays(-9).AddHours(21); neon.HediyeMetni = ""; neon.Iban = ""; neon.IbanSahibi = ""; neon.AzamiKisi = 2;
        neon.KapanisMetni = "Dress code: parıltı! Görüşmek üzere."; neon.LcvNotu = otuz.LcvNotu;

        var okyanus = Temel("ornek-dogumgunu-okyanus", "okyanus", "altin", "Mavi", "");
        okyanus.Tur = "dogumgunu"; okyanus.UstBaslik = "6 Yaşıma Giriyorum!"; okyanus.KapakYolu = null; okyanus.Galeri = []; okyanus.MuzikYolu = "/muzik/neseli-kutlama.mp3";
        okyanus.DavetMetni = "Deniz kızları, balıklar ve hazine sandıkları… Okyanusun derinliklerinde bir parti!\n\nDoğum günümde seni de bekliyorum, birlikte hazineyi bulalım!";
        okyanus.AileMetni = ""; okyanus.MekanAdi = "Mercan Parti Evi"; okyanus.Adres = "Bağdat Caddesi No:310, Kadıköy / İstanbul";
        okyanus.Program = parti.Program; okyanus.Tarih = tarih.AddDays(-15).AddHours(14); okyanus.HediyeMetni = ""; okyanus.Iban = ""; okyanus.IbanSahibi = ""; okyanus.AzamiKisi = 4;
        okyanus.KapanisMetni = parti.KapanisMetni; okyanus.LcvNotu = parti.LcvNotu;

        // ---------- Ek koleksiyon 2 ----------
        var plak = Temel("ornek-plak", "plak", "altin", "Nehir", "Kerem");
        plak.KapakYolu = "/demo/s-plak.jpg"; plak.Galeri = G(6, 7, 3, 18); plak.MuzikYolu = "/muzik/romantik-piyano.mp3";
        plak.UstBaslik = "Hayatımızın şarkısı başlıyor"; plak.MekanAdi = "Jazz Bahçe Moda"; plak.Adres = "Moda Caddesi No:41, Kadıköy / İstanbul";

        var kitap = Temel("ornek-kitap", "kitap", "zeytin", "Defne", "Alp");
        kitap.KapakYolu = "/demo/s-kitap.jpg"; kitap.Galeri = G(8, 12, 9, 6); kitap.MuzikYolu = "/muzik/muzik-kutusu.mp3";
        kitap.UstBaslik = "Ve sonsuza dek mutlu yaşadılar"; kitap.MekanAdi = "Polonezköy Orman Evi"; kitap.Adres = "Polonezköy Mahallesi, Beykoz / İstanbul";

        var polaroid = Temel("ornek-nisan-polaroid", "polaroid", "gul", "İpek", "Deniz");
        polaroid.Tur = "nisan"; polaroid.UstBaslik = "Bu kareye sen de gir!"; polaroid.KapakYolu = "/demo/s-polaroid.jpg"; polaroid.Galeri = G(19, 16, 11, 5);
        polaroid.MuzikYolu = "/muzik/neseli-kutlama.mp3"; polaroid.MekanAdi = "Kuzguncuk Bostan"; polaroid.Adres = "İcadiye Caddesi, Kuzguncuk, Üsküdar / İstanbul";
        polaroid.DavetMetni = nisan.DavetMetni; polaroid.Program = nisan.Program; polaroid.HediyeMetni = ""; polaroid.Iban = ""; polaroid.IbanSahibi = ""; polaroid.LcvNotu = nisan.LcvNotu;

        var vitray = Temel("ornek-nisan-vitray", "vitray", "altin", "Lara", "Efe");
        vitray.Tur = "nisan"; vitray.UstBaslik = "Nişanlanıyoruz"; vitray.KapakYolu = "/demo/s-vitray.jpg"; vitray.Galeri = G(10, 15, 17, 4);
        vitray.MuzikYolu = "/muzik/romantik-piyano.mp3"; vitray.MekanAdi = "Galata Köşkü"; vitray.Adres = "Galata Kulesi Sokak, Beyoğlu / İstanbul";
        vitray.DavetMetni = nisan.DavetMetni; vitray.Program = nisan.Program; vitray.HediyeMetni = ""; vitray.Iban = ""; vitray.IbanSahibi = ""; vitray.LcvNotu = nisan.LcvNotu;

        var kahve = Temel("ornek-soz-kahve", "kahve", "altin", "Aslı", "Tolga");
        kahve.Tur = "soz"; kahve.UstBaslik = "Söz kesiyoruz"; kahve.KapakYolu = "/demo/s-kahve.jpg"; kahve.Galeri = G(16, 4, 10);
        kahve.MuzikYolu = "/muzik/muzik-kutusu.mp3"; kahve.MekanAdi = soz.MekanAdi; kahve.Adres = soz.Adres; kahve.DavetMetni = soz.DavetMetni; kahve.Program = soz.Program;
        kahve.HediyeMetni = ""; kahve.Iban = ""; kahve.IbanSahibi = ""; kahve.AlbumAcik = false;

        var ferman = Temel("ornek-soz-ferman", "ferman", "bordo", "Hande", "Selim");
        ferman.Tur = "soz"; ferman.UstBaslik = "Söz merasimimize davetlisiniz"; ferman.KapakYolu = "/demo/s-ferman.jpg"; ferman.Galeri = G(17, 16, 15);
        ferman.MuzikYolu = "/muzik/romantik-piyano.mp3"; ferman.MekanAdi = "Kız evi"; ferman.Adres = "Kanlıca Mahallesi, Beykoz / İstanbul"; ferman.DavetMetni = soz.DavetMetni; ferman.Program = soz.Program;
        ferman.HediyeMetni = ""; ferman.Iban = ""; ferman.IbanSahibi = ""; ferman.AlbumAcik = false;

        var bohca = Temel("ornek-kina-bohca", "bohca", "bordo", "Beren", "Yiğit");
        bohca.Tur = "kina"; bohca.UstBaslik = "Kına Gecemize Davetlisiniz"; bohca.KapakYolu = "/demo/kina-bohca.jpg"; bohca.Galeri = G(14, 13, 15, 16);
        bohca.MuzikYolu = "/muzik/kina-gecesi.mp3"; bohca.MekanAdi = "Konak Bahçesi"; bohca.Adres = "Kuleli Caddesi, Çengelköy, Üsküdar / İstanbul"; bohca.DavetMetni = kina.DavetMetni; bohca.Program = kina.Program;

        var tepsi = Temel("ornek-kina-tepsi", "tepsi", "bordo", "Sena", "Onur");
        tepsi.Tur = "kina"; tepsi.UstBaslik = "Kınamıza Davetlisiniz"; tepsi.KapakYolu = "/demo/kina-tepsi.jpg"; tepsi.Galeri = G(14, 13, 15, 8);
        tepsi.MuzikYolu = "/muzik/kina-gecesi.mp3"; tepsi.MekanAdi = "Avlu Davet"; tepsi.Adres = "Sultanahmet Mahallesi, Fatih / İstanbul"; tepsi.DavetMetni = kina.DavetMetni; tepsi.Program = kina.Program;

        var kale = Temel("ornek-sunnet-kale", "kale", "gece", "Mert Efe", "");
        kale.Tur = "sunnet"; kale.UstBaslik = "Cesur Şövalyemizin Sünnet Düğünü"; kale.KapakYolu = null; kale.Galeri = []; kale.MuzikYolu = "/muzik/neseli-kutlama.mp3";
        kale.DavetMetni = "Kalenin kapıları açılıyor, şövalyemiz büyük güne hazır!\n\nSünnet düğünümüzde sizleri de aramızda görmekten mutluluk duyarız.";
        kale.AileMetni = "Annesi & Babası\nElif & Serkan Kaya"; kale.MekanAdi = "Şato Davet Bahçesi"; kale.Adres = "Zekeriyaköy Mahallesi, Sarıyer / İstanbul";
        kale.Program = uzay.Program; kale.Tarih = tarih.AddDays(1).AddHours(13); kale.HediyeMetni = sunnet.HediyeMetni; kale.LcvNotu = sunnet.LcvNotu;

        var dino = Temel("ornek-sunnet-dino", "dino", "zeytin", "Aras", "");
        dino.Tur = "sunnet"; dino.UstBaslik = "Dino Macerama Davetlisin!"; dino.KapakYolu = null; dino.Galeri = []; dino.MuzikYolu = "/muzik/neseli-kutlama.mp3";
        dino.DavetMetni = "Yumurta çatladı, macera başlıyor!\n\nSünnet düğünümde dinozorlar, oyunlar ve bol bol eğlence var. Seni de bekliyorum!";
        dino.AileMetni = "Annesi & Babası\nGizem & Okan Aydın"; dino.MekanAdi = "Orman Kulübü"; dino.Adres = "Belgrad Ormanı Girişi, Bahçeköy, Sarıyer / İstanbul";
        dino.Program = uzay.Program; dino.Tarih = tarih.AddDays(1).AddHours(13); dino.HediyeMetni = sunnet.HediyeMetni; dino.LcvNotu = sunnet.LcvNotu;

        var piksel = Temel("ornek-dogumgunu-piksel", "piksel", "gece", "Kaan", "");
        piksel.Tur = "dogumgunu"; piksel.UstBaslik = "Yeni seviye: 12 yaş!"; piksel.KapakYolu = null; piksel.Galeri = []; piksel.MuzikYolu = "/muzik/neseli-kutlama.mp3";
        piksel.DavetMetni = "Yeni bir seviye açılıyor! Oyunlar, pizza ve turnuva seni bekliyor.\n\nDoğum günü partime gel, birlikte rekor kıralım!";
        piksel.AileMetni = ""; piksel.MekanAdi = "Arcade Oyun Salonu"; piksel.Adres = "Bağdat Caddesi No:205, Kadıköy / İstanbul";
        piksel.Program = [new() { Saat = "15:00", Baslik = "Karşılama" }, new() { Saat = "15:30", Baslik = "Oyun turnuvası" }, new() { Saat = "17:00", Baslik = "Pasta ve kutlama" }];
        piksel.Tarih = tarih.AddDays(-12).AddHours(15); piksel.HediyeMetni = ""; piksel.Iban = ""; piksel.IbanSahibi = ""; piksel.AzamiKisi = 3;
        piksel.KapanisMetni = "Game over değil, daha yeni başlıyoruz!"; piksel.LcvNotu = parti.LcvNotu;

        var hediye = Temel("ornek-dogumgunu-hediye", "hediye", "gul", "Zeynep", "");
        hediye.Tur = "dogumgunu"; hediye.UstBaslik = "Sürpriz! 30 yaşıma giriyorum"; hediye.KapakYolu = "/demo/dogum-g1.jpg"; hediye.Galeri = ["/demo/dogum-g2.jpg", "/demo/dogum-g3.jpg", "/demo/dogum-kapak.jpg"];
        hediye.MuzikYolu = "/muzik/neseli-kutlama.mp3";
        hediye.DavetMetni = "Bu yıl en güzel hediye, sevdiklerimle bir arada olmak.\n\nYeni yaşımı kutlarken seni de yanımda görmek istiyorum!";
        hediye.AileMetni = ""; hediye.MekanAdi = "Pembe Kapı Bistro"; hediye.Adres = "Akarsu Caddesi, Cihangir, Beyoğlu / İstanbul";
        hediye.Program = [new() { Saat = "19:30", Baslik = "Karşılama" }, new() { Saat = "20:30", Baslik = "Akşam yemeği" }, new() { Saat = "22:00", Baslik = "Pasta ve müzik" }];
        hediye.Tarih = tarih.AddDays(-6).AddHours(19).AddMinutes(30); hediye.HediyeMetni = ""; hediye.Iban = ""; hediye.IbanSahibi = ""; hediye.AzamiKisi = 2;
        hediye.KapanisMetni = "Seni de aramızda görmek isteriz!"; hediye.LcvNotu = otuz.LcvNotu;

        // ---------- Ek koleksiyon 3 ----------
        var saat = Temel("ornek-saat", "saat", "altin", "Ada", "Emir");
        saat.KapakYolu = "/demo/s-saat.jpg"; saat.Galeri = G(5, 9, 12, 18); saat.MuzikYolu = "/muzik/kanon.mp3";
        saat.UstBaslik = "Zaman bizim için duracak"; saat.MekanAdi = "Tarihi Saat Kulesi Bahçesi"; saat.Adres = "Dolmabahçe Caddesi, Beşiktaş / İstanbul";

        var fener = Temel("ornek-fener", "fener", "altin", "Melis", "Kaan");
        fener.KapakYolu = "/demo/s-fener.jpg"; fener.Galeri = G(3, 7, 11, 19); fener.MuzikYolu = "/muzik/romantik-piyano.mp3";
        fener.UstBaslik = "Dileğimiz gerçek oluyor"; fener.MekanAdi = "Sapanca Göl Evi"; fener.Adres = "Kırkpınar Mahallesi, Sapanca / Sakarya";

        var bilet = Temel("ornek-bilet", "bilet", "zeytin", "Selin", "Arda");
        bilet.KapakYolu = "/demo/s-bilet.jpg"; bilet.Galeri = G(2, 8, 13, 16); bilet.MuzikYolu = "/muzik/muzik-kutusu.mp3";
        bilet.UstBaslik = "Aşk Ekspresi kalkışa hazır"; bilet.MekanAdi = "Haydarpaşa Garı Bahçesi"; bilet.Adres = "Rasimpaşa Mahallesi, Kadıköy / İstanbul";

        var origami = Temel("ornek-nisan-origami", "origami", "gul", "Ece", "Barış");
        origami.Tur = "nisan"; origami.UstBaslik = "Bin turna katladık, dileğimiz kabul oldu"; origami.KapakYolu = "/demo/s-origami.jpg"; origami.Galeri = G(3, 5, 19, 16);
        origami.MuzikYolu = "/muzik/neseli-kutlama.mp3"; origami.MekanAdi = "Bebek Bahçe"; origami.Adres = "Cevdet Paşa Caddesi, Bebek, Beşiktaş / İstanbul";
        origami.DavetMetni = nisan.DavetMetni; origami.Program = nisan.Program; origami.HediyeMetni = ""; origami.Iban = ""; origami.IbanSahibi = ""; origami.LcvNotu = nisan.LcvNotu;

        var kafes = Temel("ornek-nisan-kafes", "kafes", "zeytin", "Duru", "Efe");
        kafes.Tur = "nisan"; kafes.UstBaslik = "İki muhabbet kuşu yuva kuruyor"; kafes.KapakYolu = "/demo/s-kafes.jpg"; kafes.Galeri = G(7, 9, 14, 3);
        kafes.MuzikYolu = "/muzik/muzik-kutusu.mp3"; kafes.MekanAdi = "Limonlu Bahçe"; kafes.Adres = "Yeniçarşı Caddesi, Beyoğlu / İstanbul";
        kafes.DavetMetni = nisan.DavetMetni; kafes.Program = nisan.Program; kafes.HediyeMetni = ""; kafes.Iban = ""; kafes.IbanSahibi = ""; kafes.LcvNotu = nisan.LcvNotu;

        var yildiz = Temel("ornek-nisan-yildiz", "yildiz", "gece", "Lara", "Deniz");
        yildiz.Tur = "nisan"; yildiz.UstBaslik = "Yıldızlar o gece bizim için dizildi"; yildiz.KapakYolu = "/demo/s-yildiz.jpg"; yildiz.Galeri = G(1, 10, 6, 17);
        yildiz.MuzikYolu = "/muzik/romantik-piyano.mp3"; yildiz.MekanAdi = "Teras Gökyüzü"; yildiz.Adres = "Galata Kulesi Sokak, Beyoğlu / İstanbul";
        yildiz.DavetMetni = nisan.DavetMetni; yildiz.Program = nisan.Program; yildiz.HediyeMetni = ""; yildiz.Iban = ""; yildiz.IbanSahibi = ""; yildiz.LcvNotu = nisan.LcvNotu;

        var kilit = Temel("ornek-soz-kilit", "kilit", "gul", "Nil", "Mert");
        kilit.Tur = "soz"; kilit.UstBaslik = "Kalplerimizi kilitledik, anahtarı attık"; kilit.KapakYolu = "/demo/s-kilit.jpg"; kilit.Galeri = G(16, 17, 15);
        kilit.MuzikYolu = "/muzik/romantik-piyano.mp3"; kilit.MekanAdi = "Kız evi"; kilit.Adres = "Moda Mahallesi, Kadıköy / İstanbul"; kilit.DavetMetni = soz.DavetMetni; kilit.Program = soz.Program;
        kilit.HediyeMetni = ""; kilit.Iban = ""; kilit.IbanSahibi = ""; kilit.AlbumAcik = false;

        var oya = Temel("ornek-soz-oya", "oya", "bordo", "Gül", "Tolga");
        oya.Tur = "soz"; oya.UstBaslik = "Annelerimizin oyasıyla, ilk adımımız"; oya.KapakYolu = "/demo/s-oya.jpg"; oya.Galeri = G(17, 16, 15);
        oya.MuzikYolu = "/muzik/kanon.mp3"; oya.MekanAdi = "Kız evi"; oya.Adres = "Kuzguncuk Mahallesi, Üsküdar / İstanbul"; oya.DavetMetni = soz.DavetMetni; oya.Program = soz.Program;
        oya.HediyeMetni = ""; oya.Iban = ""; oya.IbanSahibi = ""; oya.AlbumAcik = false;

        var ayna = Temel("ornek-kina-ayna", "ayna", "bordo", "Elif", "Burak");
        ayna.Tur = "kina"; ayna.UstBaslik = "Aynada en güzel gelin"; ayna.KapakYolu = "/demo/s-ayna.jpg"; ayna.Galeri = G(14, 13, 15, 9);
        ayna.MuzikYolu = "/muzik/kina-gecesi.mp3"; ayna.MekanAdi = "Yalı Davet Salonu"; ayna.Adres = "Kandilli Mahallesi, Üsküdar / İstanbul"; ayna.DavetMetni = kina.DavetMetni; ayna.Program = kina.Program;

        var nar = Temel("ornek-kina-nar", "nar", "bordo", "Aslı", "Kerem");
        nar.Tur = "kina"; nar.UstBaslik = "Bereketli, bol taneli bir ömre"; nar.KapakYolu = "/demo/kina-nar.jpg"; nar.Galeri = G(13, 15, 16, 8);
        nar.MuzikYolu = "/muzik/kina-gecesi.mp3"; nar.MekanAdi = "Bağ Evi"; nar.Adres = "Urla Bağ Yolu, Urla / İzmir"; nar.DavetMetni = kina.DavetMetni; nar.Program = kina.Program;

        var kandil = Temel("ornek-kina-kandil", "kandil", "zeytin", "Nazlı", "Ömer");
        kandil.Tur = "kina"; kandil.UstBaslik = "Kandiller yandı, kına gecemiz başlıyor"; kandil.KapakYolu = "/demo/s-kandil.jpg"; kandil.Galeri = G(14, 13, 9, 16);
        kandil.MuzikYolu = "/muzik/kina-gecesi.mp3"; kandil.MekanAdi = "Tarihi Han Avlusu"; kandil.Adres = "Mahmutpaşa, Fatih / İstanbul"; kandil.DavetMetni = kina.DavetMetni; kandil.Program = kina.Program;

        var cizgi = Temel("ornek-sunnet-cizgi", "cizgi", "gece", "Kerem", "");
        cizgi.Tur = "sunnet"; cizgi.UstBaslik = "Süper kahramanımızın büyük günü"; cizgi.KapakYolu = null; cizgi.Galeri = []; cizgi.MuzikYolu = "/muzik/neseli-kutlama.mp3";
        cizgi.DavetMetni = "Pelerinler hazır, maskeler takıldı!\n\nSüper kahramanımızın sünnet düğününde sizleri de aramızda görmek istiyoruz.";
        cizgi.AileMetni = "Annesi & Babası\nPınar & Murat Demir"; cizgi.MekanAdi = "Kahramanlar Davet Bahçesi"; cizgi.Adres = "Kemerburgaz Mahallesi, Eyüpsultan / İstanbul";
        cizgi.Program = uzay.Program; cizgi.Tarih = tarih.AddDays(1).AddHours(13); cizgi.HediyeMetni = sunnet.HediyeMetni; cizgi.LcvNotu = sunnet.LcvNotu;

        var tren = Temel("ornek-sunnet-tren", "tren", "gece", "Ali Can", "");
        tren.Tur = "sunnet"; tren.UstBaslik = "Neşe treni kalkıyor, sen de gel!"; tren.KapakYolu = null; tren.Galeri = []; tren.MuzikYolu = "/muzik/neseli-kutlama.mp3";
        tren.DavetMetni = "Çuf çuf! Sünnet düğünümüzün treni yola çıkıyor.\n\nBiletini aldın, koltuğun hazır: seni de aramızda görmek istiyoruz.";
        tren.AileMetni = "Annesi & Babası\nDerya & Hakan Yıldız"; tren.MekanAdi = "Mini Tren Parkı"; tren.Adres = "Göktürk Mahallesi, Eyüpsultan / İstanbul";
        tren.Program = uzay.Program; tren.Tarih = tarih.AddDays(1).AddHours(13); tren.HediyeMetni = sunnet.HediyeMetni; tren.LcvNotu = sunnet.LcvNotu;

        var sihir = Temel("ornek-dogumgunu-sihir", "sihir", "lavanta", "Defne", "");
        sihir.Tur = "dogumgunu"; sihir.UstBaslik = "Abrakadabra, 7 yaşındayım!"; sihir.KapakYolu = null; sihir.Galeri = []; sihir.MuzikYolu = "/muzik/neseli-kutlama.mp3";
        sihir.DavetMetni = "Sihirli değnek hazır, şapkadan sürprizler çıkacak!\n\nDoğum günü partime gel, sihirbaz gösterisini birlikte izleyelim.";
        sihir.AileMetni = ""; sihir.MekanAdi = "Sihirli Fener Çocuk Kulübü"; sihir.Adres = "Ataşehir Bulvarı, Ataşehir / İstanbul";
        sihir.Program = [new() { Saat = "14:00", Baslik = "Karşılama" }, new() { Saat = "14:30", Baslik = "Sihirbaz gösterisi" }, new() { Saat = "16:00", Baslik = "Pasta ve kutlama" }];
        sihir.Tarih = tarih.AddDays(-9).AddHours(14); sihir.HediyeMetni = ""; sihir.Iban = ""; sihir.IbanSahibi = ""; sihir.AzamiKisi = 4;
        sihir.KapanisMetni = "Sihirli bir gün olacak!"; sihir.LcvNotu = parti.LcvNotu;

        var dondurma = Temel("ornek-dogumgunu-dondurma", "dondurma", "gul", "İpek", "");
        dondurma.Tur = "dogumgunu"; dondurma.UstBaslik = "Hayat bir külah, bu yıl üç top!"; dondurma.KapakYolu = "/demo/s-dondurma.jpg"; dondurma.Galeri = ["/demo/dogum-g1.jpg", "/demo/dogum-g3.jpg", "/demo/dogum-kapak.jpg"];
        dondurma.MuzikYolu = "/muzik/neseli-kutlama.mp3";
        dondurma.DavetMetni = "Yazın en tatlı günü geliyor!\n\nDoğum günümü dondurma, müzik ve bol kahkahayla kutluyorum. Sen de gel!";
        dondurma.AileMetni = ""; dondurma.MekanAdi = "Sahil Dondurmacısı Bahçe"; dondurma.Adres = "Caddebostan Sahili, Kadıköy / İstanbul";
        dondurma.Program = [new() { Saat = "16:00", Baslik = "Karşılama" }, new() { Saat = "16:30", Baslik = "Dondurma barı" }, new() { Saat = "18:00", Baslik = "Pasta ve müzik" }];
        dondurma.Tarih = tarih.AddDays(-3).AddHours(16); dondurma.HediyeMetni = ""; dondurma.Iban = ""; dondurma.IbanSahibi = ""; dondurma.AzamiKisi = 3;
        dondurma.KapanisMetni = "Seni de aramızda görmek isteriz!"; dondurma.LcvNotu = otuz.LcvNotu;

        var maske = Temel("ornek-dogumgunu-maske", "maske", "gece", "Emir", "");
        maske.Tur = "dogumgunu"; maske.UstBaslik = "Gece kahramanı 6 yaşında!"; maske.KapakYolu = null; maske.Galeri = []; maske.MuzikYolu = "/muzik/neseli-kutlama.mp3";
        maske.DavetMetni = "Şehrin ışıkları yandı, kahraman sinyali gökyüzünde!\n\nKahramanlar Partime gel, maskeni tak, birlikte görev yapalım.";
        maske.AileMetni = ""; maske.MekanAdi = "Kahramanlar Oyun Merkezi"; maske.Adres = "Bağdat Caddesi, Kadıköy / İstanbul";
        maske.Program = [new() { Saat = "14:00", Baslik = "Kahraman karşılaması" }, new() { Saat = "14:30", Baslik = "Gizli görev oyunları" }, new() { Saat = "16:00", Baslik = "Pasta ve kutlama" }];
        maske.Tarih = tarih.AddDays(-6).AddHours(14); maske.HediyeMetni = ""; maske.Iban = ""; maske.IbanSahibi = ""; maske.AzamiKisi = 4;
        maske.KapanisMetni = "Kahraman ekibimizde seni de görmek istiyoruz!"; maske.LcvNotu = parti.LcvNotu;

        var pelerin = Temel("ornek-sunnet-pelerin", "pelerin", "gece", "Yusuf", "");
        pelerin.Tur = "sunnet"; pelerin.UstBaslik = "Uçan kahramanımızın sünnet düğünü"; pelerin.KapakYolu = null; pelerin.Galeri = []; pelerin.MuzikYolu = "/muzik/neseli-kutlama.mp3";
        pelerin.DavetMetni = "Pelerin takıldı, uçuşa hazırız!\n\nKahramanımızın en önemli gününde sizleri de aramızda görmek istiyoruz.";
        pelerin.AileMetni = "Annesi & Babası\nSeda & Burak Aydın"; pelerin.MekanAdi = "Gökyüzü Davet Bahçesi"; pelerin.Adres = "Zekeriyaköy, Sarıyer / İstanbul";
        pelerin.Program = uzay.Program; pelerin.Tarih = tarih.AddDays(2).AddHours(13); pelerin.HediyeMetni = sunnet.HediyeMetni; pelerin.LcvNotu = sunnet.LcvNotu;

        var yildizkiz = Temel("ornek-dogumgunu-yildizkiz", "yildizkiz", "gul", "Zeynep", "");
        yildizkiz.Tur = "dogumgunu"; yildizkiz.UstBaslik = "Yıldız Kızı 5 yaşında!"; yildizkiz.KapakYolu = null; yildizkiz.Galeri = []; yildizkiz.MuzikYolu = "/muzik/neseli-kutlama.mp3";
        yildizkiz.DavetMetni = "Maskem hazır, yıldız gücüm parlıyor!\n\nDoğum günü partime gel, yıldız tozu ve kahkahayla kutlayalım.";
        yildizkiz.AileMetni = ""; yildizkiz.MekanAdi = "Yıldız Tozu Parti Evi"; yildizkiz.Adres = "Nispetiye Caddesi, Beşiktaş / İstanbul";
        yildizkiz.Program = [new() { Saat = "15:00", Baslik = "Karşılama ve maske atölyesi" }, new() { Saat = "15:45", Baslik = "Yıldız avı oyunu" }, new() { Saat = "17:00", Baslik = "Pasta ve dans" }];
        yildizkiz.Tarih = tarih.AddDays(-4).AddHours(15); yildizkiz.HediyeMetni = ""; yildizkiz.Iban = ""; yildizkiz.IbanSahibi = ""; yildizkiz.AzamiKisi = 4;
        yildizkiz.KapanisMetni = "Seni de aramızda görmek isterim!"; yildizkiz.LcvNotu = parti.LcvNotu;

        var robot = Temel("ornek-dogumgunu-robot", "robot", "zeytin", "Aras", "");
        robot.Tur = "dogumgunu"; robot.UstBaslik = "Robo-parti başlıyor: 8 yaşındayım!"; robot.KapakYolu = null; robot.Galeri = []; robot.MuzikYolu = "/muzik/neseli-kutlama.mp3";
        robot.DavetMetni = "Sistemler hazır, enerji yüzde yüz!\n\nRobot kahraman doğum günü partime gel; oyunlar, deneyler ve pasta seni bekliyor.";
        robot.AileMetni = ""; robot.MekanAdi = "Bilim ve Oyun Atölyesi"; robot.Adres = "Maslak Mahallesi, Sarıyer / İstanbul";
        robot.Program = [new() { Saat = "13:00", Baslik = "Karşılama" }, new() { Saat = "13:30", Baslik = "Robot yapım atölyesi" }, new() { Saat = "15:00", Baslik = "Pasta ve kutlama" }];
        robot.Tarih = tarih.AddDays(-12).AddHours(13); robot.HediyeMetni = ""; robot.Iban = ""; robot.IbanSahibi = ""; robot.AzamiKisi = 4;
        robot.KapanisMetni = "Görev başlıyor, seni de bekliyoruz!"; robot.LcvNotu = parti.LcvNotu;

        // ---------- İmza Koleksiyon 5: bebek, mezuniyet, asker uğurlama, açılış & kurumsal ----------
        var e5Cinsiyet = Temel("ornek-bebek-cinsiyet", "cinsiyet", "gul", "Elif & Burak", "");
        e5Cinsiyet.Tur = "bebek"; e5Cinsiyet.UstBaslik = "Kız mı, erkek mi? Birlikte öğreniyoruz!"; e5Cinsiyet.KapakYolu = null; e5Cinsiyet.Galeri = []; e5Cinsiyet.MuzikYolu = "/muzik/muzik-kutusu.mp3";
        e5Cinsiyet.DavetMetni = "Pembe mi, mavi mi? Merakla beklediğimiz an geldi!\n\nBebeğimizin cinsiyetini sevdiklerimizle birlikte öğrenmek istiyoruz. Tahminini yap, partimize gel!";
        e5Cinsiyet.AileMetni = ""; e5Cinsiyet.MekanAdi = "Bahçe Kafe Moda"; e5Cinsiyet.Adres = "Moda Caddesi, Kadıköy / İstanbul";
        e5Cinsiyet.Program = [new() { Saat = "15:00", Baslik = "Karşılama ve tahmin panosu" }, new() { Saat = "15:45", Baslik = "Oyunlar" }, new() { Saat = "16:30", Baslik = "Büyük an: balon patlıyor!" }];
        e5Cinsiyet.Tarih = tarih.AddDays(-8).AddHours(15); e5Cinsiyet.HediyeMetni = ""; e5Cinsiyet.Iban = ""; e5Cinsiyet.IbanSahibi = ""; e5Cinsiyet.AzamiKisi = 4;
        e5Cinsiyet.KapanisMetni = "Tahminini yap, partide görüşelim!"; e5Cinsiyet.LcvNotu = "Lütfen katılım durumunuzu birkaç gün önceden bildirin.";

        var e5Leylek = Temel("ornek-bebek-leylek", "leylek", "gece", "Minik Can", "");
        e5Leylek.Tur = "bebek"; e5Leylek.UstBaslik = "Leylek yolda, minik misafirimiz geliyor!"; e5Leylek.KapakYolu = null; e5Leylek.Galeri = []; e5Leylek.MuzikYolu = "/muzik/muzik-kutusu.mp3";
        e5Leylek.DavetMetni = "Ailemize yeni bir üye katılıyor!\n\nMinik misafirimizi karşılamadan önce sevdiklerimizle bir araya gelmek istiyoruz. Baby shower partimize bekleriz.";
        e5Leylek.AileMetni = "Annesi & Babası\nZeynep & Emre Koç"; e5Leylek.MekanAdi = "Lavanta Bahçe Evi"; e5Leylek.Adres = "Bağdat Caddesi, Suadiye / İstanbul";
        e5Leylek.Program = [new() { Saat = "14:00", Baslik = "Karşılama" }, new() { Saat = "14:30", Baslik = "Bebek oyunları" }, new() { Saat = "15:30", Baslik = "Hediyeler ve pasta" }];
        e5Leylek.Tarih = tarih.AddDays(-5).AddHours(14); e5Leylek.HediyeMetni = ""; e5Leylek.Iban = ""; e5Leylek.IbanSahibi = ""; e5Leylek.AzamiKisi = 3;
        e5Leylek.KapanisMetni = "Minik Can sizi şimdiden çok seviyor!"; e5Leylek.LcvNotu = "Lütfen katılım durumunuzu birkaç gün önceden bildirin.";

        var e5Dis = Temel("ornek-bebek-dis", "dis", "altin", "Asya", "");
        e5Dis.Tur = "bebek"; e5Dis.UstBaslik = "İlk dişimi birlikte kutlayalım!"; e5Dis.KapakYolu = null; e5Dis.Galeri = []; e5Dis.MuzikYolu = "/muzik/muzik-kutusu.mp3";
        e5Dis.DavetMetni = "Minik bir inci gibi ilk dişim çıktı!\n\nDiş buğdayımızı kaynattık; makas mı, kalem mi, kitap mı seçeceğimi birlikte görelim.";
        e5Dis.AileMetni = "Annesi & Babası\nMerve & Onur Yalçın"; e5Dis.MekanAdi = "Yalçın Ailesi Evi"; e5Dis.Adres = "Çamlıca Mahallesi, Üsküdar / İstanbul";
        e5Dis.Program = [new() { Saat = "14:00", Baslik = "Karşılama ve ikram" }, new() { Saat = "14:45", Baslik = "Diş buğdayı töreni" }, new() { Saat = "15:30", Baslik = "Hatıra fotoğrafları" }];
        e5Dis.Tarih = tarih.AddDays(-11).AddHours(14); e5Dis.HediyeMetni = ""; e5Dis.Iban = ""; e5Dis.IbanSahibi = ""; e5Dis.AzamiKisi = 4;
        e5Dis.KapanisMetni = "Sizi de aramızda görmek isteriz!"; e5Dis.LcvNotu = "Lütfen katılım durumunuzu birkaç gün önceden bildirin.";

        var e5Mevlit = Temel("ornek-bebek-mevlit", "mevlit", "zeytin", "Ömer Asaf", "");
        e5Mevlit.Tur = "bebek"; e5Mevlit.UstBaslik = "Bebeğimizin mevlidine davetlisiniz"; e5Mevlit.KapakYolu = null; e5Mevlit.Galeri = []; e5Mevlit.MuzikYolu = null;
        e5Mevlit.DavetMetni = "Rabbimizin bize lütfettiği evladımız Ömer Asaf için mevlit okutuyoruz.\n\nDualarınızla bu güzel günümüzde bizleri yalnız bırakmamanızı rica ederiz.";
        e5Mevlit.AileMetni = "Annesi & Babası\nHatice & Yusuf Demirci"; e5Mevlit.MekanAdi = "Demirci Ailesi Evi"; e5Mevlit.Adres = "Fatih Mahallesi, Sultanbeyli / İstanbul";
        e5Mevlit.Program = [new() { Saat = "14:00", Baslik = "Karşılama" }, new() { Saat = "14:30", Baslik = "Mevlid-i Şerif" }, new() { Saat = "15:30", Baslik = "İkram" }];
        e5Mevlit.Tarih = tarih.AddDays(-2).AddHours(14); e5Mevlit.HediyeMetni = ""; e5Mevlit.Iban = ""; e5Mevlit.IbanSahibi = ""; e5Mevlit.AzamiKisi = 4;
        e5Mevlit.KapanisMetni = "Dualarınızı bekleriz."; e5Mevlit.LcvNotu = "Lütfen katılım durumunuzu birkaç gün önceden bildirin.";

        var e5Besik = Temel("ornek-bebek-besik", "besik", "lavanta", "Defne", "");
        e5Besik.Tur = "bebek"; e5Besik.UstBaslik = "Hoş geldin minik yıldızımız"; e5Besik.KapakYolu = null; e5Besik.Galeri = []; e5Besik.MuzikYolu = "/muzik/muzik-kutusu.mp3";
        e5Besik.DavetMetni = "Gökyüzünden bir yıldız indi, adını Defne koyduk.\n\nMinik kızımıza \"hoş geldin\" demek için sizi de aramızda görmek istiyoruz.";
        e5Besik.AileMetni = "Annesi & Babası\nGizem & Kaan Aksoy"; e5Besik.MekanAdi = "Yıldız Çay Bahçesi"; e5Besik.Adres = "Yıldız Parkı, Beşiktaş / İstanbul";
        e5Besik.Program = [new() { Saat = "15:00", Baslik = "Karşılama" }, new() { Saat = "15:30", Baslik = "Tanışma ve ikram" }, new() { Saat = "16:30", Baslik = "Hatıra fotoğrafları" }];
        e5Besik.Tarih = tarih.AddDays(-14).AddHours(15); e5Besik.HediyeMetni = ""; e5Besik.Iban = ""; e5Besik.IbanSahibi = ""; e5Besik.AzamiKisi = 3;
        e5Besik.KapanisMetni = "Defne ile tanışmaya bekleriz!"; e5Besik.LcvNotu = "Lütfen katılım durumunuzu birkaç gün önceden bildirin.";

        var e5Kep = Temel("ornek-mezuniyet-kep", "kep", "gece", "Selin Arslan", "");
        e5Kep.Tur = "mezuniyet"; e5Kep.UstBaslik = "Mezun oldum, kutlamaya davetlisin!"; e5Kep.KapakYolu = null; e5Kep.Galeri = []; e5Kep.MuzikYolu = "/muzik/neseli-kutlama.mp3";
        e5Kep.DavetMetni = "Dört yılın emeği, uykusuz geceler ve sayısız kahve… Sonunda kepimi atıyorum!\n\nBu mutlu günü seninle kutlamak istiyorum.";
        e5Kep.AileMetni = ""; e5Kep.MekanAdi = "Kampüs Teras Restoran"; e5Kep.Adres = "Bebek Mahallesi, Beşiktaş / İstanbul";
        e5Kep.Program = [new() { Saat = "19:00", Baslik = "Karşılama" }, new() { Saat = "20:00", Baslik = "Akşam yemeği" }, new() { Saat = "21:30", Baslik = "Kep atma ve müzik" }];
        e5Kep.Tarih = tarih.AddDays(-1).AddHours(19); e5Kep.HediyeMetni = ""; e5Kep.Iban = ""; e5Kep.IbanSahibi = ""; e5Kep.AzamiKisi = 3;
        e5Kep.KapanisMetni = "Geleceğe birlikte kadeh kaldıralım!"; e5Kep.LcvNotu = "Lütfen geleceğini birkaç gün önceden haber ver.";

        var e5Diploma = Temel("ornek-mezuniyet-diploma", "diploma", "bordo", "Dr. Berk Yıldırım", "");
        e5Diploma.Tur = "mezuniyet"; e5Diploma.UstBaslik = "Diplomamı alıyorum, bu gurur hepimizin!"; e5Diploma.KapakYolu = null; e5Diploma.Galeri = []; e5Diploma.MuzikYolu = "/muzik/kanon.mp3";
        e5Diploma.DavetMetni = "Yıllar süren emeğin sonunda beyaz önlüğümü giyiyorum.\n\nTıp fakültesi mezuniyet törenimde ve ardından düzenleyeceğimiz kutlamada sizi de aramızda görmek isterim.";
        e5Diploma.AileMetni = "Annesi & Babası\nNesrin & Hakan Yıldırım"; e5Diploma.MekanAdi = "Tarihi Kongre Salonu"; e5Diploma.Adres = "Cağaloğlu, Fatih / İstanbul";
        e5Diploma.Program = [new() { Saat = "11:00", Baslik = "Mezuniyet töreni" }, new() { Saat = "13:00", Baslik = "Diploma takdimi" }, new() { Saat = "14:00", Baslik = "Kutlama yemeği" }];
        e5Diploma.Tarih = tarih.AddDays(-3).AddHours(11); e5Diploma.HediyeMetni = ""; e5Diploma.Iban = ""; e5Diploma.IbanSahibi = ""; e5Diploma.AzamiKisi = 3;
        e5Diploma.KapanisMetni = "Desteğiniz için hepinize teşekkürler!"; e5Diploma.LcvNotu = "Lütfen geleceğini birkaç gün önceden haber ver.";

        var e5Tahta = Temel("ornek-mezuniyet-tahta", "tahta", "zeytin", "Kerem", "");
        e5Tahta.Tur = "mezuniyet"; e5Tahta.UstBaslik = "İlkokulu bitirdim, kutlamaya bekliyorum!"; e5Tahta.KapakYolu = null; e5Tahta.Galeri = []; e5Tahta.MuzikYolu = "/muzik/neseli-kutlama.mp3";
        e5Tahta.DavetMetni = "Okuma yazmayı öğrendim, sayıları saydım, harika arkadaşlar edindim!\n\nİlkokul mezuniyetimi kutluyoruz, sen de gel.";
        e5Tahta.AileMetni = "Annesi & Babası\nAyşe & Tolga Kaya"; e5Tahta.MekanAdi = "Okul Bahçesi Kafeterya"; e5Tahta.Adres = "Ataköy 7-8. Kısım, Bakırköy / İstanbul";
        e5Tahta.Program = [new() { Saat = "16:00", Baslik = "Karşılama" }, new() { Saat = "16:30", Baslik = "Karne ve hatıra fotoğrafı" }, new() { Saat = "17:00", Baslik = "Pasta ve oyunlar" }];
        e5Tahta.Tarih = tarih.AddDays(-6).AddHours(16); e5Tahta.HediyeMetni = ""; e5Tahta.Iban = ""; e5Tahta.IbanSahibi = ""; e5Tahta.AzamiKisi = 3;
        e5Tahta.KapanisMetni = "Seni de aramızda görmek isterim!"; e5Tahta.LcvNotu = "Lütfen geleceğini birkaç gün önceden haber ver.";

        var e5Yillik = Temel("ornek-mezuniyet-yillik", "yillik", "altin", "Lara", "");
        e5Yillik.Tur = "mezuniyet"; e5Yillik.UstBaslik = "Bu sayfaya senin imzan da lazım!"; e5Yillik.KapakYolu = null; e5Yillik.Galeri = []; e5Yillik.MuzikYolu = "/muzik/neseli-kutlama.mp3";
        e5Yillik.DavetMetni = "Lise biterken en güzel anılarımızı bir gecede toplamak istiyorum.\n\nMezuniyet balomuza gel, yıllığımın son sayfasını birlikte dolduralım!";
        e5Yillik.AileMetni = ""; e5Yillik.MekanAdi = "Boğaz Balo Salonu"; e5Yillik.Adres = "Kuruçeşme Caddesi, Beşiktaş / İstanbul";
        e5Yillik.Program = [new() { Saat = "20:00", Baslik = "Karşılama ve fotoğraf köşesi" }, new() { Saat = "21:00", Baslik = "Yemek" }, new() { Saat = "22:00", Baslik = "Balo ve dans" }];
        e5Yillik.Tarih = tarih.AddDays(2).AddHours(20); e5Yillik.HediyeMetni = ""; e5Yillik.Iban = ""; e5Yillik.IbanSahibi = ""; e5Yillik.AzamiKisi = 2;
        e5Yillik.KapanisMetni = "Unutulmaz bir gece olacak!"; e5Yillik.LcvNotu = "Lütfen geleceğini birkaç gün önceden haber ver.";

        var e5Madalya = Temel("ornek-mezuniyet-madalya", "madalya", "bordo", "Ece Korkmaz", "");
        e5Madalya.Tur = "mezuniyet"; e5Madalya.UstBaslik = "Dereceyle mezun oldum, gururumu paylaşın!"; e5Madalya.KapakYolu = null; e5Madalya.Galeri = []; e5Madalya.MuzikYolu = "/muzik/kanon.mp3";
        e5Madalya.DavetMetni = "Bölüm birincisi olarak mezun oluyorum!\n\nBu başarının arkasındaki herkesle, yani sizlerle birlikte kutlamak istiyorum.";
        e5Madalya.AileMetni = "Annesi & Babası\nSevgi & Murat Korkmaz"; e5Madalya.MekanAdi = "Galata Teras"; e5Madalya.Adres = "Bereketzade Mahallesi, Beyoğlu / İstanbul";
        e5Madalya.Program = [new() { Saat = "19:00", Baslik = "Karşılama kokteyli" }, new() { Saat = "20:00", Baslik = "Akşam yemeği" }, new() { Saat = "21:30", Baslik = "Teşekkür konuşması ve müzik" }];
        e5Madalya.Tarih = tarih.AddDays(-4).AddHours(19); e5Madalya.HediyeMetni = ""; e5Madalya.Iban = ""; e5Madalya.IbanSahibi = ""; e5Madalya.AzamiKisi = 3;
        e5Madalya.KapanisMetni = "Başarı hep birlikte güzel!"; e5Madalya.LcvNotu = "Lütfen geleceğini birkaç gün önceden haber ver.";

        var e5Bayrak = Temel("ornek-asker-bayrak", "bayrak", "bordo", "Mehmet Ali", "");
        e5Bayrak.Tur = "asker"; e5Bayrak.UstBaslik = "Askerimizi uğurluyoruz"; e5Bayrak.KapakYolu = null; e5Bayrak.Galeri = []; e5Bayrak.MuzikYolu = null;
        e5Bayrak.DavetMetni = "Vatan görevine uğurluyoruz!\n\nAslanımızı davul zurnayla, dualarla uğurlamak için sizleri de aramızda görmek istiyoruz.";
        e5Bayrak.AileMetni = "Annesi & Babası\nFadime & Hasan Çelik"; e5Bayrak.MekanAdi = "Çelik Ailesi Bahçesi"; e5Bayrak.Adres = "Merkez Mahallesi, Sultangazi / İstanbul";
        e5Bayrak.Program = [new() { Saat = "18:00", Baslik = "Karşılama" }, new() { Saat = "19:00", Baslik = "Yemek" }, new() { Saat = "20:30", Baslik = "Davul zurna ve uğurlama" }];
        e5Bayrak.Tarih = tarih.AddDays(-7).AddHours(18); e5Bayrak.HediyeMetni = ""; e5Bayrak.Iban = ""; e5Bayrak.IbanSahibi = ""; e5Bayrak.AzamiKisi = 4;
        e5Bayrak.KapanisMetni = "Yolun açık olsun aslanım!"; e5Bayrak.LcvNotu = "Lütfen kaç kişi geleceğinizi bildirin.";

        var e5Kunye = Temel("ornek-asker-kunye", "kunye", "gece", "Emre Şahin", "");
        e5Kunye.Tur = "asker"; e5Kunye.UstBaslik = "Vatan görevine uğurluyoruz"; e5Kunye.KapakYolu = null; e5Kunye.Galeri = []; e5Kunye.MuzikYolu = null;
        e5Kunye.DavetMetni = "Künyesi hazır, çantası toplandı.\n\nKardeşimizi vatan görevine uğurlarken bu anlamlı gecede sizleri de yanımızda görmek istiyoruz.";
        e5Kunye.AileMetni = "Ailesi\nŞahin Ailesi"; e5Kunye.MekanAdi = "Bahçe Düğün Salonu"; e5Kunye.Adres = "Yenimahalle, Bağcılar / İstanbul";
        e5Kunye.Program = [new() { Saat = "19:00", Baslik = "Karşılama" }, new() { Saat = "20:00", Baslik = "Yemek" }, new() { Saat = "21:00", Baslik = "Uğurlama" }];
        e5Kunye.Tarih = tarih.AddDays(-9).AddHours(19); e5Kunye.HediyeMetni = ""; e5Kunye.Iban = ""; e5Kunye.IbanSahibi = ""; e5Kunye.AzamiKisi = 4;
        e5Kunye.KapanisMetni = "Sağ salim dönmesi dileğiyle!"; e5Kunye.LcvNotu = "Lütfen kaç kişi geleceğinizi bildirin.";

        var e5Askermektup = Temel("ornek-asker-mektup", "askermektup", "altin", "Yusuf", "");
        e5Askermektup.Tur = "asker"; e5Askermektup.UstBaslik = "Aslanımızı askere uğurluyoruz"; e5Askermektup.KapakYolu = null; e5Askermektup.Galeri = []; e5Askermektup.MuzikYolu = null;
        e5Askermektup.DavetMetni = "Mektuplarımız şimdiden yola çıktı!\n\nOğlumuzu askere uğurlarken dualarınızla yanımızda olmanızı isteriz.";
        e5Askermektup.AileMetni = "Annesi & Babası\nEmine & İbrahim Doğan"; e5Askermektup.MekanAdi = "Doğan Ailesi Evi"; e5Askermektup.Adres = "Bahçelievler Mahallesi, Esenler / İstanbul";
        e5Askermektup.Program = [new() { Saat = "17:00", Baslik = "Karşılama" }, new() { Saat = "18:00", Baslik = "Akşam yemeği" }, new() { Saat = "19:30", Baslik = "Kına ve uğurlama" }];
        e5Askermektup.Tarih = tarih.AddDays(-3).AddHours(17); e5Askermektup.HediyeMetni = ""; e5Askermektup.Iban = ""; e5Askermektup.IbanSahibi = ""; e5Askermektup.AzamiKisi = 4;
        e5Askermektup.KapanisMetni = "Mektuplarını bekliyoruz!"; e5Askermektup.LcvNotu = "Lütfen kaç kişi geleceğinizi bildirin.";

        var e5Kamuflaj = Temel("ornek-asker-kamuflaj", "kamuflaj", "zeytin", "Burak", "");
        e5Kamuflaj.Tur = "asker"; e5Kamuflaj.UstBaslik = "Kahramanımızı vatan görevine uğurluyoruz"; e5Kamuflaj.KapakYolu = null; e5Kamuflaj.Galeri = []; e5Kamuflaj.MuzikYolu = null;
        e5Kamuflaj.DavetMetni = "Postallar boyandı, görev yeri belli oldu!\n\nAskerimizi coşkuyla uğurlamak için hep birlikte olalım.";
        e5Kamuflaj.AileMetni = "Ailesi\nYılmaz Ailesi"; e5Kamuflaj.MekanAdi = "Kır Bahçesi Restoran"; e5Kamuflaj.Adres = "Kemerburgaz, Eyüpsultan / İstanbul";
        e5Kamuflaj.Program = [new() { Saat = "18:00", Baslik = "Karşılama" }, new() { Saat = "19:00", Baslik = "Yemek" }, new() { Saat = "20:30", Baslik = "Uğurlama" }];
        e5Kamuflaj.Tarih = tarih.AddDays(-12).AddHours(18); e5Kamuflaj.HediyeMetni = ""; e5Kamuflaj.Iban = ""; e5Kamuflaj.IbanSahibi = ""; e5Kamuflaj.AzamiKisi = 4;
        e5Kamuflaj.KapanisMetni = "Yolun açık, bahtın açık olsun!"; e5Kamuflaj.LcvNotu = "Lütfen kaç kişi geleceğinizi bildirin.";

        var e5Davul = Temel("ornek-asker-davul", "davul", "bordo", "Ahmet", "");
        e5Davul.Tur = "asker"; e5Davul.UstBaslik = "Davul zurnayla askere uğurluyoruz"; e5Davul.KapakYolu = null; e5Davul.Galeri = []; e5Davul.MuzikYolu = "/muzik/neseli-kutlama.mp3";
        e5Davul.DavetMetni = "Davullar çalınacak, halaylar çekilecek!\n\nAhmet'imizi geleneklerimize yakışır şekilde uğurluyoruz. Siz de gelin, coşkumuza ortak olun.";
        e5Davul.AileMetni = "Annesi & Babası\nHatice & Ramazan Kara"; e5Davul.MekanAdi = "Köy Meydanı Düğün Alanı"; e5Davul.Adres = "Kayabaşı Mahallesi, Başakşehir / İstanbul";
        e5Davul.Program = [new() { Saat = "19:00", Baslik = "Karşılama" }, new() { Saat = "20:00", Baslik = "Yemek" }, new() { Saat = "21:00", Baslik = "Davul zurna ve halay" }];
        e5Davul.Tarih = tarih.AddDays(-5).AddHours(19); e5Davul.HediyeMetni = ""; e5Davul.Iban = ""; e5Davul.IbanSahibi = ""; e5Davul.AzamiKisi = 5;
        e5Davul.KapanisMetni = "Gözü yaşlı değil, gönlü coşkulu uğurlayalım!"; e5Davul.LcvNotu = "Lütfen kaç kişi geleceğinizi bildirin.";

        var e5Makas = Temel("ornek-acilis-makas", "makas", "altin", "Çevik Kahve", "");
        e5Makas.Tur = "acilis"; e5Makas.UstBaslik = "Açılışımıza davetlisiniz"; e5Makas.KapakYolu = null; e5Makas.Galeri = []; e5Makas.MuzikYolu = "/muzik/kanon.mp3";
        e5Makas.DavetMetni = "Kapılarımızı ilk kez sizin için açıyoruz!\n\nYeni şubemizin açılış kurdelesini birlikte kesmek ve ilk kahvemizi sizinle içmek isteriz.";
        e5Makas.AileMetni = ""; e5Makas.MekanAdi = "Çevik Kahve Nişantaşı"; e5Makas.Adres = "Teşvikiye Caddesi No: 12, Şişli / İstanbul";
        e5Makas.Program = [new() { Saat = "11:00", Baslik = "Karşılama" }, new() { Saat = "11:30", Baslik = "Kurdele kesimi" }, new() { Saat = "12:00", Baslik = "İkram ve tadım" }];
        e5Makas.Tarih = tarih.AddDays(-10).AddHours(11); e5Makas.HediyeMetni = ""; e5Makas.Iban = ""; e5Makas.IbanSahibi = ""; e5Makas.AzamiKisi = 2;
        e5Makas.KapanisMetni = "Sizi ağırlamaktan mutluluk duyacağız."; e5Makas.LcvNotu = "Lütfen katılım durumunuzu önceden bildirin.";

        var e5Tabela = Temel("ornek-acilis-tabela", "tabela", "gece", "Gece Burger", "");
        e5Tabela.Tur = "acilis"; e5Tabela.UstBaslik = "Işıklarımızı yakıyoruz, açılışa bekleriz!"; e5Tabela.KapakYolu = null; e5Tabela.Galeri = []; e5Tabela.MuzikYolu = "/muzik/neseli-kutlama.mp3";
        e5Tabela.DavetMetni = "Kadıköy'ün yeni lezzet durağı açılıyor!\n\nAçılış gecemizde ilk burger bizden. Müzik, ikram ve sürprizlerle sizi bekliyoruz.";
        e5Tabela.AileMetni = ""; e5Tabela.MekanAdi = "Gece Burger Kadıköy"; e5Tabela.Adres = "Kadife Sokak No: 7, Kadıköy / İstanbul";
        e5Tabela.Program = [new() { Saat = "19:00", Baslik = "Işıklar yanıyor" }, new() { Saat = "19:30", Baslik = "Tadım ve ikram" }, new() { Saat = "21:00", Baslik = "DJ performansı" }];
        e5Tabela.Tarih = tarih.AddDays(-2).AddHours(19); e5Tabela.HediyeMetni = ""; e5Tabela.Iban = ""; e5Tabela.IbanSahibi = ""; e5Tabela.AzamiKisi = 2;
        e5Tabela.KapanisMetni = "Açılışta görüşmek üzere!"; e5Tabela.LcvNotu = "Lütfen katılım durumunuzu önceden bildirin.";

        var e5Kepenk = Temel("ornek-acilis-kepenk", "kepenk", "altin", "Usta Fırın", "");
        e5Kepenk.Tur = "acilis"; e5Kepenk.UstBaslik = "Kepenklerimizi açıyoruz!"; e5Kepenk.KapakYolu = null; e5Kepenk.Galeri = []; e5Kepenk.MuzikYolu = "/muzik/neseli-kutlama.mp3";
        e5Kepenk.DavetMetni = "Mahallemizin yeni fırını açılıyor!\n\nTaze ekmeğimizi ve sıcak simidimizi ilk sizinle paylaşmak isteriz. Açılış günümüzde bekleriz.";
        e5Kepenk.AileMetni = ""; e5Kepenk.MekanAdi = "Usta Fırın"; e5Kepenk.Adres = "Çarşı Caddesi No: 24, Ümraniye / İstanbul";
        e5Kepenk.Program = [new() { Saat = "09:00", Baslik = "Kepenk açılışı" }, new() { Saat = "09:30", Baslik = "Dua ve ikram" }, new() { Saat = "10:00", Baslik = "Açılış indirimi başlıyor" }];
        e5Kepenk.Tarih = tarih.AddDays(-6).AddHours(9); e5Kepenk.HediyeMetni = ""; e5Kepenk.Iban = ""; e5Kepenk.IbanSahibi = ""; e5Kepenk.AzamiKisi = 2;
        e5Kepenk.KapanisMetni = "Bereketli günler dileriz!"; e5Kepenk.LcvNotu = "Lütfen katılım durumunuzu önceden bildirin.";

        var e5Gala = Temel("ornek-kurumsal-gala", "gala", "gece", "Atlas Holding", "");
        e5Gala.Tur = "acilis"; e5Gala.UstBaslik = "25. yıl gala gecemize davetlisiniz"; e5Gala.KapakYolu = null; e5Gala.Galeri = []; e5Gala.MuzikYolu = "/muzik/kanon.mp3";
        e5Gala.DavetMetni = "Çeyrek asırlık yolculuğumuzu sizinle kutlamak istiyoruz.\n\nİş ortaklarımız ve çalışma arkadaşlarımızla birlikte olacağımız gala gecemize katılımınızı rica ederiz.";
        e5Gala.AileMetni = ""; e5Gala.MekanAdi = "Grand Boğaziçi Balo Salonu"; e5Gala.Adres = "Çırağan Caddesi, Beşiktaş / İstanbul";
        e5Gala.Program = [new() { Saat = "20:00", Baslik = "Kırmızı halı ve kokteyl" }, new() { Saat = "21:00", Baslik = "Gala yemeği" }, new() { Saat = "22:30", Baslik = "Ödül töreni ve konser" }];
        e5Gala.Tarih = tarih.AddDays(1).AddHours(20); e5Gala.HediyeMetni = ""; e5Gala.Iban = ""; e5Gala.IbanSahibi = ""; e5Gala.AzamiKisi = 2;
        e5Gala.KapanisMetni = "Kıyafet kodu: Black tie"; e5Gala.LcvNotu = "Lütfen katılım durumunuzu önceden bildirin.";

        var e5Lansman = Temel("ornek-kurumsal-lansman", "lansman", "lavanta", "Nova Teknoloji", "");
        e5Lansman.Tur = "acilis"; e5Lansman.UstBaslik = "Yeni ürünümüzün lansmanına davetlisiniz"; e5Lansman.KapakYolu = null; e5Lansman.Galeri = []; e5Lansman.MuzikYolu = null;
        e5Lansman.DavetMetni = "Aylardır üzerinde çalıştığımız yeniliği ilk kez sahnede tanıtıyoruz.\n\nLansman etkinliğimizde aramızda olmanızdan onur duyarız.";
        e5Lansman.AileMetni = ""; e5Lansman.MekanAdi = "Zorlu PSM Studio"; e5Lansman.Adres = "Levazım Mahallesi, Beşiktaş / İstanbul";
        e5Lansman.Program = [new() { Saat = "18:00", Baslik = "Karşılama" }, new() { Saat = "18:30", Baslik = "Lansman sunumu" }, new() { Saat = "19:30", Baslik = "Deneyim alanı ve kokteyl" }];
        e5Lansman.Tarih = tarih.AddDays(-1).AddHours(18); e5Lansman.HediyeMetni = ""; e5Lansman.Iban = ""; e5Lansman.IbanSahibi = ""; e5Lansman.AzamiKisi = 2;
        e5Lansman.KapanisMetni = "Geleceği birlikte görelim."; e5Lansman.LcvNotu = "Lütfen katılım durumunuzu önceden bildirin.";
        // ---------- Premium koleksiyon: her biri başka hiçbir tasarımda olmayan bir deneyim ----------
        var pHikaye = Temel("ornek-hikaye", "hikaye", "altin", "Selin", "Kerem");
        pHikaye.KapakYolu = "/demo/g7.jpg"; pHikaye.Galeri = G(19, 4, 17, 9, 2, 15); pHikaye.MuzikYolu = "/muzik/kanon.mp3";
        pHikaye.UstBaslik = "Bizim hikâyemiz";
        pHikaye.HikayeMetni = "Bir sonbahar akşamı tanıştık\nAynı şarkıyı sevdik, aynı yollarda yürüdük\nVe bir gün “evet” dedi\nŞimdi hikâyemizin en güzel sayfası";
        pHikaye.MekanAdi = "Feriye Saray Bahçesi"; pHikaye.Adres = "Ortaköy Mahallesi, Çırağan Caddesi, Beşiktaş / İstanbul";
        var pSinema = Temel("ornek-sinema", "sinema", "gece", "Ece", "Mert");
        pSinema.KapakYolu = "/demo/kemer-kapak.jpg"; pSinema.Galeri = G(6, 5, 3, 1, 11, 12); pSinema.MuzikYolu = "/muzik/romantik-piyano.mp3";
        pSinema.UstBaslik = "Evleniyoruz";
        pSinema.HikayeMetni = "Her büyük hikâye\nküçük bir tesadüfle başlar\nBizimki de öyle başladı";
        pSinema.MekanAdi = "Sait Halim Paşa Yalısı"; pSinema.Adres = "Yeniköy Mahallesi, Köybaşı Caddesi, Sarıyer / İstanbul";
        var pDerinlik = Temel("ornek-derinlik", "derinlik", "altin", "Derin", "Alp");
        pDerinlik.KapakYolu = "/demo/kapak.jpg"; pDerinlik.Galeri = G(10, 16, 13, 9, 18); pDerinlik.MuzikYolu = "/muzik/kanon.mp3";
        pDerinlik.UstBaslik = "Evleniyoruz";
        pDerinlik.MekanAdi = "Four Seasons Bosphorus"; pDerinlik.Adres = "Yıldız Mahallesi, Çırağan Caddesi, Beşiktaş / İstanbul";
        var pHarita = Temel("ornek-harita", "harita", "gul", "Zeynep", "Barış");
        pHarita.Tur = "nisan"; pHarita.UstBaslik = "Nişanlanıyoruz"; pHarita.KapakYolu = "/demo/pk-harita.jpg"; pHarita.Galeri = G(16, 10, 4, 19, 15); pHarita.MuzikYolu = "/muzik/romantik-piyano.mp3";
        pHarita.Sehirler = "İzmir, Ankara, İstanbul";
        pHarita.MekanAdi = "Galata Teras"; pHarita.Adres = "Bereketzade Mahallesi, Beyoğlu / İstanbul";
        pHarita.DavetMetni = "İki ayrı şehirde başlayan yollarımız aynı yerde buluştu.\n\nHayatımızı birleştirme yolundaki ilk adımımızda sizleri de yanımızda görmek istiyoruz.";
        pHarita.Program = [new() { Saat = "19:30", Baslik = "Karşılama kokteyli" }, new() { Saat = "20:30", Baslik = "Yüzük töreni" }, new() { Saat = "21:00", Baslik = "Akşam yemeği" }, new() { Saat = "22:00", Baslik = "Müzik ve dans" }];
        var pNabiz = Temel("ornek-nabiz", "nabiz", "bordo", "Merve", "Burak");
        pNabiz.Tur = "kina"; pNabiz.UstBaslik = "Kına gecemize davetlisiniz"; pNabiz.KapakYolu = "/demo/pk-nabiz.jpg"; pNabiz.Galeri = G(14, 15, 16, 13, 8); pNabiz.MuzikYolu = "/muzik/kina-gecesi.mp3";
        pNabiz.MekanAdi = "Konak Avlusu"; pNabiz.Adres = "Kuzguncuk Mahallesi, Üsküdar / İstanbul";
        pNabiz.DavetMetni = "Gelinimizin baba ocağından uğurlandığı bu anlamlı gecede kına yakıp türküler söyleyeceğiz.\n\nKalbimiz sizinle birlikte atsın istiyoruz.";
        pNabiz.Program = [new() { Saat = "19:30", Baslik = "Karşılama ve ikram" }, new() { Saat = "20:30", Baslik = "Gelin alayı" }, new() { Saat = "21:00", Baslik = "Kına yakma töreni" }, new() { Saat = "22:00", Baslik = "Eğlence ve müzik" }];
        var pVideo = Temel("ornek-video", "video", "altin", "Ömer Asaf", "");
        pVideo.Tur = "sunnet"; pVideo.UstBaslik = "Sünnet düğünüme davetlisiniz"; pVideo.KapakYolu = "/demo/pk-video.jpg"; pVideo.VideoYolu = "/demo/video-kapak.mp4"; pVideo.Galeri = []; pVideo.MuzikYolu = "/muzik/neseli-kutlama.mp3";
        pVideo.DavetMetni = sunnet.DavetMetni; pVideo.AileMetni = "Annesi & Babası\nAyşe & Mehmet Yıldız"; pVideo.Program = sunnet.Program;
        pVideo.MekanAdi = "Otağ Bahçe Davet Alanı"; pVideo.Adres = "Beykoz Korusu, Beykoz / İstanbul"; pVideo.Tarih = tarih.AddDays(1).AddHours(13);
        pVideo.HediyeMetni = sunnet.HediyeMetni;
        var pMozaik = Temel("ornek-mozaik", "mozaik", "lavanta", "Defne", "");
        pMozaik.Tur = "dogumgunu"; pMozaik.UstBaslik = "7. yaş günüme davetlisin!"; pMozaik.KapakYolu = "/demo/dogum-kapak.jpg";
        pMozaik.Galeri = ["/demo/dogum-g1.jpg", "/demo/dogum-g2.jpg", "/demo/dogum-g3.jpg", "/demo/dogum-g4.jpg", "/demo/kapadokya-kapak.jpg", "/demo/g11.jpg"]; pMozaik.MuzikYolu = "/muzik/neseli-kutlama.mp3";
        pMozaik.DavetMetni = "Yedi yılın bütün güzel anıları bir araya geliyor!\n\nDoğum günümü kutluyorum, seni de aramızda görmek istiyorum.";
        pMozaik.AileMetni = ""; pMozaik.MekanAdi = "Işıklı Bahçe"; pMozaik.Adres = "Sahil Yolu, Ataköy / İstanbul";
        pMozaik.Program = parti.Program; pMozaik.Tarih = tarih.AddDays(-12).AddHours(15); pMozaik.HediyeMetni = ""; pMozaik.Iban = ""; pMozaik.IbanSahibi = "";
        pMozaik.KapanisMetni = parti.KapanisMetni; pMozaik.LcvNotu = parti.LcvNotu;
        var pKaranlik = Temel("ornek-karanlikoda", "karanlikoda", "lavanta", "Minik Ada", "");
        pKaranlik.Tur = "bebek"; pKaranlik.UstBaslik = "İlk fotoğrafı sizinle"; pKaranlik.KapakYolu = "/demo/pk-karanlikoda.jpg"; pKaranlik.Galeri = []; pKaranlik.MuzikYolu = "/muzik/muzik-kutusu.mp3";
        pKaranlik.DavetMetni = "Ailemize yeni bir üye katılıyor!\n\nMinik misafirimizi karşılamadan önce sevdiklerimizle bir araya gelmek istiyoruz.";
        pKaranlik.AileMetni = "Annesi & Babası\nDeniz & Kaan Aydın"; pKaranlik.MekanAdi = "Bulut Bahçe"; pKaranlik.Adres = "Bağdat Caddesi, Caddebostan / İstanbul";
        pKaranlik.Program = [new() { Saat = "14:00", Baslik = "Karşılama" }, new() { Saat = "14:30", Baslik = "Bebek oyunları" }, new() { Saat = "15:30", Baslik = "Hediyeler ve pasta" }];
        pKaranlik.Tarih = tarih.AddDays(-5).AddHours(14); pKaranlik.HediyeMetni = ""; pKaranlik.Iban = ""; pKaranlik.IbanSahibi = ""; pKaranlik.AzamiKisi = 3;
        pKaranlik.KapanisMetni = "Minik Ada sizi şimdiden çok seviyor!";

        // Premium ikinci koleksiyon
        var pArama = Temel("ornek-arama", "arama", "altin", "Ayşe", "Emre");
        pArama.KapakYolu = "/demo/pk-arama.jpg"; pArama.Galeri = G(7, 19, 4, 17, 9); pArama.MuzikYolu = "/muzik/romantik-piyano.mp3";
        pArama.MekanAdi = "Adile Sultan Kasrı"; pArama.Adres = "Kandilli Mahallesi, Üsküdar / İstanbul";
        var pMesaj = Temel("ornek-mesaj", "mesaj", "gul", "Damla", "Onur");
        pMesaj.Tur = "soz"; pMesaj.UstBaslik = "Söz törenimize davetlisiniz"; pMesaj.KapakYolu = "/demo/g17.jpg"; pMesaj.Galeri = G(16, 10, 4, 19); pMesaj.MuzikYolu = "/muzik/romantik-piyano.mp3";
        pMesaj.DavetMetni = "Ailelerimizin bir araya geleceği bu güzel günde sözümüzü sevdiklerimizin önünde vermek istiyoruz.\n\nSizi de aramızda görmek bizi çok mutlu eder.";
        pMesaj.MekanAdi = "Bahçe Köşk"; pMesaj.Adres = "Çengelköy Mahallesi, Üsküdar / İstanbul";
        pMesaj.Program = [new() { Saat = "18:00", Baslik = "Karşılama" }, new() { Saat = "18:30", Baslik = "Söz merasimi" }, new() { Saat = "19:30", Baslik = "Akşam yemeği" }];
        var pBugu = Temel("ornek-bugu", "bugu", "gece", "İrem", "Tolga");
        pBugu.Tur = "nisan"; pBugu.UstBaslik = "Nişanlanıyoruz"; pBugu.KapakYolu = "/demo/g10.jpg"; pBugu.Galeri = G(13, 9, 18, 2); pBugu.MuzikYolu = "/muzik/kanon.mp3";
        pBugu.DavetMetni = pHarita.DavetMetni; pBugu.Program = pHarita.Program;
        pBugu.MekanAdi = "Sis Teras"; pBugu.Adres = "Arnavutköy Mahallesi, Beşiktaş / İstanbul";
        var pYapboz = Temel("ornek-yapboz", "yapboz", "altin", "Melis", "Kaan");
        pYapboz.KapakYolu = "/demo/pk-yapboz.jpg"; pYapboz.Galeri = G(15, 6, 11, 3, 12); pYapboz.MuzikYolu = "/muzik/kanon.mp3";
        pYapboz.DavetMetni = "Hayatımızın yapbozunda eksik kalan son parça sizsiniz.\n\nEn güzel günümüzde bizi tamamlamanızı çok istiyoruz.";
        pYapboz.MekanAdi = "Tarihi Bahçe Konağı"; pYapboz.Adres = "Emirgan Korusu, Sarıyer / İstanbul";
        var pGungece = Temel("ornek-gungece", "gungece", "bordo", "Büşra", "Yiğit");
        pGungece.Tur = "kina"; pGungece.UstBaslik = "Kına gecemize davetlisiniz"; pGungece.KapakYolu = "/demo/mekan.jpg"; pGungece.Galeri = G(14, 15, 16, 13, 8); pGungece.MuzikYolu = "/muzik/kina-gecesi.mp3";
        pGungece.DavetMetni = "Gün batarken başlayıp yıldızların altında sürecek bir gece…\n\nKınamızı birlikte yakmak, bu güzel geceyi sizinle paylaşmak istiyoruz.";
        pGungece.MekanAdi = "Gün Batımı Bahçesi"; pGungece.Adres = "Kuruçeşme Mahallesi, Beşiktaş / İstanbul"; pGungece.Program = kina.Program;
        var pSalla = Temel("ornek-salla", "salla", "altin", "Alp Eren", "");
        pSalla.Tur = "sunnet"; pSalla.UstBaslik = "Sünnet düğünüme davetlisiniz"; pSalla.KapakYolu = "/demo/pk-salla.jpg"; pSalla.Galeri = []; pSalla.MuzikYolu = "/muzik/neseli-kutlama.mp3";
        pSalla.DavetMetni = sunnet.DavetMetni; pSalla.AileMetni = "Annesi & Babası\nElif & Serkan Kaya"; pSalla.Program = sunnet.Program;
        pSalla.MekanAdi = "Çamlıca Davet Bahçesi"; pSalla.Adres = "Büyük Çamlıca, Üsküdar / İstanbul"; pSalla.Tarih = tarih.AddDays(3).AddHours(13); pSalla.HediyeMetni = sunnet.HediyeMetni;
        var pUfle = Temel("ornek-ufle", "ufle", "lavanta", "Ela", "");
        pUfle.Tur = "dogumgunu"; pUfle.UstBaslik = "5. yaş günüme davetlisin!"; pUfle.KapakYolu = "/demo/dogum-g2.jpg";
        pUfle.Galeri = ["/demo/dogum-g1.jpg", "/demo/dogum-g3.jpg", "/demo/dogum-g4.jpg", "/demo/dogum-kapak.jpg"]; pUfle.MuzikYolu = "/muzik/neseli-kutlama.mp3";
        pUfle.DavetMetni = "Mumlarımı birlikte üfleyelim!\n\nYeni yaşımı en sevdiklerimle kutlamak istiyorum, sen de gel!";
        pUfle.AileMetni = ""; pUfle.MekanAdi = "Renkli Bahçe Kafe"; pUfle.Adres = "Moda Caddesi, Kadıköy / İstanbul";
        pUfle.Program = parti.Program; pUfle.Tarih = tarih.AddDays(-9).AddHours(15); pUfle.HediyeMetni = ""; pUfle.Iban = ""; pUfle.IbanSahibi = "";
        pUfle.KapanisMetni = parti.KapanisMetni; pUfle.LcvNotu = parti.LcvNotu;
        var pKazi = Temel("ornek-kazi", "kazi", "gul", "Minik Lina", "");
        pKazi.Tur = "bebek"; pKazi.UstBaslik = "Ailemize bir kız bebek katılıyor!"; pKazi.KapakYolu = "/demo/pk-kazi.jpg"; pKazi.Galeri = []; pKazi.MuzikYolu = "/muzik/muzik-kutusu.mp3";
        pKazi.DavetMetni = "Büyük haberimizi sizinle paylaşmanın heyecanını yaşıyoruz!\n\nMinik kızımızı karşılamadan önce sevdiklerimizle bir araya gelmek istiyoruz.";
        pKazi.AileMetni = "Annesi & Babası\nGizem & Burak Şahin"; pKazi.MekanAdi = "Papatya Bahçe"; pKazi.Adres = "Bağdat Caddesi, Suadiye / İstanbul";
        pKazi.Program = pKaranlik.Program; pKazi.Tarih = tarih.AddDays(-3).AddHours(14); pKazi.HediyeMetni = ""; pKazi.Iban = ""; pKazi.IbanSahibi = ""; pKazi.AzamiKisi = 3;
        pKazi.KapanisMetni = "Minik Lina sizi şimdiden çok seviyor!";

        // Premium üçüncü koleksiyon
        var pCalan = Temel("ornek-calan", "calan", "altin", "Elif", "Deniz");
        pCalan.KapakYolu = "/demo/g8.jpg"; pCalan.Galeri = G(4, 19, 9, 17, 12); pCalan.MuzikYolu = "/muzik/romantik-piyano.mp3";
        pCalan.MekanAdi = "Feriye Lokantası Bahçe"; pCalan.Adres = "Ortaköy Mahallesi, Çırağan Caddesi, Beşiktaş / İstanbul";
        pCalan.DavetMetni = "Hikâyemizin en güzel şarkısını birlikte söylemek istiyoruz.\n\nBu özel günde sizi de aramızda görmekten mutluluk duyarız.";
        var pIsik = Temel("ornek-isik", "isik", "bordo", "Seda", "Murat");
        pIsik.Tur = "kina"; pIsik.UstBaslik = "Kına gecemize davetlisiniz"; pIsik.KapakYolu = "/demo/kina-kapak.jpg"; pIsik.Galeri = G(14, 15, 16, 13); pIsik.MuzikYolu = "/muzik/kina-gecesi.mp3";
        pIsik.DavetMetni = kina.DavetMetni; pIsik.Program = kina.Program;
        pIsik.MekanAdi = "Fenerli Avlu"; pIsik.Adres = "Kandilli Mahallesi, Üsküdar / İstanbul";
        var pKumsal = Temel("ornek-kumsal", "kumsal", "gece", "Ece", "Berk");
        pKumsal.Tur = "nisan"; pKumsal.UstBaslik = "Nişanlanıyoruz"; pKumsal.KapakYolu = "/demo/pk-kumsal.jpg"; pKumsal.Galeri = G(10, 16, 9, 13); pKumsal.MuzikYolu = "/muzik/kanon.mp3";
        pKumsal.DavetMetni = "Kumsalda başlayan hikâyemize yeni bir sayfa ekliyoruz.\n\nNişanımızda sizi de yanımızda görmek istiyoruz.";
        pKumsal.Program = pHarita.Program; pKumsal.MekanAdi = "Deniz Kenarı Teras"; pKumsal.Adres = "Alaçatı Mahallesi, Çeşme / İzmir";
        var pUcak = Temel("ornek-ucak", "ucak", "altin", "Aslı", "Kerem");
        pUcak.KapakYolu = "/demo/pk-ucak.jpg"; pUcak.Galeri = G(6, 11, 3, 15, 2); pUcak.MuzikYolu = "/muzik/kanon.mp3"; pUcak.UstBaslik = "Yeni bir yolculuğa başlıyoruz";
        pUcak.DavetMetni = "Hayat boyu sürecek yolculuğumuzun ilk gününde sizi de yanımızda görmek istiyoruz.\n\nKemerlerinizi bağlayın, birlikte havalanıyoruz!";
        pUcak.MekanAdi = "Sky Teras Davet"; pUcak.Adres = "Yeşilköy Mahallesi, Bakırköy / İstanbul";

        // ---------- Yeni Klasik koleksiyon (Türk sanatları) ----------
        var yTezhip = KlasikDemo("ornek-tezhip", "tezhip", "altin", "Elif", "Kaan", "/demo/g9.jpg", G(9, 2, 7, 12, 18));
        yTezhip.MuzikYolu = "/muzik/kanon.mp3";
        var yTelkari = KlasikDemo("ornek-telkari", "telkari", "altin", "Derin", "Alp", "/demo/g15.jpg", G(15, 6, 3, 17, 11));
        yTelkari.MuzikYolu = "/muzik/romantik-piyano.mp3";
        var yKubbe = KlasikDemo("ornek-kubbe", "kubbe", "altin", "Nehir", "Batu", "/demo/g7.jpg", G(7, 19, 1, 10, 14));
        yKubbe.MekanAdi = "Tarihi Konak Bahçesi"; yKubbe.Adres = "Vaniköy Caddesi, Çengelköy, Üsküdar / İstanbul";
        var yEbru = KlasikDemo("ornek-nisan-ebru", "ebru", "gul", "Ceren", "Efe", "/demo/g4.jpg", G(4, 16, 11, 5));
        yEbru.Tur = "nisan"; yEbru.UstBaslik = "Nişanlanıyoruz"; yEbru.DavetMetni = nisan.DavetMetni; yEbru.Program = nisan.Program; yEbru.LcvNotu = nisan.LcvNotu;
        var yKilim = KlasikDemo("ornek-nisan-kilim", "kilim", "altin", "Zehra", "Emir", "/demo/g12.jpg", G(12, 8, 13, 3));
        yKilim.Tur = "nisan"; yKilim.UstBaslik = "Nişanlanıyoruz"; yKilim.DavetMetni = nisan.DavetMetni; yKilim.Program = nisan.Program; yKilim.LcvNotu = nisan.LcvNotu;
        yKilim.MekanAdi = "Bağ Evi"; yKilim.Adres = "Ürgüp Yolu, Nevşehir";
        var yHat = KlasikDemo("ornek-soz-hat", "hat", "altin", "Aslı", "Mert", "/demo/g16.jpg", G(16, 10, 4));
        yHat.Tur = "soz"; yHat.UstBaslik = "Söz kesiyoruz"; yHat.MekanAdi = soz.MekanAdi; yHat.Adres = soz.Adres; yHat.DavetMetni = soz.DavetMetni; yHat.Program = soz.Program;
        var ySirma = KlasikDemo("ornek-kina-sirma", "sirma", "bordo", "Gizem", "Burak", "/demo/kina-kapak.jpg", G(14, 13, 15, 16));
        ySirma.Tur = "kina"; ySirma.UstBaslik = "Kına Gecemize Davetlisiniz"; ySirma.MuzikYolu = "/muzik/kina-gecesi.mp3"; ySirma.DavetMetni = kina.DavetMetni; ySirma.Program = kina.Program;
        ySirma.MekanAdi = "Konak Bahçesi"; ySirma.Adres = "Kuleli Caddesi, Çengelköy, Üsküdar / İstanbul";
        var yYazma = KlasikDemo("ornek-kina-yazma", "yazma", "gul", "Sude", "Kerem", "/demo/g14.jpg", G(14, 13, 16, 5));
        yYazma.Tur = "kina"; yYazma.UstBaslik = "Kına Gecemize Davetlisiniz"; yYazma.MuzikYolu = "/muzik/kina-gecesi.mp3"; yYazma.DavetMetni = kina.DavetMetni; yYazma.Program = kina.Program;
        yYazma.MekanAdi = "Köy Evi Bahçesi"; yYazma.Adres = "Polonezköy, Beykoz / İstanbul";

        return [Temel("ornek", "sinematik", "altin", "Elif", "Can"), kemer, klasik, pHikaye, pSinema, pDerinlik, pHarita, pNabiz, pVideo, pMozaik, pKaranlik, pArama, pMesaj, pBugu, pYapboz, pGungece, pSalla, pUfle, pKazi, pCalan, pIsik, pKumsal, pUcak, kCerceve, kDantel, kMinimal, kSuluboya, kMermer, kMonogram, yTezhip, yTelkari, yKubbe, yEbru, yKilim, yHat, ySirma, yYazma, gece, botanik, editoryal, kina, mektup, masal, araba, kapadokya, bogaz,
            nisan, nisanBotanik, soz, kinaSin, sunnet, parti, dogumMasal, otuz,
            deco, ege, kis, sampanya, kagit, kurdele, cini, duvak, kinadesen, uzay, karinca, neon, okyanus,
            plak, kitap, polaroid, vitray, kahve, ferman, bohca, tepsi, kale, dino, piksel, hediye,
            saat, fener, bilet, origami, kafes, yildiz, kilit, oya, ayna, nar, kandil, cizgi, tren, sihir, dondurma,
            maske, pelerin, yildizkiz, robot,
            e5Cinsiyet, e5Leylek, e5Dis, e5Mevlit, e5Besik, e5Kep, e5Diploma, e5Tahta, e5Yillik, e5Madalya, e5Bayrak, e5Kunye, e5Askermektup, e5Kamuflaj, e5Davul, e5Makas, e5Tabela, e5Kepenk, e5Gala, e5Lansman];
    }
}

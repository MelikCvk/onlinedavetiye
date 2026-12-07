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
    [System.Text.RegularExpressions.GeneratedRegex(@"^/(demo/[a-z0-9-]+\.jpg|muzik/[a-z0-9-]+\.mp3)$")]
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
    public const int Surum = 2;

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
        klasik.KapakYolu = "/demo/g8.jpg";
        klasik.Galeri = galeri.Skip(4).Take(6).ToList();
        return [Temel("ornek", "sinematik", "altin", "Elif", "Can"), kemer, klasik];
    }
}

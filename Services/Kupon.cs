using System.Text.Json;
using System.Text.RegularExpressions;
using DavetiyeWeb.Models;

namespace DavetiyeWeb.Services;

/// <summary>İndirim kodu (Yönetim → İndirim kodları; App_Data/kuponlar.json).</summary>
public sealed class Kupon
{
    public string Kod { get; set; } = "";
    /// <summary>hepsi | klasik | imza | premium</summary>
    public string Paket { get; set; } = "hepsi";
    /// <summary>yuzde | tutar</summary>
    public string Tur { get; set; } = "yuzde";
    public decimal Deger { get; set; }
    /// <summary>Bu gün dahil geçerli (Türkiye saati). Boşsa süresiz.</summary>
    public DateTime? SonGun { get; set; }
    /// <summary>En fazla kaç siparişte kullanılır. Boşsa sınırsız.</summary>
    public int? Sinir { get; set; }
    public bool Aktif { get; set; } = true;
    /// <summary>Sitenin üstündeki duyuru şeridinde gösterilsin (aynı anda tek kod).</summary>
    public bool Duyur { get; set; }
    public DateTime Olusturma { get; set; }
}

public sealed class KuponDeposu(VeriYollari yollar, ILogger<KuponDeposu> log)
{
    private readonly Lock _kilit = new();
    private List<Kupon>? _liste;
    private string Dosya => Path.Combine(yollar.Kok, "kuponlar.json");

    /// <summary>Dönen liste paylaşılır: değiştirmeyin, yenisini kaydedin.</summary>
    public IReadOnlyList<Kupon> Hepsi()
    {
        lock (_kilit)
        {
            if (_liste is not null) return _liste;
            try { _liste = File.Exists(Dosya) ? JsonSerializer.Deserialize<List<Kupon>>(File.ReadAllText(Dosya)) : null; }
            catch (Exception ex) { log.LogError(ex, "kuponlar.json okunamadı; indirim kodu yok sayılıyor."); }
            return _liste ??= [];
        }
    }

    public Kupon? Bul(string? kod)
    {
        var k = KuponKurali.Normal(kod);
        return k.Length == 0 ? null : Hepsi().FirstOrDefault(x => x.Kod == k);
    }

    public void Kaydet(List<Kupon> liste)
    {
        lock (_kilit)
        {
            File.WriteAllText(Dosya + ".tmp", JsonSerializer.Serialize(liste, new JsonSerializerOptions { WriteIndented = true }));
            File.Move(Dosya + ".tmp", Dosya, overwrite: true);
            _liste = liste;
        }
    }
}

public static partial class KuponKurali
{
    [GeneratedRegex("^[A-Z0-9-]{3,20}$")] private static partial Regex KodDeseni();

    public static string Normal(string? kod) => (kod ?? "").Trim().ToUpperInvariant();
    public static bool GecerliKod(string kod) => KodDeseni().IsMatch(kod);

    /// <summary>Kodun kullanıldığı siparişler (ödenen + bekleyen). Ödenmeyip silinen siparişler hakkı geri verir.</summary>
    public static int Kullanim(IEnumerable<Davetiye> hepsi, string kod, string? haricId = null) =>
        hepsi.Count(d => d.MusteriOlusturdu && d.KuponKodu == kod && d.Id != haricId);

    public static int Odenen(IEnumerable<Davetiye> hepsi, string kod) =>
        hepsi.Count(d => d.MusteriOlusturdu && d.KuponKodu == kod && SelfServis.Odendi(d));

    public static bool SuresiDoldu(Kupon k) => k.SonGun is { } g && Gorunum.TurkiyeSaati().Date > g.Date;

    /// <summary>Kod bu pakette kullanılamıyorsa müşteriye gösterilecek neden; kullanılabiliyorsa null.</summary>
    public static string? Hata(Kupon? k, string paket, int kullanim)
    {
        if (k is null || !k.Aktif) return "Bu indirim kodu geçerli değil.";
        if (SuresiDoldu(k)) return "Bu indirim kodunun süresi doldu.";
        if (k.Sinir is { } s && kullanim >= s) return "Bu indirim kodunun kullanım hakkı doldu.";
        if (k.Paket != "hepsi" && k.Paket != paket) return $"Bu kod yalnızca {Stiller.PaketAdi(k.Paket)} paketinde geçerli.";
        return null;
    }

    public static decimal Indirim(Kupon k, decimal fiyat) =>
        Math.Clamp(k.Tur == "tutar" ? k.Deger : Math.Round(fiyat * k.Deger / 100m, 0, MidpointRounding.AwayFromZero), 0, fiyat);

    public static string Yazi(Kupon k) => k.Tur == "tutar" ? $"{Gorunum.Tl(k.Deger)} indirim" : $"%{k.Deger:0.##} indirim";

    /// <summary>
    /// Siparişin tutarını paket fiyatı ve indirim koduna göre yeniden hesaplar. Kod geçersizse indirimsiz fiyat yazılır ve neden döner.
    /// Daha önce uygulanmış kod sonradan durdurulsa ya da süresi/hakkı dolsa bile müşteride kalır (yalnızca paket uyumu yeniden denetlenir).
    /// </summary>
    public static string? Uygula(Davetiye d, decimal fiyat, string paket, string? kod, KuponDeposu kuponlar, IEnumerable<Davetiye> hepsi)
    {
        var onceki = d.KuponKodu;
        var oncekiIndirim = d.IndirimTutari;
        var n = Normal(kod);
        d.KuponKodu = "";
        d.IndirimTutari = 0;
        d.Ucret = fiyat;
        if (n.Length == 0) return null;
        var k = kuponlar.Bul(n);
        string? hata;
        if (n == onceki)
        {
            if (k is null) { d.KuponKodu = n; d.IndirimTutari = Math.Min(oncekiIndirim, fiyat); d.Ucret = fiyat - d.IndirimTutari; return null; }
            hata = k.Paket != "hepsi" && k.Paket != paket ? Hata(k, paket, 0) : null;
        }
        else hata = Hata(k, paket, k is null ? 0 : Kullanim(hepsi, k.Kod, d.Id));
        if (hata is not null) return hata;
        d.KuponKodu = k!.Kod;
        d.IndirimTutari = Indirim(k, fiyat);
        d.Ucret = fiyat - d.IndirimTutari;
        return null;
    }

    /// <summary>Duyuru şeridindeki kod ve kalan hakkı (sınır yoksa null). Gösterilecek kod yoksa null.</summary>
    public static (Kupon K, int? Kalan)? Duyuru(KuponDeposu kuponlar, IEnumerable<Davetiye> hepsi)
    {
        foreach (var k in kuponlar.Hepsi().Where(x => x.Duyur && x.Aktif && !SuresiDoldu(x)))
        {
            if (k.Sinir is not { } s) return (k, null);
            var kalan = s - Kullanim(hepsi, k.Kod);
            if (kalan > 0) return (k, kalan);
        }
        return null;
    }
}

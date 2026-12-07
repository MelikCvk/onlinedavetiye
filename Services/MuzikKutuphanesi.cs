using System.Text.Json;
using System.Text.RegularExpressions;
using DavetiyeWeb.Models;

namespace DavetiyeWeb.Services;

public sealed class KutuphaneMuzigi
{
    public string Id { get; set; } = "";
    public string Ad { get; set; } = "";
    public string Yol { get; set; } = "";
    public DateTime Tarih { get; set; }
}

/// <summary>
/// Panelden yüklenen şarkı kütüphanesi (App_Data/kutuphane, /kutuphane/ adresinden sunulur).
/// Davetiyenin süresi dolunca ya da müziği değişince bu dosyalar silinmez; yalnızca panelden silinir.
/// Seçim kodları: hazır müzikler kendi kodu ("kanon"), kütüphane "k-{id}".
/// </summary>
public sealed partial class MuzikKutuphanesi(VeriYollari yollar, DosyaYukleyici yukleyici)
{
    public const string WebYolu = "/kutuphane/";
    private readonly Lock _kilit = new();
    private List<KutuphaneMuzigi>? _liste;
    private string Dosya => Path.Combine(yollar.Kok, "kutuphane.json");
    public string Klasor { get { var k = Path.Combine(yollar.Kok, "kutuphane"); Directory.CreateDirectory(k); return k; } }

    public IReadOnlyList<KutuphaneMuzigi> Hepsi()
    {
        lock (_kilit) return Oku().OrderBy(m => m.Ad, StringComparer.Create(new System.Globalization.CultureInfo("tr-TR"), true)).ToList();
    }

    /// <summary>Formdaki seçenekler: önce hazır müzikler, sonra kütüphane.</summary>
    public IReadOnlyList<(string Kod, string Ad, string Yol, bool Hazir)> Secenekler() =>
        HazirMuzikler.Liste.Select(h => (h.Kod, h.Ad, h.Yol, true))
            .Concat(Hepsi().Select(m => ("k-" + m.Id, m.Ad, m.Yol, false))).ToList();

    public string? Yol(string? kod) => string.IsNullOrEmpty(kod) ? null : Secenekler().FirstOrDefault(s => s.Kod == kod).Yol;
    public string? Kod(string? yol) => string.IsNullOrEmpty(yol) ? null : Secenekler().FirstOrDefault(s => s.Yol == yol).Kod;

    public async Task<string?> EkleAsync(string ad, IFormFile dosya)
    {
        var (yol, hata) = await yukleyici.MuzikKaydetAsync(dosya);
        if (yol is null) return hata;
        var kaynak = yukleyici.DiskYolu(yol)!;
        var id = Guid.NewGuid().ToString("N")[..12];
        var dosyaAdi = id + Path.GetExtension(kaynak);
        File.Move(kaynak, Path.Combine(Klasor, dosyaAdi));
        lock (_kilit)
        {
            var l = Oku();
            l.Add(new KutuphaneMuzigi { Id = id, Ad = ad.Trim(), Yol = WebYolu + dosyaAdi, Tarih = Gorunum.TurkiyeSaati() });
            Yaz(l);
        }
        return null;
    }

    public void Sil(string id)
    {
        lock (_kilit)
        {
            var l = Oku();
            var m = l.FirstOrDefault(x => x.Id == id);
            if (m is null) return;
            l.Remove(m);
            Yaz(l);
            var ad = m.Yol[WebYolu.Length..];
            if (DosyaAdi().IsMatch(ad) && File.Exists(Path.Combine(Klasor, ad))) File.Delete(Path.Combine(Klasor, ad));
        }
    }

    public static bool KutuphaneYolu(string yol) => yol.StartsWith(WebYolu, StringComparison.Ordinal) && DosyaAdi().IsMatch(yol[WebYolu.Length..]);

    private List<KutuphaneMuzigi> Oku()
    {
        if (_liste is not null) return _liste;
        try { _liste = File.Exists(Dosya) ? JsonSerializer.Deserialize<List<KutuphaneMuzigi>>(File.ReadAllText(Dosya), DavetiyeDeposu.JsonSecenekleri) : null; }
        catch (JsonException) { _liste = null; }
        return _liste ??= [];
    }

    private void Yaz(List<KutuphaneMuzigi> l)
    {
        File.WriteAllText(Dosya + ".tmp", JsonSerializer.Serialize(l, DavetiyeDeposu.JsonSecenekleri));
        File.Move(Dosya + ".tmp", Dosya, overwrite: true);
        _liste = l;
    }

    [GeneratedRegex(@"^[0-9a-f]{12}\.(mp3|m4a)$")]
    private static partial Regex DosyaAdi();
}

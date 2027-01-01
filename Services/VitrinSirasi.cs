using System.Text.Json;
using DavetiyeWeb.Models;

namespace DavetiyeWeb.Services;

/// <summary>
/// Ana sayfa vitrininde tasarımların yeri: sıra numarası, "öne çıkar" ve "gizle" (Yönetim → Tasarım paketleri).
/// Yalnızca varsayılandan farklı ayarlar App_Data/vitrin-sirasi.json'da saklanır; dosya yoksa <see cref="EnIyiler"/> geçerlidir.
/// </summary>
public sealed class VitrinSirasiDeposu(VeriYollari yollar, ILogger<VitrinSirasiDeposu> log)
{
    /// <summary>Sira 0 = numarasız (otomatik). Gizli tasarım vitrinde görünmez; linki çalışmaya devam eder.</summary>
    public sealed record Ayar(int Sira = 0, bool One = false, bool Gizli = false);

    /// <summary>
    /// Varsayılan vitrin: kart görseli güçlü, en çok satan türlere yayılmış tasarımlar bu sırayla öne çıkar.
    /// Düğün ağırlıklı; nişan, kına, sünnet ve doğum günü de ilk satırlarda görünür. Aynı fotoğrafı kullanan tasarımlar yan yana gelmez.
    /// </summary>
    public static readonly string[] EnIyiler =
        ["sinematik", "araba", "arama", "yuzuk", "gece", "lale", "balon", "sehzade", "sampanya", "parti", "botanik", "bogaz"];

    private static readonly Ayar Bos = new();
    private static readonly Ayar Emekliye = new(0, false, true);

    public static Ayar Varsayilan(string? stil)
    {
        if (Stiller.Emekli(stil) || Stiller.Hazirlaniyor(stil)) return Emekliye;
        var i = Array.IndexOf(EnIyiler, stil);
        return i < 0 ? Bos : new(i + 1, true);
    }

    /// <summary>Panelden gelen sıra numarası: 1–999, boş ya da geçersizse 0 (otomatik).</summary>
    public static int SiraNo(string? deger) => int.TryParse(deger, out var n) && n > 0 ? Math.Min(n, 999) : 0;

    /// <summary>Sıralama anahtarı: önce öne çıkanlar, sonra numaralılar (küçük önce), sonra diğerleri.</summary>
    public static (int, int) Anahtar(Ayar a) => (a.One ? 0 : 1, a.Sira > 0 ? a.Sira : int.MaxValue);

    private readonly Lock _kilit = new();
    private Dictionary<string, Ayar>? _ayarlar;
    private string Dosya => Path.Combine(yollar.Kok, "vitrin-sirasi.json");

    private Dictionary<string, Ayar> Ayarlar()
    {
        lock (_kilit)
        {
            if (_ayarlar is not null) return _ayarlar;
            _ayarlar = [];
            try
            {
                if (File.Exists(Dosya))
                    foreach (var (kod, a) in JsonSerializer.Deserialize<Dictionary<string, Ayar>>(File.ReadAllText(Dosya)) ?? [])
                        if (Stiller.Var(kod) && a is not null) _ayarlar[kod] = a with { Sira = Math.Clamp(a.Sira, 0, 999) };
            }
            catch (Exception ex) { log.LogError(ex, "vitrin-sirasi.json okunamadı; varsayılan vitrin sırası kullanılıyor."); }
            return _ayarlar;
        }
    }

    /// <summary>Tasarımın vitrin ayarı: panelde değiştirildiyse o, değilse varsayılan.</summary>
    public Ayar Oku(string? stil) => stil is not null && Ayarlar().TryGetValue(stil, out var a) ? a : Varsayilan(stil);

    /// <summary>Tüm tasarımların ayarını kaydeder; varsayılanla aynı olanlar saklanmaz (boş liste = varsayılana dön).</summary>
    public void Kaydet(IReadOnlyDictionary<string, Ayar> ayarlar)
    {
        var yeni = ayarlar
            .Where(x => Stiller.Var(x.Key) && x.Value != Varsayilan(x.Key))
            .ToDictionary(x => x.Key, x => x.Value);
        lock (_kilit)
        {
            File.WriteAllText(Dosya + ".tmp", JsonSerializer.Serialize(yeni, new JsonSerializerOptions { WriteIndented = true }));
            File.Move(Dosya + ".tmp", Dosya, overwrite: true);
            _ayarlar = yeni;
        }
    }
}

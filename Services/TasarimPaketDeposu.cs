using System.Text.Json;
using DavetiyeWeb.Models;

namespace DavetiyeWeb.Services;

/// <summary>
/// Tasarımların vitrinde hangi pakette (Klasik / İmza / Premium) görüneceği. Yalnızca varsayılandan farklı
/// seçimler App_Data/tasarim-paketleri.json'da saklanır; dosya yoksa <see cref="Stiller.Paket"/> geçerlidir.
/// </summary>
public sealed class TasarimPaketDeposu(VeriYollari yollar, ILogger<TasarimPaketDeposu> log)
{
    public static readonly string[] Paketler = ["klasik", "imza", "premium"];

    private readonly Lock _kilit = new();
    private Dictionary<string, string>? _secimler;
    private string Dosya => Path.Combine(yollar.Kok, "tasarim-paketleri.json");

    private Dictionary<string, string> Secimler()
    {
        lock (_kilit)
        {
            if (_secimler is not null) return _secimler;
            _secimler = [];
            try
            {
                if (File.Exists(Dosya))
                    foreach (var (kod, paket) in JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(Dosya)) ?? [])
                        if (Stiller.Var(kod) && Paketler.Contains(paket)) _secimler[kod] = paket;
            }
            catch (Exception ex) { log.LogError(ex, "tasarim-paketleri.json okunamadı; varsayılan paketler kullanılıyor."); }
            return _secimler;
        }
    }

    /// <summary>Tasarımın vitrindeki paketi: panelde seçildiyse o, değilse varsayılan.</summary>
    public string Paket(string? stil) => stil is not null && Secimler().TryGetValue(stil, out var p) ? p : Stiller.Paket(stil);

    /// <summary>Panelden gelen tüm seçimleri kaydeder; varsayılanla aynı olanlar saklanmaz.</summary>
    public void Kaydet(IReadOnlyDictionary<string, string> secimler)
    {
        var yeni = secimler
            .Where(x => Stiller.Var(x.Key) && Paketler.Contains(x.Value) && x.Value != Stiller.Paket(x.Key))
            .ToDictionary(x => x.Key, x => x.Value);
        lock (_kilit)
        {
            File.WriteAllText(Dosya + ".tmp", JsonSerializer.Serialize(yeni, new JsonSerializerOptions { WriteIndented = true }));
            File.Move(Dosya + ".tmp", Dosya, overwrite: true);
            _secimler = yeni;
        }
    }
}

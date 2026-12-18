using System.Collections.Concurrent;
using System.Text.Json;
using DavetiyeWeb.Models;

namespace DavetiyeWeb.Services;

/// <summary>"Bilgi al" talepleri (App_Data/talepler.json). Basit IP sınırıyla kötüye kullanım engellenir.</summary>
public sealed class TalepDeposu
{
    private readonly string _dosya;
    private readonly Lock _kilit = new();
    private List<Talep> _liste;
    private readonly ConcurrentDictionary<string, List<DateTime>> _ipler = new();

    public TalepDeposu(VeriYollari yollar, ILogger<TalepDeposu> log)
    {
        _dosya = Path.Combine(yollar.Kok, "talepler.json");
        List<Talep>? okunan = null;
        if (File.Exists(_dosya))
        {
            try { okunan = JsonSerializer.Deserialize<List<Talep>>(File.ReadAllText(_dosya), DavetiyeDeposu.JsonSecenekleri); }
            catch (JsonException ex) { log.LogError(ex, "talepler.json okunamadı."); }
        }
        // Talepler en fazla 2 yıl saklanır (KVKK aydınlatma metninde belirtilen süre)
        _liste = (okunan ?? []).Where(t => t.Zaman > DateTime.UtcNow.AddYears(-2)).ToList();
    }

    public IReadOnlyList<Talep> Hepsi() => Volatile.Read(ref _liste).OrderByDescending(t => t.Zaman).ToList();
    public int Okunmamis => Volatile.Read(ref _liste).Count(t => !t.Okundu);
    public Talep? Bul(string? id) => string.IsNullOrEmpty(id) ? null : Volatile.Read(ref _liste).FirstOrDefault(t => t.Id == id);

    /// <summary>Aynı IP'den 10 dakikada en fazla 5 talep.</summary>
    public bool IzinVar(string? ip)
    {
        var anahtar = ip ?? "?";
        var simdi = DateTime.UtcNow;
        var liste = _ipler.GetOrAdd(anahtar, _ => []);
        lock (liste)
        {
            liste.RemoveAll(z => simdi - z > TimeSpan.FromMinutes(10));
            if (liste.Count >= 5) return false;
            liste.Add(simdi);
            return true;
        }
    }

    public void Ekle(Talep t) => Degistir(l => l.Prepend(t).Where(x => x.Zaman > DateTime.UtcNow.AddYears(-2)).Take(2000).ToList());
    public void Isaretle(string id, bool okundu) => Degistir(l => { foreach (var t in l.Where(t => t.Id == id)) t.Okundu = okundu; return l; });
    public void TumunuOku() => Degistir(l => { foreach (var t in l) t.Okundu = true; return l; });
    public void Sil(string id) => Degistir(l => l.Where(t => t.Id != id).ToList());

    private void Degistir(Func<List<Talep>, List<Talep>> islem)
    {
        lock (_kilit)
        {
            var yeni = islem([.. _liste]);
            File.WriteAllText(_dosya + ".tmp", JsonSerializer.Serialize(yeni, DavetiyeDeposu.JsonSecenekleri));
            File.Move(_dosya + ".tmp", _dosya, overwrite: true);
            Volatile.Write(ref _liste, yeni);
        }
    }
}

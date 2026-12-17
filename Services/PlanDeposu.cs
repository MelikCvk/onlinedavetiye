using System.Collections.Concurrent;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace DavetiyeWeb.Services;

/// <summary>Davet sahibinin kendi planı: masa düzeni ve masraf defteri. App_Data/plan/{davetiyeId}.json</summary>
public sealed class DavetPlani
{
    /// <summary>Her kayıtta bir artar; iki cihazdan aynı anda düzenlemede eski verinin üzerine yazılmasını önler.</summary>
    public int Surum { get; set; }
    public List<Masa> Masalar { get; set; } = [];
    public decimal Butce { get; set; }
    public List<MasrafKalemi> Masraflar { get; set; } = [];
    public DateTime? Guncelleme { get; set; }
}

public sealed class Masa
{
    public string Id { get; set; } = "";
    public string Ad { get; set; } = "";
    public int Kapasite { get; set; } = 10;
    public List<MasaMisafiri> Misafirler { get; set; } = [];
}

public sealed class MasaMisafiri
{
    /// <summary>LCV yanıtından geldiyse yanıtın kimliği; elle eklendiyse boş.</summary>
    public string? YanitId { get; set; }
    public string Ad { get; set; } = "";
    public int Kisi { get; set; } = 1;
}

public sealed class MasrafKalemi
{
    public string Id { get; set; } = "";
    public string Ad { get; set; } = "";
    public string Kategori { get; set; } = "";
    public decimal Tutar { get; set; }
    public decimal Odenen { get; set; }
    public string Not { get; set; } = "";
}

public enum PlanKayitSonucu { Tamam, Cakisma }

public sealed partial class PlanDeposu(VeriYollari yollar)
{
    public const int AzamiMasa = 150, AzamiMasaMisafiri = 80, AzamiMasraf = 400, AzamiKisi = 20, AzamiKapasite = 100;
    public const decimal AzamiTutar = 100_000_000m;
    public static readonly string[] Kategoriler =
        ["Mekân", "Yemek & pasta", "Kıyafet", "Fotoğraf & video", "Müzik & eğlence", "Süsleme & çiçek", "Davetiye & hediyelik", "Takı", "Ulaşım", "Konaklama", "Diğer"];

    private readonly ConcurrentDictionary<string, Lock> _kilitler = new();

    private string Dosya(string davetiyeId) => Path.Combine(yollar.PlanKlasoru, davetiyeId + ".json");

    public DavetPlani Oku(string davetiyeId)
    {
        lock (_kilitler.GetOrAdd(davetiyeId, _ => new Lock()))
        {
            var f = Dosya(davetiyeId);
            if (!File.Exists(f)) return new DavetPlani();
            try { return JsonSerializer.Deserialize<DavetPlani>(File.ReadAllText(f), DavetiyeDeposu.JsonSecenekleri) ?? new DavetPlani(); }
            catch (JsonException) { return new DavetPlani(); }
        }
    }

    /// <summary>Gelen planı temizleyip kaydeder. Gönderenin sürümü güncel değilse kaydetmez ve güncel planı döndürür.</summary>
    public (PlanKayitSonucu Sonuc, DavetPlani Plan) Kaydet(string davetiyeId, DavetPlani gelen)
    {
        lock (_kilitler.GetOrAdd(davetiyeId, _ => new Lock()))
        {
            var mevcut = Oku(davetiyeId);
            if (gelen.Surum != mevcut.Surum) return (PlanKayitSonucu.Cakisma, mevcut);

            var temiz = Temizle(gelen);
            temiz.Surum = mevcut.Surum + 1;
            temiz.Guncelleme = Gorunum.TurkiyeSaati();
            var f = Dosya(davetiyeId);
            var gecici = f + ".tmp";
            File.WriteAllText(gecici, JsonSerializer.Serialize(temiz, DavetiyeDeposu.JsonSecenekleri));
            File.Move(gecici, f, overwrite: true);
            return (PlanKayitSonucu.Tamam, temiz);
        }
    }

    private static DavetPlani Temizle(DavetPlani p)
    {
        var sonuc = new DavetPlani { Butce = Para(p.Butce) };
        var idler = new HashSet<string>();
        foreach (var m in (p.Masalar ?? []).Where(m => m is not null).Take(AzamiMasa))
        {
            var masa = new Masa
            {
                Id = Kimlik(m.Id, idler),
                Ad = Metin(m.Ad, 40) is { Length: > 0 } masaAdi ? masaAdi : $"Masa {sonuc.Masalar.Count + 1}",
                Kapasite = Math.Clamp(m.Kapasite, 1, AzamiKapasite)
            };
            foreach (var g in (m.Misafirler ?? []).Where(g => g is not null).Take(AzamiMasaMisafiri))
            {
                var ad = Metin(g.Ad, 60);
                if (ad.Length == 0) continue;
                var yid = g.YanitId is { } y && KimlikDeseni().IsMatch(y) ? y : null;
                masa.Misafirler.Add(new MasaMisafiri { YanitId = yid, Ad = ad, Kisi = Math.Clamp(g.Kisi, 1, AzamiKisi) });
            }
            sonuc.Masalar.Add(masa);
        }
        foreach (var k in (p.Masraflar ?? []).Where(k => k is not null).Take(AzamiMasraf))
        {
            var ad = Metin(k.Ad, 80);
            if (ad.Length == 0) continue;
            var tutar = Para(k.Tutar);
            sonuc.Masraflar.Add(new MasrafKalemi
            {
                Id = Kimlik(k.Id, idler),
                Ad = ad,
                Kategori = Kategoriler.Contains(k.Kategori) ? k.Kategori : "Diğer",
                Tutar = tutar,
                Odenen = Para(k.Odenen),
                Not = Metin(k.Not, 200)
            });
        }
        return sonuc;
    }

    private static decimal Para(decimal d) => Math.Round(Math.Clamp(d, 0, AzamiTutar), 2);

    private static string Metin(string? s, int azami)
    {
        if (string.IsNullOrWhiteSpace(s)) return "";
        var t = new string(s.Where(c => !char.IsControl(c)).ToArray()).Trim();
        return t.Length > azami ? t[..azami].Trim() : t;
    }

    private static string Kimlik(string? id, HashSet<string> kullanilan)
    {
        var k = id is not null && KimlikDeseni().IsMatch(id) && !kullanilan.Contains(id) ? id : Guid.NewGuid().ToString("N")[..12];
        kullanilan.Add(k);
        return k;
    }

    [GeneratedRegex("^[a-zA-Z0-9_-]{1,40}$")]
    private static partial Regex KimlikDeseni();
}

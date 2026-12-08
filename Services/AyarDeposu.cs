using System.Text.Json;

namespace DavetiyeWeb.Services;

/// <summary>Panel ayarları (App_Data/ayarlar.json).</summary>
public sealed class Ayarlar
{
    /// <summary>Süresi dolan davetiye: "pasif" (link kalır, yeniden kullanılabilir) ya da "sil" (kayıt tamamen silinir).</summary>
    public string SureDolunca { get; set; } = "pasif";

    /// <summary>Tanıtım sayfasındaki WhatsApp butonlarının numarası (yalnızca rakam, ülke koduyla: 905xxxxxxxxx). Boşsa iletişim sayfasına gider.</summary>
    public string WhatsApp { get; set; } = "";
}

public sealed class AyarDeposu(VeriYollari yollar)
{
    private readonly Lock _kilit = new();
    private Ayarlar? _ayarlar;
    private string Dosya => Path.Combine(yollar.Kok, "ayarlar.json");

    public Ayarlar Oku()
    {
        lock (_kilit)
        {
            if (_ayarlar is not null) return _ayarlar;
            try { _ayarlar = File.Exists(Dosya) ? JsonSerializer.Deserialize<Ayarlar>(File.ReadAllText(Dosya), DavetiyeDeposu.JsonSecenekleri) : null; }
            catch (JsonException) { _ayarlar = null; }
            return _ayarlar ??= new Ayarlar();
        }
    }

    public void Kaydet(Ayarlar a)
    {
        lock (_kilit)
        {
            File.WriteAllText(Dosya + ".tmp", JsonSerializer.Serialize(a, DavetiyeDeposu.JsonSecenekleri));
            File.Move(Dosya + ".tmp", Dosya, overwrite: true);
            _ayarlar = a;
        }
    }
}

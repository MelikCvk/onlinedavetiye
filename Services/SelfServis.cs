using System.Text.Json;
using DavetiyeWeb.Models;

namespace DavetiyeWeb.Services;

/// <summary>Havale/EFT hesabı (sipariş sayfasında gösterilir).</summary>
public sealed class BankaHesabi
{
    public string Banka { get; set; } = "";
    public string AliciAdi { get; set; } = "";
    public string Iban { get; set; } = "";
}

/// <summary>Self-servis sipariş ve ödeme ayarları (App_Data/odeme.json; Yönetim → Ödeme ve sipariş).</summary>
public sealed class OdemeAyarlari
{
    public const string VarsayilanNot = "Açıklama kısmına sipariş numaranızı yazın. Ödemeniz onaylanınca davetiyeniz yayına alınır ve linkiniz bu sayfada görünür.";

    /// <summary>Müşteri siteden kendi davetiyesini oluşturabilsin (en az bir IBAN da gerekir).</summary>
    public bool SelfServisAcik { get; set; }
    public List<BankaHesabi> Hesaplar { get; set; } = [];
    /// <summary>Sipariş sayfasında hesapların altındaki not.</summary>
    public string Not { get; set; } = VarsayilanNot;
    /// <summary>Sipariş sayfasında "Dekontu WhatsApp'tan gönder" düğmesi (sitede WhatsApp numarası varsa).</summary>
    public bool DekontWhatsApp { get; set; } = true;

    /// <summary>Açık ve en az bir hesap girilmiş: müşteri sipariş verebilir.</summary>
    public bool Hazir => SelfServisAcik && Hesaplar.Any(h => h.Iban.Length > 0);
}

/// <summary>Ödeme ayarlarını okur/yazar. Dönen nesne paylaşılır: değiştirmeyin, yenisini kaydedin.</summary>
public sealed class OdemeDeposu(VeriYollari yollar, ILogger<OdemeDeposu> log)
{
    private readonly Lock _kilit = new();
    private OdemeAyarlari? _ayar;
    private string Dosya => Path.Combine(yollar.Kok, "odeme.json");

    public OdemeAyarlari Oku()
    {
        lock (_kilit)
        {
            if (_ayar is not null) return _ayar;
            try { _ayar = File.Exists(Dosya) ? JsonSerializer.Deserialize<OdemeAyarlari>(File.ReadAllText(Dosya)) : null; }
            catch (Exception ex) { log.LogError(ex, "odeme.json okunamadı; self-servis kapalı sayılıyor."); }
            return _ayar ??= new OdemeAyarlari();
        }
    }

    public void Kaydet(OdemeAyarlari a)
    {
        lock (_kilit)
        {
            File.WriteAllText(Dosya + ".tmp", JsonSerializer.Serialize(a, new JsonSerializerOptions { WriteIndented = true }));
            File.Move(Dosya + ".tmp", Dosya, overwrite: true);
            _ayar = a;
        }
    }
}

/// <summary>Aynı IP'den bir saatte verilebilecek yeni sipariş sınırı.</summary>
public sealed class SiparisSiniri() : IpSiniri(6);

/// <summary>Aynı IP'den bir saatte sipariş düzenleyicisine yüklenebilecek fotoğraf sınırı.</summary>
public sealed class YuklemeSiniri() : IpSiniri(40);

public static class SelfServis
{
    /// <summary>Paketin fiyatı: Site içeriği → Paketler'deki yazıdan (ör. "₺1.490" → 1490). Fiyat yazılmamışsa null.</summary>
    public static decimal? Fiyat(SiteIcerik s, string paket)
    {
        var p = s.Paketler.FirstOrDefault(x => Vitrin.PaketKodu(x.Ad) == paket);
        if (p is null) return null;
        var tam = new string(p.Fiyat.Split(',')[0].Where(char.IsAsciiDigit).ToArray());
        return decimal.TryParse(tam, out var f) && f > 0 ? f : null;
    }

    /// <summary>Gizli anahtarı sabit sürede karşılaştırır.</summary>
    public static bool AnahtarDogru(Davetiye d, string? anahtar) =>
        !string.IsNullOrEmpty(anahtar) && System.Security.Cryptography.CryptographicOperations.FixedTimeEquals(
            System.Text.Encoding.UTF8.GetBytes(d.SahipAnahtari), System.Text.Encoding.UTF8.GetBytes(anahtar));

    public static string SiparisLinki(Davetiye d) => $"/siparis/{d.Id}?a={Uri.EscapeDataString(d.SahipAnahtari)}";

    /// <summary>Müşterinin ödemesi tamamlandı mı (panelde "Ödendi" denince).</summary>
    public static bool Odendi(Davetiye d) => d.Ucret > 0 && d.Odenen >= d.Ucret;
}

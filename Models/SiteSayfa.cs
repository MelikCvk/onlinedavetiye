namespace DavetiyeWeb.Models;

/// <summary>Yönetim panelinden oluşturulan ek sayfa (Hakkımızda, İletişim, KVKK…). Adresi: /sayfa/{Kod}.</summary>
public sealed class SiteSayfa
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N")[..10];
    public string Baslik { get; set; } = "";
    public string Kod { get; set; } = "";
    /// <summary>Başlığın üstündeki küçük etiket.</summary>
    public string UstBaslik { get; set; } = "";
    /// <summary>Başlığın altındaki kısa açıklama; Google açıklaması olarak da kullanılır.</summary>
    public string Ozet { get; set; } = "";
    /// <summary>Basit biçimli metin: "## Başlık", "- madde", **kalın**, *italik*, [yazı](adres).</summary>
    public string Icerik { get; set; } = "";
    public string? GorselYolu { get; set; }
    public bool Yayinda { get; set; } = true;
    public bool UstMenude { get; set; }
    public bool AltBilgide { get; set; } = true;
    public bool IletisimKutusu { get; set; }
    public bool PaketlerGoster { get; set; }
    public int Sira { get; set; }
    public DateTime Guncelleme { get; set; } = DateTime.UtcNow;
}

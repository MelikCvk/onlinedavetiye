namespace DavetiyeWeb.Models;

/// <summary>Tanıtım sitesindeki "Bilgi al" formundan gelen talep.</summary>
public sealed class Talep
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N")[..12];
    public string AdSoyad { get; set; } = "";
    public string Telefon { get; set; } = "";
    public string Eposta { get; set; } = "";
    public string DavetTuru { get; set; } = "";
    public string Tarih { get; set; } = "";
    public string Mesaj { get; set; } = "";
    /// <summary>Talebin geldiği sayfa (ör. /sayfa/iletisim).</summary>
    public string Kaynak { get; set; } = "";
    public DateTime Zaman { get; set; } = DateTime.UtcNow;
    public bool Okundu { get; set; }
}

using Microsoft.AspNetCore.Html;

namespace DavetiyeWeb.Services;

/// <summary>Sitede ve yönetim panelinde seçilebilen çizgi ikonlar (24×24).</summary>
public static class Ikonlar
{
    public static readonly IReadOnlyList<(string Kod, string Ad, string Yol)> Liste =
    [
        ("iade", "Kutu / iade", "<path d=\"M20.5 7.5 12 3 3.5 7.5v9L12 21l8.5-4.5z\"/><path d=\"m3.5 7.5 8.5 4.5 8.5-4.5M12 12v9\"/>"),
        ("qr", "QR kod", "<rect x=\"3.5\" y=\"3.5\" width=\"6.5\" height=\"6.5\" rx=\"1.2\"/><rect x=\"14\" y=\"3.5\" width=\"6.5\" height=\"6.5\" rx=\"1.2\"/><rect x=\"3.5\" y=\"14\" width=\"6.5\" height=\"6.5\" rx=\"1.2\"/><path d=\"M14 14h2.5v2.5H14zM18 14h2.5M14 20.5h2.5M18.5 17.5v3h2\"/>"),
        ("davetiye", "Davetiye", "<path d=\"M3.5 9.5v9.5a1.5 1.5 0 0 0 1.5 1.5h14a1.5 1.5 0 0 0 1.5-1.5V9.5\"/><path d=\"m3.5 9.5 8.5-6 8.5 6\"/><path d=\"M12 17s-3.2-1.9-3.2-4.2a1.7 1.7 0 0 1 3.2-.8 1.7 1.7 0 0 1 3.2.8c0 2.3-3.2 4.2-3.2 4.2z\"/>"),
        ("pos", "Kasa ekranı", "<rect x=\"3\" y=\"3.5\" width=\"18\" height=\"12\" rx=\"2\"/><path d=\"M8 20.5h8M12 15.5v5M7 8h6M7 11h3.5\"/><path d=\"M16 8.5h1.5\"/>"),
        ("takvim", "Takvim / randevu", "<rect x=\"3.5\" y=\"5\" width=\"17\" height=\"15.5\" rx=\"2\"/><path d=\"M3.5 10h17M8 3v4M16 3v4\"/>"),
        ("grafik", "Grafik / rapor", "<path d=\"M4 20.5h16M6.5 20.5v-7M11 20.5V6M15.5 20.5v-10M20 20.5V9\"/>"),
        ("magaza", "Mağaza", "<path d=\"M4 9.5 5.5 4h13L20 9.5M4 9.5h16M4 9.5v10.5h16V9.5M9.5 20v-6h5v6\"/>"),
        ("sepet", "Sepet / sipariş", "<path d=\"M3 4h2.5l2.2 11h10.8L21 7.5H6.4\"/><circle cx=\"9.5\" cy=\"19.5\" r=\"1.3\"/><circle cx=\"17\" cy=\"19.5\" r=\"1.3\"/>"),
        ("kisi", "Müşteri / kişi", "<circle cx=\"12\" cy=\"8\" r=\"4\"/><path d=\"M4.5 20.5a7.5 7.5 0 0 1 15 0\"/>"),
        ("simsek", "Şimşek / hız", "<path d=\"M13 2 4 14h7l-1 8 9-12h-7z\"/>"),
        ("cihaz", "Telefon", "<rect x=\"7\" y=\"2.5\" width=\"10\" height=\"19\" rx=\"2.5\"/><path d=\"M11 18h2\"/>"),
        ("kalkan", "Kalkan / güvenlik", "<path d=\"M12 3 4.5 6v6c0 4.7 3.2 7.9 7.5 9 4.3-1.1 7.5-4.3 7.5-9V6z\"/><path d=\"m9 12 2 2 4-4\"/>"),
        ("sohbet", "Sohbet / destek", "<path d=\"M21 12a8.5 8.5 0 0 1-12.6 7.4L3.5 20.5l1.2-4.6A8.5 8.5 0 1 1 21 12z\"/><path d=\"M8.5 11h.01M12 11h.01M15.5 11h.01\"/>"),
        ("bulut", "Bulut", "<path d=\"M7 18.5a4.5 4.5 0 0 1-.5-9 6 6 0 0 1 11.6 1.6A3.8 3.8 0 0 1 17.5 18.5z\"/>"),
        ("kalp", "Kalp", "<path d=\"M12 20s-7.5-4.6-7.5-10.2A4.3 4.3 0 0 1 12 7.3a4.3 4.3 0 0 1 7.5 2.5C19.5 15.4 12 20 12 20z\"/>"),
        ("muzik", "Müzik", "<path d=\"M9 18V5l11-2v13\"/><circle cx=\"6.5\" cy=\"18\" r=\"2.5\"/><circle cx=\"17.5\" cy=\"16\" r=\"2.5\"/>"),
        ("liste", "Liste", "<path d=\"M9 6h11M9 12h11M9 18h11\"/><path d=\"M4.5 6h.01M4.5 12h.01M4.5 18h.01\"/>"),
        ("goz", "Göz / önizle", "<path d=\"M2.5 12S6 5 12 5s9.5 7 9.5 7-3.5 7-9.5 7S2.5 12 2.5 12z\"/><circle cx=\"12\" cy=\"12\" r=\"3\"/>"),
        ("kopya", "Kopyala", "<rect x=\"8\" y=\"8\" width=\"12.5\" height=\"12.5\" rx=\"2\"/><path d=\"M16 8V5.5A2 2 0 0 0 14 3.5H5.5a2 2 0 0 0-2 2V14a2 2 0 0 0 2 2H8\"/>"),
        ("arti", "Ekle", "<path d=\"M12 5v14M5 12h14\"/>"),
        ("tik", "Onay", "<path d=\"M4 12.5 9 17.5 20 6.5\"/>"),
        ("kamera", "Kamera / albüm", "<path d=\"M4 8.5A1.5 1.5 0 0 1 5.5 7h2.2l1.4-2h5.8l1.4 2h2.2A1.5 1.5 0 0 1 20 8.5v9a1.5 1.5 0 0 1-1.5 1.5h-13A1.5 1.5 0 0 1 4 17.5z\"/><circle cx=\"12\" cy=\"12.5\" r=\"3.5\"/>"),
        ("saat", "Saat / geri sayım", "<circle cx=\"12\" cy=\"13\" r=\"8\"/><path d=\"M12 9v4l2.5 2.5M9 3h6\"/>"),
        ("hediye", "Hediye", "<rect x=\"3.5\" y=\"7\" width=\"17\" height=\"13\" rx=\"2\"/><path d=\"M3.5 11h17M12 7v13M12 7c-2-3-6-3-6-.5S10 7 12 7zm0 0c2-3 6-3 6-.5S14 7 12 7z\"/>"),
        ("baglanti", "Bağlantı / link", "<path d=\"M10 14a4 4 0 0 0 5.7 0l3-3a4 4 0 0 0-5.7-5.7l-1 1M14 10a4 4 0 0 0-5.7 0l-3 3a4 4 0 0 0 5.7 5.7l1-1\"/>"),
        ("konum", "Konum", "<path d=\"M12 21s7-6.2 7-11.5a7 7 0 1 0-14 0C5 14.8 12 21 12 21z\"/><circle cx=\"12\" cy=\"9.5\" r=\"2.5\"/>"),
        ("yildiz", "Yıldız", "<path d=\"m12 3 2.7 5.6 6.1.9-4.4 4.3 1 6.1L12 17l-5.4 2.9 1-6.1-4.4-4.3 6.1-.9z\"/>")
    ];

    public static readonly IReadOnlyDictionary<string, string> Yollar = Liste.ToDictionary(i => i.Kod, i => i.Yol);

    public static bool Var(string? kod) => kod is not null && Yollar.ContainsKey(kod);

    /// <summary>Çizgi ikonu SVG olarak verir (renk: currentColor).</summary>
    public static IHtmlContent Svg(string? kod, string? sinif = null) =>
        new HtmlString("<svg viewBox=\"0 0 24 24\"" + (sinif is null ? "" : " class=\"" + sinif + "\"") +
                       " aria-hidden=\"true\">" + (kod is not null && Yollar.TryGetValue(kod, out var yol) ? yol : Yollar["yildiz"]) + "</svg>");

    // Sabit arayüz ikonları
    public const string OkYolu = "<path d=\"M5 12h14m-6-6 6 6-6 6\"/>";
    public const string TikYolu = "<path d=\"m5.5 12.5 4 4 9-9\"/>";
    public const string WhatsappYolu = "<path d=\"M21 12a8.5 8.5 0 0 1-12.6 7.4L3.5 20.5l1.2-4.6A8.5 8.5 0 1 1 21 12z\"/><path d=\"M9 9.5c.3 2.2 2.3 4.2 4.5 4.5\"/>";
    public const string TelefonYolu = "<path d=\"M5 3.5h3.5l2 5-2.4 1.5a11 11 0 0 0 5.9 5.9l1.5-2.4 5 2V19a2 2 0 0 1-2 2A17 17 0 0 1 3 5.5a2 2 0 0 1 2-2z\"/>";
    public const string EpostaYolu = "<rect x=\"3\" y=\"5\" width=\"18\" height=\"14\" rx=\"2\"/><path d=\"m3.5 7 8.5 6 8.5-6\"/>";
    public const string AdresYolu = "<path d=\"M12 21s7-6.2 7-11.5a7 7 0 1 0-14 0C5 14.8 12 21 12 21z\"/><circle cx=\"12\" cy=\"9.5\" r=\"2.5\"/>";

    public static IHtmlContent Sabit(string yol) => new HtmlString("<svg viewBox=\"0 0 24 24\" aria-hidden=\"true\">" + yol + "</svg>");
}

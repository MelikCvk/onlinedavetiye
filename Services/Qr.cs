using System.Text;
using QRCoder;

namespace DavetiyeWeb.Services;

/// <summary>Davetiye linki için QR kod (dış servis kullanmadan, sunucuda üretilir).</summary>
public static class Qr
{
    private static QRCodeData Veri(string metin)
    {
        using var uretici = new QRCodeGenerator();
        return uretici.CreateQrCode(metin, QRCodeGenerator.ECCLevel.Q);
    }

    /// <summary>Ekranda ve baskıda keskin görünen SVG (kenar boşluklu).</summary>
    public static string Svg(string metin, string renk = "#1d1712")
    {
        using var veri = Veri(metin);
        var m = veri.ModuleMatrix; // sessiz bölge (4 modül) dahil
        var n = m.Count;
        var yol = new StringBuilder();
        for (var y = 0; y < n; y++)
        for (var x = 0; x < n; x++)
            if (m[y][x]) yol.Append('M').Append(x).Append(' ').Append(y).Append("h1v1h-1z");
        return $"<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 {n} {n}\" shape-rendering=\"crispEdges\" role=\"img\" aria-label=\"Davetiye QR kodu\"><rect width=\"{n}\" height=\"{n}\" fill=\"#fff\" stroke=\"none\"/><path fill=\"{renk}\" stroke=\"none\" d=\"{yol}\"/></svg>";
    }

    /// <summary>Baskı için yüksek çözünürlüklü PNG.</summary>
    public static byte[] Png(string metin, int modulPiksel = 32)
    {
        using var veri = Veri(metin);
        using var png = new PngByteQRCode(veri);
        return png.GetGraphic(modulPiksel, [0x1d, 0x17, 0x12, 0xff], [0xff, 0xff, 0xff, 0xff], true);
    }
}

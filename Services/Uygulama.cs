using System.Text.Json;

namespace DavetiyeWeb.Services;

/// <summary>
/// Yönetim paneli ana ekrana eklenebilen bir uygulama (PWA): bildirim (manifest), simgeler ve
/// iPhone/iPad açılış görselleri. Görseller wwwroot/uygulama altında, ön adı <see cref="Gorsel"/>.
/// </summary>
public static class Uygulama
{
    public const string Kod = "yonetim";
    public const string Gorsel = "davetiye";
    public const string Ad = "Online Davetiye Yönetim";
    public const string KisaAd = "Davetiye";
    public const string Slogan = "Davetiyeleriniz, cebinizde";
    public const string ManifestAdresi = "/yonetim/uygulama.webmanifest";
    /// <summary>Android açılış ekranının zemini.</summary>
    private const string Zemin = "#1d1712";
    /// <summary>Durum çubuğu: panelin koyu üst çubuğuyla aynı.</summary>
    private const string Tema = "#1d1712";

    private static readonly (int G, int Y, int Oran)[] Iphone =
        [(440, 956, 3), (420, 912, 3), (402, 874, 3), (430, 932, 3), (393, 852, 3), (428, 926, 3), (390, 844, 3), (375, 812, 3), (414, 896, 3), (414, 896, 2), (414, 736, 3), (375, 667, 2), (320, 568, 2)];
    private static readonly (int G, int Y, int Oran)[] Ipad =
        [(1032, 1376, 2), (1024, 1366, 2), (834, 1210, 2), (834, 1194, 2), (834, 1112, 2), (820, 1180, 2), (810, 1080, 2), (768, 1024, 2), (744, 1133, 2)];

    /// <summary>Yönetim sayfaları (giriş ve kurulum dahil) uygulamanın parçasıdır.</summary>
    public static bool Kapsar(PathString yol) => yol.StartsWithSegments("/yonetim");

    public static string Manifest()
    {
        const string simge = "/uygulama/" + Gorsel;
        return JsonSerializer.Serialize(new
        {
            id = "/yonetim",
            name = Ad,
            short_name = KisaAd,
            description = Slogan,
            lang = "tr",
            start_url = "/yonetim?kaynak=uygulama",
            scope = "/yonetim",
            display = "standalone",
            orientation = "any",
            background_color = Zemin,
            theme_color = Tema,
            icons = new object[]
            {
                new { src = simge + "-192.png", sizes = "192x192", type = "image/png", purpose = "any" },
                new { src = simge + "-512.png", sizes = "512x512", type = "image/png", purpose = "any" },
                new { src = simge + "-maskable.png", sizes = "512x512", type = "image/png", purpose = "maskable" },
            },
        }, new JsonSerializerOptions { Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping });
    }

    /// <summary>iPhone ve iPad açılış görselleri: her cihaz yalnızca kendi boyutundakini indirir.</summary>
    public static IEnumerable<(string Medya, string Adres)> AcilisGorselleri()
    {
        foreach (var (g, y, oran) in Iphone) yield return Satir(g, y, oran, "portrait");
        foreach (var (g, y, oran) in Ipad)
        {
            yield return Satir(g, y, oran, "portrait");
            yield return Satir(g, y, oran, "landscape");
        }
    }

    private static (string, string) Satir(int g, int y, int oran, string yon)
    {
        var (pg, py) = yon == "portrait" ? (g * oran, y * oran) : (y * oran, g * oran);
        return ($"(device-width: {g}px) and (device-height: {y}px) and (-webkit-device-pixel-ratio: {oran}) and (orientation: {yon})",
            $"/uygulama/acilis/{Gorsel}-{pg}x{py}.png");
    }
}

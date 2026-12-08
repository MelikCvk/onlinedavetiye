using System.Net;

namespace DavetiyeWeb.Services;

/// <summary>
/// Güncelleme sırasında gösterilen bekleme sayfasını (App_Data/bakim.htm) paneldeki ayarlarla üretir.
/// Yayın iş akışı bu dosyayı FTP'den indirip app_offline.htm olarak koyar. O sırada uygulama kapalı
/// olduğu için sayfa başka dosya yükleyemez; logo bu yüzden dosyanın içine gömülür.
/// </summary>
public sealed class BakimYazici
{
    private readonly AyarDeposu _ayarlar;
    private readonly SiteDeposu _site;
    private readonly VeriYollari _yollar;
    private readonly ILogger<BakimYazici> _log;

    public BakimYazici(AyarDeposu ayarlar, SiteDeposu site, VeriYollari yollar, ILogger<BakimYazici> log)
    {
        (_ayarlar, _site, _yollar, _log) = (ayarlar, site, yollar, log);
        // Marka ayarları ya da Site içeriği logosu değişince sayfa yenilenir
        ayarlar.Kaydedildi += Yaz;
        site.Kaydedildi += Yaz;
    }

    /// <summary>App_Data/bakim.htm dosyasını paneldeki marka ayarları ve Site içeriği logosuyla yeniler.</summary>
    public void Yaz()
    {
        try { BakimSayfasi.Yaz(_ayarlar.Oku(), _site.Oku().LogoYolu, _yollar); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { _log.LogWarning(ex, "bakim.htm yazılamadı."); }
    }

    /// <summary>Kayıtlı ayarlarla üretilen sayfa (önizleme için).</summary>
    public string Onizleme() => BakimSayfasi.Uret(_ayarlar.Oku(), BakimSayfasi.LogoVerisi(_site.Oku().LogoYolu, _yollar));
}

public static class BakimSayfasi
{
    /// <summary>Gömülecek logonun üst sınırı; daha büyükse varsayılan işaret kullanılır.</summary>
    public const long AzamiLogo = 1024 * 1024;

    private const string VarsayilanIsaret = "<svg viewBox=\"0 0 48 48\" aria-hidden=\"true\"><defs><linearGradient id=\"g\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#6366f1\"/><stop offset=\".55\" stop-color=\"#d946ef\"/><stop offset=\"1\" stop-color=\"#f97316\"/></linearGradient></defs><rect width=\"48\" height=\"48\" rx=\"13\" fill=\"url(#g)\"/><path d=\"M15 14.5 24.5 24 15 33.5M25 14.5 34.5 24 25 33.5\" fill=\"none\" stroke=\"#fff\" stroke-width=\"4.6\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/></svg>";

    public static void Yaz(Ayarlar ayarlar, string? logoYolu, VeriYollari yollar)
    {
        var hedef = Path.Combine(yollar.Kok, "bakim.htm");
        File.WriteAllText(hedef + ".tmp", Uret(ayarlar, LogoVerisi(logoYolu, yollar)));
        File.Move(hedef + ".tmp", hedef, overwrite: true);
    }

    /// <summary>Yüklenen logoyu data: adresi olarak verir; yoksa ya da çok büyükse null.</summary>
    public static string? LogoVerisi(string? webYolu, VeriYollari yollar)
    {
        if (string.IsNullOrEmpty(webYolu) || !webYolu.StartsWith(DosyaYukleyici.WebYolu, StringComparison.Ordinal)) return null;
        var ad = Path.GetFileName(webYolu);
        var tur = Path.GetExtension(ad).ToLowerInvariant() switch
        {
            ".png" => "image/png",
            ".jpg" or ".jpeg" => "image/jpeg",
            ".webp" => "image/webp",
            _ => null
        };
        var yol = Path.Combine(yollar.YuklemeKlasoru, ad);
        if (tur is null || !File.Exists(yol) || new FileInfo(yol).Length > AzamiLogo) return null;
        return $"data:{tur};base64,{Convert.ToBase64String(File.ReadAllBytes(yol))}";
    }

    public static string Uret(Ayarlar a, string? logo)
    {
        var marka = WebUtility.HtmlEncode(Bos(a.MarkaAdi, Ayarlar.VarsayilanMarka));
        var baslik = WebUtility.HtmlEncode(Bos(a.BakimBaslik, Ayarlar.VarsayilanBakimBaslik));
        var metin = WebUtility.HtmlEncode(Bos(a.BakimMetin, Ayarlar.VarsayilanBakimMetin));
        var isaret = logo is null ? VarsayilanIsaret : $"<img src=\"{logo}\" alt=\"{marka}\">";
        var ad = logo is null || a.MarkaAdiGoster ? $"<span class=\"ad\">{marka}</span>" : "";

        return $$$"""
<!DOCTYPE html>
<html lang="tr">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<meta name="robots" content="noindex">
<meta name="theme-color" content="#060818">
<meta http-equiv="refresh" content="10">
<title>{{{baslik}}} · {{{marka}}}</title>
<style>
html,body{height:100%;margin:0}
body{display:grid;place-items:center;padding:24px;box-sizing:border-box;text-align:center;color:#eef0ff;
background:radial-gradient(70% 60% at 10% 0%,rgba(99,102,241,.35),transparent 60%),radial-gradient(60% 50% at 100% 100%,rgba(217,70,239,.25),transparent 60%),#060818;
font-family:"Segoe UI Variable Display",-apple-system,BlinkMacSystemFont,"Segoe UI",Roboto,Arial,sans-serif;-webkit-font-smoothing:antialiased}
main{max-width:32rem}
.marka{display:flex;align-items:center;justify-content:center;gap:12px;margin-bottom:36px}
.marka img{max-height:60px;max-width:240px;width:auto;height:auto;object-fit:contain}
.marka svg{width:52px;height:52px;flex:none}
.ad{font-weight:800;font-size:26px;letter-spacing:-.03em}
h1{margin:0;font-size:clamp(1.7rem,1.1rem + 2.6vw,2.7rem);line-height:1.15;letter-spacing:-.035em}
p{margin:14px 0 0;color:rgba(214,220,255,.76);font-size:1.06rem;line-height:1.6}
.cubuk{position:relative;width:200px;height:4px;margin:34px auto 0;border-radius:4px;background:rgba(255,255,255,.1);overflow:hidden}
.cubuk i{position:absolute;top:0;bottom:0;left:0;width:40%;border-radius:4px;background:linear-gradient(90deg,#818cf8,#e879f9,#fb923c);animation:k 1.4s ease-in-out infinite}
@keyframes k{from{transform:translateX(-100%)}to{transform:translateX(260%)}}
@media (prefers-reduced-motion:reduce){.cubuk i{animation:none;width:100%}}
</style>
</head>
<body>
<main>
<div class="marka">{{{isaret}}}{{{ad}}}</div>
<h1>{{{baslik}}}</h1>
<p>{{{metin}}}</p>
<div class="cubuk" aria-hidden="true"><i></i></div>
</main>
</body>
</html>
""";
    }

    private static string Bos(string? deger, string varsayilan) => string.IsNullOrWhiteSpace(deger) ? varsayilan : deger.Trim();
}

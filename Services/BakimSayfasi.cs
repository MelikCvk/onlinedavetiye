using System.Net;
using DavetiyeWeb.Models;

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
    private readonly string _webKok;
    private readonly ILogger<BakimYazici> _log;

    public BakimYazici(AyarDeposu ayarlar, SiteDeposu site, VeriYollari yollar, IWebHostEnvironment ortam, ILogger<BakimYazici> log)
    {
        (_ayarlar, _site, _yollar, _webKok, _log) = (ayarlar, site, yollar, ortam.WebRootPath, log);
        // Marka ayarları ya da Site içeriği (logo, renkler) değişince sayfa yenilenir
        ayarlar.Kaydedildi += Yaz;
        site.Kaydedildi += Yaz;
    }

    /// <summary>App_Data/bakim.htm dosyasını paneldeki marka ayarları, Site içeriği logosu ve renkleriyle yeniler.</summary>
    public void Yaz()
    {
        try { BakimSayfasi.Yaz(Onizleme(), _yollar); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { _log.LogWarning(ex, "bakim.htm yazılamadı."); }
    }

    /// <summary>Kayıtlı ayarlarla üretilen sayfa (önizleme için).</summary>
    public string Onizleme()
    {
        var site = _site.Oku();
        return BakimSayfasi.Uret(_ayarlar.Oku(), site, BakimSayfasi.LogoVerisi(site.LogoYolu, _yollar), BakimSayfasi.YaziTipleri(_webKok));
    }
}

public static class BakimSayfasi
{
    /// <summary>Gömülecek logonun üst sınırı; daha büyükse varsayılan işaret kullanılır.</summary>
    public const long AzamiLogo = 1024 * 1024;

    /// <summary>Logo yüklenmemişse sitenin üst çubuğundaki zarf işareti (aynı çizim).</summary>
    private const string MarkaIsareti = "<svg viewBox=\"0 0 200 200\"><g fill=\"none\" stroke=\"#5a1220\" stroke-width=\"5\" stroke-linecap=\"round\" stroke-linejoin=\"round\"><path d=\"M43 112V20A6 6 0 0 1 49 14H151A6 6 0 0 1 157 20V112\"/><path d=\"M26 102V178A7 7 0 0 0 33 185H167A7 7 0 0 0 174 178V102\"/><path d=\"M26 102L93 146Q100 151 107 146L174 102\"/></g><g transform=\"translate(99 70) scale(0.594)\"><defs><mask id=\"mm\" maskUnits=\"userSpaceOnUse\" x=\"-120\" y=\"-120\" width=\"240\" height=\"240\"><rect x=\"-120\" y=\"-120\" width=\"240\" height=\"240\" fill=\"#fff\"/><path d=\"M-21.07 -43.87Q-21.07 -35.56 -16.81 -29.50Q-12.55 -23.43 -5.84 -18.53Q0.87 -13.63 8.32 -8.94Q16.41 -4.05 23.76 1.49Q31.11 7.03 35.90 14.16Q40.69 21.30 40.69 31.52Q40.69 42.59 34.94 51.00Q29.19 59.42 19.08 64.21Q8.96 69.00 -4.67 69.00Q-10.42 69.00 -16.70 67.94Q-22.98 66.87 -28.41 64.95Q-33.84 63.04 -37.25 60.91Q-38.10 60.27 -38.64 59.42Q-39.17 58.56 -39.38 56.86L-40.66 24.70Q-40.87 23.64 -39.70 23.53Q-38.53 23.43 -38.32 24.28Q-35.76 30.67 -32.25 37.80Q-28.73 44.94 -24.05 50.90Q-19.36 56.86 -13.29 60.59Q-7.22 64.31 0.66 64.31Q6.19 64.31 11.09 62.40Q15.99 60.48 19.18 55.69Q22.38 50.90 22.38 42.59Q22.38 32.58 17.80 25.45Q13.22 18.31 6.19 12.99Q-0.84 7.67 -8.50 2.98Q-15.96 -1.92 -22.77 -7.03Q-29.59 -12.14 -33.95 -18.85Q-38.32 -25.56 -38.32 -35.14Q-38.32 -46.85 -31.93 -54.31Q-25.54 -61.76 -15.64 -65.38Q-5.73 -69.00 4.70 -69.00Q11.73 -69.00 18.97 -67.72Q26.21 -66.44 31.32 -64.10Q33.24 -63.46 33.88 -62.40Q34.52 -61.33 34.52 -60.06L34.94 -31.31Q34.94 -30.45 33.98 -30.24Q33.03 -30.03 32.60 -30.67Q31.53 -33.86 29.41 -39.50Q27.28 -45.15 23.44 -50.90Q19.61 -56.65 13.86 -60.69Q8.11 -64.74 -0.20 -64.74Q-6.59 -64.74 -11.27 -62.19Q-15.96 -59.63 -18.51 -55.05Q-21.07 -50.47 -21.07 -43.87Z\" fill=\"#000\" stroke=\"#000\" stroke-width=\"6\"/></mask></defs><path fill=\"#5a1220\" d=\"M-21.07 -43.87Q-21.07 -35.56 -16.81 -29.50Q-12.55 -23.43 -5.84 -18.53Q0.87 -13.63 8.32 -8.94Q16.41 -4.05 23.76 1.49Q31.11 7.03 35.90 14.16Q40.69 21.30 40.69 31.52Q40.69 42.59 34.94 51.00Q29.19 59.42 19.08 64.21Q8.96 69.00 -4.67 69.00Q-10.42 69.00 -16.70 67.94Q-22.98 66.87 -28.41 64.95Q-33.84 63.04 -37.25 60.91Q-38.10 60.27 -38.64 59.42Q-39.17 58.56 -39.38 56.86L-40.66 24.70Q-40.87 23.64 -39.70 23.53Q-38.53 23.43 -38.32 24.28Q-35.76 30.67 -32.25 37.80Q-28.73 44.94 -24.05 50.90Q-19.36 56.86 -13.29 60.59Q-7.22 64.31 0.66 64.31Q6.19 64.31 11.09 62.40Q15.99 60.48 19.18 55.69Q22.38 50.90 22.38 42.59Q22.38 32.58 17.80 25.45Q13.22 18.31 6.19 12.99Q-0.84 7.67 -8.50 2.98Q-15.96 -1.92 -22.77 -7.03Q-29.59 -12.14 -33.95 -18.85Q-38.32 -25.56 -38.32 -35.14Q-38.32 -46.85 -31.93 -54.31Q-25.54 -61.76 -15.64 -65.38Q-5.73 -69.00 4.70 -69.00Q11.73 -69.00 18.97 -67.72Q26.21 -66.44 31.32 -64.10Q33.24 -63.46 33.88 -62.40Q34.52 -61.33 34.52 -60.06L34.94 -31.31Q34.94 -30.45 33.98 -30.24Q33.03 -30.03 32.60 -30.67Q31.53 -33.86 29.41 -39.50Q27.28 -45.15 23.44 -50.90Q19.61 -56.65 13.86 -60.69Q8.11 -64.74 -0.20 -64.74Q-6.59 -64.74 -11.27 -62.19Q-15.96 -59.63 -18.51 -55.05Q-21.07 -50.47 -21.07 -43.87Z\"/><g mask=\"url(#mm)\"><path fill=\"none\" stroke=\"#5a1220\" stroke-width=\"2.4\" stroke-linecap=\"round\" stroke-linejoin=\"round\" d=\"M-60.0 64.0L-58.6 63.8L-57.2 63.5L-55.9 63.2L-54.6 62.9L-53.2 62.5L-51.9 62.1L-50.7 61.7L-49.4 61.2L-48.2 60.6L-46.9 60.1L-45.7 59.5L-44.5 58.9L-43.4 58.2L-42.2 57.5L-41.1 56.8L-39.9 56.1L-38.8 55.3L-37.7 54.5L-36.6 53.6L-35.6 52.7L-34.5 51.8L-33.4 50.9L-32.4 49.9L-31.4 49.0L-30.4 47.9L-29.4 46.9L-28.4 45.8L-27.4 44.8L-26.5 43.6L-25.5 42.5L-24.6 41.3L-23.6 40.2L-22.7 38.9L-21.8 37.7L-20.9 36.5L-20.0 35.2L-19.1 33.9L-18.2 32.6L-17.3 31.3L-16.4 29.9L-15.6 28.6L-14.7 27.2L-13.9 25.8L-13.0 24.4L-12.2 22.9L-11.4 21.5L-10.5 20.0L-9.7 18.6L-8.9 17.1L-8.1 15.6L-7.2 14.1L-6.4 12.5L-5.6 11.0L-4.8 9.5L-4.0 7.9L-3.2 6.3L-2.4 4.8L-1.6 3.2L-0.8 1.6L0.0 0.0L0.8 -1.6L1.6 -3.2L2.4 -4.8L3.2 -6.3L4.0 -7.9L4.8 -9.4L5.6 -10.9L6.4 -12.5L7.2 -14.0L8.1 -15.5L8.9 -16.9L9.7 -18.4L10.5 -19.9L11.4 -21.3L12.2 -22.7L13.0 -24.1L13.9 -25.5L14.7 -26.9L15.6 -28.3L16.4 -29.6L17.3 -31.0L18.2 -32.3L19.1 -33.6L20.0 -34.9L20.9 -36.2L21.8 -37.4L22.7 -38.6L23.6 -39.9L24.6 -41.1L25.5 -42.2L26.5 -43.4L27.4 -44.6L28.4 -45.7L29.4 -46.8L30.4 -47.9L31.4 -49.0L32.4 -50.0L33.4 -51.0L34.5 -52.0L35.6 -53.0L36.6 -54.0L37.7 -54.9L38.8 -55.9L39.9 -56.8L41.1 -57.7L42.2 -58.5L43.4 -59.3L44.5 -60.2L45.7 -60.9L46.9 -61.7L48.2 -62.5L49.4 -63.2L50.7 -63.9L51.9 -64.5L53.2 -65.2L54.6 -65.8L55.9 -66.4L57.2 -66.9L58.6 -67.5L60.0 -68.0\"/><path fill=\"#5a1220\" d=\"M-49.41 61.17C-53.02 54.27 -48.28 47.12 -41.39 44.12C-40.71 50.69 -43.48 58.75 -49.41 61.17ZM-49.41 61.17C-43.04 56.69 -35.34 60.45 -31.46 66.90C-37.89 68.43 -46.25 66.73 -49.41 61.17ZM-31.39 48.96C-37.31 43.60 -35.58 34.63 -30.30 28.87C-27.22 35.08 -26.78 44.17 -31.39 48.96ZM-31.39 48.96C-26.85 42.39 -17.73 42.94 -11.33 47.43C-17.09 51.29 -26.05 52.90 -31.39 48.96ZM-16.44 29.93C-23.42 25.63 -23.73 15.93 -19.86 8.80C-15.47 14.59 -13.01 23.95 -16.44 29.93ZM-16.44 29.93C-13.10 22.45 -3.52 20.88 4.06 23.78C-1.12 28.89 -10.07 32.55 -16.44 29.93ZM14.72 -26.91C7.76 -31.27 7.48 -41.05 11.38 -48.21C15.75 -42.35 18.17 -32.91 14.72 -26.91ZM14.72 -26.91C18.14 -34.38 27.80 -35.94 35.40 -33.01C30.16 -27.91 21.12 -24.27 14.72 -26.91ZM29.38 -46.80C23.33 -52.05 24.84 -61.13 29.97 -67.07C33.21 -60.89 33.87 -51.74 29.38 -46.80ZM29.38 -46.80C33.80 -53.48 43.00 -53.18 49.56 -48.86C43.85 -44.85 34.87 -43.00 29.38 -46.80ZM46.94 -61.71C42.54 -68.16 46.38 -75.90 52.87 -79.76C54.33 -73.29 52.55 -64.87 46.94 -61.71ZM46.94 -61.71C52.76 -66.93 60.93 -64.12 65.62 -58.19C59.38 -55.90 50.81 -56.57 46.94 -61.71ZM60.00 -68.00C62.91 -75.10 72.14 -77.42 79.62 -75.48C74.83 -70.36 66.30 -66.21 60.00 -68.00Z\"/></g></g></svg>";

    public static void Yaz(string html, VeriYollari yollar)
    {
        var hedef = Path.Combine(yollar.Kok, "bakim.htm");
        File.WriteAllText(hedef + ".tmp", html);
        File.Move(hedef + ".tmp", hedef, overwrite: true);
    }

    private const string Latin = "U+0000-00FF,U+0131,U+0152-0153,U+02BB-02BC,U+02C6,U+02DA,U+02DC,U+2000-206F,U+20AC,U+2122,U+2191,U+2193,U+2212,U+2215,U+FEFF,U+FFFD";
    private const string LatinEk = "U+0100-02AF,U+0304,U+0308,U+0329,U+1E00-1E9F,U+1EF2-1EFF,U+2020,U+20A0-20AB,U+20AD-20C0,U+2113,U+2C60-2C7F,U+A720-A7FF";

    /// <summary>
    /// Sitenin başlık yazı tipi (Cormorant Garamond, Türkçe harfler dahil) dosyanın içine gömülür:
    /// güncelleme sırasında sunucu başka dosya veremez. Dosyalar yoksa sistem yazı tipine düşülür.
    /// </summary>
    public static string YaziTipleri(string webKok)
    {
        var css = new System.Text.StringBuilder();
        foreach (var (dosya, stil, aralik) in new[]
        {
            ("cormorant-garamond-normal-latin.woff2", "normal", Latin),
            ("cormorant-garamond-normal-latin-ext.woff2", "normal", LatinEk),
            ("cormorant-garamond-italic-latin.woff2", "italic", Latin),
            ("cormorant-garamond-italic-latin-ext.woff2", "italic", LatinEk),
        })
        {
            var yol = Path.Combine(webKok, "fonts", dosya);
            if (!File.Exists(yol)) continue;
            css.Append("@font-face{font-family:\"Cormorant Garamond\";font-style:").Append(stil)
               .Append(";font-weight:300 700;font-display:swap;src:url(data:font/woff2;base64,")
               .Append(Convert.ToBase64String(File.ReadAllBytes(yol))).Append(") format(\"woff2\");unicode-range:").Append(aralik).Append('}');
        }
        return css.ToString();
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

    /// <summary>
    /// Sitenin kendi görünümüyle bekleme sayfası: Site içeriği'ndeki üç renk (zemin, mürekkep, altın),
    /// logo (yoksa üst çubuktaki kartlı zarf işareti), başlık yazı tipi ve tanıtım sayfasındaki rozet/yaldız dili.
    /// Başlıkta *yıldızlı* kelime altın italik olur; yıldız yoksa son kelime vurgulanır.
    /// </summary>
    public static string Uret(Ayarlar a, SiteIcerik s, string? logo, string yaziTipi = "")
    {
        var marka = WebUtility.HtmlEncode(Bos(a.MarkaAdi, Ayarlar.VarsayilanMarka));
        var altAd = WebUtility.HtmlEncode((s.SiteAltAdi ?? "").Trim());
        var baslik = Bos(a.BakimBaslik, Ayarlar.VarsayilanBakimBaslik);
        var metin = WebUtility.HtmlEncode(Bos(a.BakimMetin, Ayarlar.VarsayilanBakimMetin));
        var zemin = Vitrin.Renk(s.RenkZemin, "#faf6f0");
        var murekkep = Vitrin.Renk(s.RenkKoyu, "#1d1712");
        var altin = Vitrin.Renk(s.RenkVurgu, "#b8893b");
        var isaret = logo is null ? $"<span class=\"isaret\">{MarkaIsareti}</span>" : $"<img src=\"{logo}\" alt=\"{marka}\">";
        var ad = logo is null || a.MarkaAdiGoster
            ? $"<span class=\"ad\"><b>{marka}</b>{(altAd.Length > 0 ? $"<small>{altAd}</small>" : "")}</span>"
            : "";

        return $$$"""
<!DOCTYPE html>
<html lang="tr">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1, viewport-fit=cover">
<meta name="robots" content="noindex">
<meta name="theme-color" content="{{{zemin}}}">
<meta http-equiv="refresh" content="30">
<title>{{{WebUtility.HtmlEncode(baslik.Replace("*", ""))}}} · {{{marka}}}</title>
<style>
{{{yaziTipi}}}
:root{--zemin:{{{zemin}}};--murekkep:{{{murekkep}}};--altin:{{{altin}}};--kart:#fff;--gul:#c98a7d;
--serif:"Cormorant Garamond",Georgia,"Times New Roman",serif;--sans:"Montserrat",system-ui,-apple-system,"Segoe UI",Roboto,Arial,sans-serif;
--krem:color-mix(in srgb,var(--zemin) 88%,var(--altin));--cizgi:color-mix(in srgb,var(--zemin) 82%,var(--murekkep));
--yazi:color-mix(in srgb,var(--murekkep) 88%,var(--zemin));--soluk:color-mix(in srgb,var(--murekkep) 58%,var(--zemin));
--altin-koyu:color-mix(in srgb,var(--altin) 72%,#000);--altin-acik:color-mix(in srgb,var(--altin) 50%,#fff);
--koyu-2:color-mix(in srgb,var(--murekkep) 82%,var(--altin));
--yaldiz:linear-gradient(105deg,var(--altin-koyu) 0%,color-mix(in srgb,var(--altin) 80%,#fff) 22%,color-mix(in srgb,var(--altin) 35%,#fff) 36%,var(--altin) 52%,color-mix(in srgb,var(--altin) 65%,#fff) 70%,var(--altin-koyu) 100%)}
html,body{height:100%;margin:0}
*{box-sizing:border-box}
body{display:grid;place-items:center;padding:32px 22px 72px;text-align:center;color:var(--yazi);background:var(--zemin);overflow:hidden;
font:400 16px/1.6 var(--sans);-webkit-font-smoothing:antialiased}
.zemin{position:fixed;inset:0;z-index:-1;pointer-events:none}
.zemin i{position:absolute;border-radius:50%;filter:blur(60px);opacity:.55;animation:yuz 14s ease-in-out infinite alternate}
.zemin i:nth-child(1){width:380px;height:380px;top:-120px;right:-120px;background:color-mix(in srgb,var(--altin) 35%,var(--zemin))}
.zemin i:nth-child(2){width:320px;height:320px;top:40%;left:-160px;background:color-mix(in srgb,var(--gul) 35%,var(--zemin));animation-delay:-5s}
.zemin i:nth-child(3){width:260px;height:260px;bottom:-80px;right:10%;background:color-mix(in srgb,var(--altin) 22%,var(--zemin));animation-delay:-9s}
@keyframes yuz{to{transform:translate(30px,40px) scale(1.08)}}
main{position:relative;max-width:34rem;width:100%}
.marka{display:inline-flex;align-items:center;gap:11px;text-align:left}
.marka img{max-height:46px;max-width:190px;width:auto;height:auto;object-fit:contain}
.isaret{display:grid;place-items:center;width:50px;height:50px;flex:none}
.isaret svg{width:50px;height:50px}
.ad b{display:block;font:600 25px/1 var(--serif);color:var(--murekkep)}
.ad small{display:block;margin-top:4px;font:600 9.5px var(--sans);letter-spacing:.32em;text-transform:uppercase;color:var(--altin-koyu)}
.rozet{display:inline-flex;align-items:center;gap:9px;margin-top:26px;padding:8px 14px;border-radius:999px;background:var(--kart);box-shadow:inset 0 0 0 1px var(--cizgi);font:500 11.5px var(--sans);letter-spacing:.04em;color:var(--soluk)}
.rozet span{width:8px;height:8px;border-radius:50%;background:var(--altin);box-shadow:0 0 0 4px color-mix(in srgb,var(--altin) 22%,transparent);animation:nabiz 2s ease-in-out infinite}
@keyframes nabiz{50%{box-shadow:0 0 0 7px color-mix(in srgb,var(--altin) 8%,transparent)}}
.sahne{position:relative;width:200px;height:150px;margin:34px auto 26px;perspective:600px}
.sahne:before{content:"";position:absolute;left:50%;top:60%;width:260px;height:170px;transform:translate(-50%,-50%);border-radius:50%;background:radial-gradient(closest-side,color-mix(in srgb,var(--altin) 30%,transparent),transparent);filter:blur(8px);animation:nefes 3.6s ease-in-out infinite}
.zarf{position:absolute;left:0;right:0;bottom:0;height:112px}
.arka,.on,.kapak{position:absolute;left:0;right:0}
.arka{z-index:1;bottom:0;height:112px;border-radius:10px;background:var(--koyu-2)}
.kart{z-index:1;position:absolute;left:16px;right:16px;bottom:10px;height:104px;border-radius:8px;padding:15px 14px 0;background:var(--kart);box-shadow:0 10px 24px color-mix(in srgb,var(--murekkep) 30%,transparent),inset 0 0 0 1px var(--cizgi);animation:kart 3.6s cubic-bezier(.5,0,.2,1) infinite}
.kart b{display:block;margin:0 auto 6px;font:italic 500 17px/1 var(--serif);background:var(--yaldiz);background-size:220% 100%;-webkit-background-clip:text;background-clip:text;color:transparent}
.kart i{display:block;height:4px;margin:0 auto 6px;border-radius:3px;background:var(--cizgi);width:78%}
.kart i+i{width:52%}
.kart u{display:block;width:18px;height:1px;margin:9px auto 0;background:var(--altin)}
.on{bottom:0;height:112px;border-radius:0 0 10px 10px;background:var(--murekkep);clip-path:polygon(0 18%,50% 64%,100% 18%,100% 100%,0 100%);z-index:2}
.kapak{top:0;height:66px;transform-origin:top;z-index:3;animation:kapak 3.6s cubic-bezier(.5,0,.2,1) infinite}
.kapak:before{content:"";position:absolute;inset:0;background:color-mix(in srgb,var(--murekkep) 90%,var(--altin));clip-path:polygon(0 0,100% 0,50% 100%);border-radius:10px 10px 0 0}
.muhur{position:absolute;left:50%;top:46px;width:34px;height:34px;margin-left:-17px;border-radius:50%;z-index:4;display:grid;place-items:center;color:var(--murekkep);
background:var(--yaldiz);background-size:200% 100%;box-shadow:0 4px 14px color-mix(in srgb,var(--altin) 55%,transparent);animation:muhur 3.6s cubic-bezier(.5,0,.2,1) infinite}
.muhur svg{width:15px;height:15px}
.k{position:absolute;width:6px;height:6px;border-radius:2px;top:40%;left:50%;opacity:0;animation:k 3.6s ease-out infinite}
.k1{background:var(--altin);--x:-80px;--y:-70px}.k2{background:var(--gul);--x:70px;--y:-84px;animation-delay:.08s}.k3{background:var(--altin-acik);--x:-50px;--y:-100px;animation-delay:.16s}.k4{background:var(--altin-koyu);--x:90px;--y:-40px;animation-delay:.04s}.k5{background:var(--gul);--x:-96px;--y:-30px;animation-delay:.12s}
@keyframes kapak{0%,12%{transform:rotateX(0);z-index:3}20%,84%{z-index:0}30%,74%{transform:rotateX(180deg)}92%,100%{transform:rotateX(0);z-index:3}}
@keyframes muhur{0%,10%{transform:scale(1);opacity:1}22%,80%{transform:scale(.4);opacity:0}94%,100%{transform:scale(1);opacity:1}}
@keyframes kart{0%,26%{transform:translateY(0)}46%,66%{transform:translateY(-62px)}84%,100%{transform:translateY(0)}}
@keyframes k{0%,40%{opacity:0;transform:translate(0,0) rotate(0)}48%{opacity:1}70%{opacity:0;transform:translate(var(--x),var(--y)) rotate(200deg)}100%{opacity:0}}
@keyframes nefes{0%,100%{opacity:.6}50%{opacity:1}}
@keyframes yaldiz{to{background-position:220% 0}}
h1{margin:0;font:500 clamp(2.3rem,1.5rem + 3.6vw,3.5rem)/1.04 var(--serif);letter-spacing:-.015em;color:var(--murekkep)}
h1 em{display:inline-block;font-style:italic;background:var(--yaldiz);background-size:220% 100%;-webkit-background-clip:text;background-clip:text;color:transparent;animation:yaldiz 8s linear infinite;padding-right:.06em}
p{margin:14px auto 0;max-width:28rem;color:var(--soluk);font-size:1rem;line-height:1.7}
.guven{display:inline-flex;align-items:center;gap:8px;margin-top:22px;padding:8px 15px;border-radius:999px;font:500 12.5px var(--sans);color:var(--yazi);background:color-mix(in srgb,var(--kart) 70%,transparent);box-shadow:inset 0 0 0 1px var(--cizgi)}
.guven svg{width:16px;height:16px;flex:none;color:var(--altin-koyu)}
.cubuk{position:relative;width:180px;height:3px;margin:26px auto 0;border-radius:3px;background:var(--cizgi);overflow:hidden}
.cubuk i{position:absolute;top:0;bottom:0;left:0;width:40%;border-radius:3px;background:var(--yaldiz);background-size:200% 100%;animation:y 1.4s ease-in-out infinite}
@keyframes y{from{transform:translateX(-100%)}to{transform:translateX(260%)}}
.imza{position:fixed;left:0;right:0;bottom:max(18px,env(safe-area-inset-bottom));font:500 11px var(--sans);letter-spacing:.08em;color:var(--soluk)}
.imza b{font:600 15px var(--serif);letter-spacing:0;color:var(--murekkep)}
@media (max-height:640px){.sahne{transform:scale(.8);margin:14px auto 8px}.rozet{margin-top:16px}}
@media (prefers-reduced-motion:reduce){*,:before,:after{animation:none!important}.kapak{transform:rotateX(180deg)}.kart{transform:translateY(-50px)}.muhur{opacity:0}.cubuk i{width:100%}}
</style>
</head>
<body>
<div class="zemin" aria-hidden="true"><i></i><i></i><i></i></div>
<main>
<div class="marka">{{{isaret}}}{{{ad}}}</div>
<div><span class="rozet"><span></span>Güncelleniyor · birkaç saniye</span></div>
<div class="sahne" aria-hidden="true">
<div class="zarf"><div class="arka"></div><div class="kart"><b>Davetiyeniz</b><i></i><i></i><u></u></div><div class="on"></div><div class="kapak"></div></div>
<div class="muhur"><svg viewBox="0 0 24 24" fill="currentColor"><path d="M12 20.5s-7.5-4.6-7.5-10A4.3 4.3 0 0 1 12 7.6a4.3 4.3 0 0 1 7.5 2.9c0 5.4-7.5 10-7.5 10z"/></svg></div>
<span class="k k1"></span><span class="k k2"></span><span class="k k3"></span><span class="k k4"></span><span class="k k5"></span>
</div>
<h1>{{{Vurgula(baslik)}}}</h1>
<p>{{{metin}}}</p>
<div class="guven"><svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M12 3l7 3v6c0 4.5-3 7.5-7 9-4-1.5-7-4.5-7-9V6z"/><path d="M9 12l2 2 4-4"/></svg>Davetiyeler ve LCV yanıtları güvende</div>
<div class="cubuk" aria-hidden="true"><i></i></div>
</main>
<div class="imza">Geliştiren <b>&#199;evikPos</b></div>
<script>
(function(){var n=0;function d(){fetch(location.pathname+(location.search?location.search+"&":"?")+"_b="+Date.now(),{method:"HEAD",cache:"no-store"}).then(function(r){if(r.status!==503){location.reload()}else{t()}}).catch(t)}function t(){n++;setTimeout(d,n<10?3000:6000)}t()})();
</script>
</body>
</html>
""";
    }

    /// <summary>Başlıktaki *yıldızlı* kısmı altın italik yapar; yıldız yoksa son kelimeyi. Metin HTML'e kodlanır.</summary>
    public static string Vurgula(string baslik)
    {
        var parcalar = baslik.Split('*');
        if (parcalar.Length >= 3)
            return string.Concat(parcalar.Select((p, i) => i % 2 == 1 ? $"<em>{WebUtility.HtmlEncode(p)}</em>" : WebUtility.HtmlEncode(p)));
        var duz = baslik.Replace("*", "").Trim();
        var son = duz.LastIndexOf(' ');
        return son < 0 ? $"<em>{WebUtility.HtmlEncode(duz)}</em>"
            : WebUtility.HtmlEncode(duz[..(son + 1)]) + $"<em>{WebUtility.HtmlEncode(duz[(son + 1)..])}</em>";
    }

    private static string Bos(string? deger, string varsayilan) => string.IsNullOrWhiteSpace(deger) ? varsayilan : deger.Trim();
}

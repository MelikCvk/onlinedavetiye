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
    private const string MarkaIsareti = "<svg viewBox=\"0 0 32 32\" fill=\"currentColor\"><path d=\"M12.79 9.32Q12.79 10.59 13.44 11.51Q14.09 12.44 15.11 13.18Q16.13 13.93 17.27 14.64Q18.5 15.38 19.62 16.23Q20.73 17.07 21.46 18.16Q22.19 19.24 22.19 20.8Q22.19 22.48 21.32 23.76Q20.44 25.04 18.9 25.77Q17.36 26.5 15.29 26.5Q14.41 26.5 13.46 26.34Q12.5 26.18 11.68 25.88Q10.85 25.59 10.33 25.27Q10.2 25.17 10.12 25.04Q10.04 24.91 10.01 24.65L9.81 19.76Q9.78 19.6 9.96 19.58Q10.14 19.56 10.17 19.69Q10.56 20.67 11.09 21.75Q11.63 22.84 12.34 23.75Q13.05 24.65 13.98 25.22Q14.9 25.79 16.1 25.79Q16.94 25.79 17.69 25.5Q18.43 25.2 18.92 24.47Q19.41 23.75 19.41 22.48Q19.41 20.96 18.71 19.87Q18.01 18.79 16.94 17.98Q15.87 17.17 14.71 16.45Q13.57 15.71 12.53 14.93Q11.5 14.15 10.83 13.13Q10.17 12.11 10.17 10.65Q10.17 8.87 11.14 7.74Q12.11 6.6 13.62 6.05Q15.13 5.5 16.72 5.5Q17.78 5.5 18.89 5.69Q19.99 5.89 20.77 6.25Q21.06 6.34 21.16 6.5Q21.25 6.67 21.25 6.86L21.32 11.24Q21.32 11.37 21.17 11.4Q21.03 11.43 20.96 11.33Q20.8 10.85 20.47 9.99Q20.15 9.13 19.57 8.25Q18.98 7.38 18.11 6.76Q17.23 6.15 15.97 6.15Q15 6.15 14.28 6.54Q13.57 6.93 13.18 7.62Q12.79 8.32 12.79 9.32Z\"/></svg>";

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
    /// logo (yoksa üst çubuktaki S mühür işareti), başlık yazı tipi ve tanıtım sayfasındaki rozet/yaldız dili.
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
.isaret{display:grid;place-items:center;width:42px;height:42px;border-radius:50%;background:radial-gradient(circle,#681a2a,#420c18);color:#ecd296;flex:none}
.isaret svg{width:30px;height:30px}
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

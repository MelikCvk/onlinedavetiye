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
<meta name="viewport" content="width=device-width, initial-scale=1, viewport-fit=cover">
<meta name="robots" content="noindex">
<meta name="theme-color" content="#060818">
<meta http-equiv="refresh" content="30">
<title>{{{baslik}}} · {{{marka}}}</title>
<style>
html,body{height:100%;margin:0}
*{box-sizing:border-box}
body{display:grid;place-items:center;padding:24px;text-align:center;color:#eef0ff;overflow:hidden;
background:radial-gradient(70% 60% at 10% 0%,rgba(99,102,241,.35),transparent 60%),radial-gradient(60% 50% at 100% 100%,rgba(217,70,239,.25),transparent 60%),#060818;
font-family:"Segoe UI Variable Display",-apple-system,BlinkMacSystemFont,"Segoe UI",Roboto,Arial,sans-serif;-webkit-font-smoothing:antialiased}
main{position:relative;max-width:32rem;width:100%}
.marka{display:flex;align-items:center;justify-content:center;gap:10px;margin-bottom:30px}
.marka img{max-height:44px;max-width:200px;width:auto;height:auto;object-fit:contain}
.marka svg{width:38px;height:38px;flex:none}
.ad{font-weight:800;font-size:20px;letter-spacing:-.03em}
.sahne{position:relative;width:190px;height:150px;margin:44px auto 30px;perspective:600px}
.sahne:before{content:"";position:absolute;left:50%;top:58%;width:260px;height:180px;transform:translate(-50%,-50%);border-radius:50%;background:radial-gradient(closest-side,rgba(217,70,239,.32),transparent);filter:blur(6px);animation:nefes 3.6s ease-in-out infinite}
.zarf{position:absolute;left:0;right:0;bottom:0;height:112px}
.arka,.on,.kapak{position:absolute;left:0;right:0}
.arka{z-index:1;bottom:0;height:112px;border-radius:12px;background:linear-gradient(160deg,#2a2d6b,#1a1c44)}
.kart{z-index:1;position:absolute;left:16px;right:16px;bottom:10px;height:104px;border-radius:9px;padding:16px 14px 0;background:linear-gradient(180deg,#fffaf3,#f6ecff);box-shadow:0 10px 24px rgba(0,0,0,.35);animation:kart 3.6s cubic-bezier(.5,0,.2,1) infinite}
.kart b{display:block;height:7px;margin:0 auto 8px;border-radius:4px;background:linear-gradient(90deg,#818cf8,#e879f9,#fb923c);width:62%}
.kart i{display:block;height:5px;margin:0 auto 7px;border-radius:3px;background:#d9d2ea;width:80%}
.kart i+i{width:56%}
.kart u{display:block;width:26px;height:26px;margin:10px auto 0;border-radius:50%;border:2px solid #e879f9;text-decoration:none;position:relative}
.kart u:after{content:"";position:absolute;inset:6px;border-radius:50%;background:#e879f9;animation:kalp 3.6s ease-in-out infinite}
.on{bottom:0;height:112px;border-radius:0 0 12px 12px;background:linear-gradient(200deg,#3b3f9a,#24275e);clip-path:polygon(0 18%,50% 64%,100% 18%,100% 100%,0 100%);z-index:2}
.kapak{top:0;height:66px;transform-origin:top;z-index:3;animation:kapak 3.6s cubic-bezier(.5,0,.2,1) infinite}
.kapak:before{content:"";position:absolute;inset:0;background:linear-gradient(180deg,#4b50c0,#30348a);clip-path:polygon(0 0,100% 0,50% 100%);border-radius:12px 12px 0 0}
.muhur{position:absolute;left:50%;top:46px;width:34px;height:34px;margin-left:-17px;border-radius:50%;z-index:4;display:grid;place-items:center;
background:linear-gradient(135deg,#6366f1,#d946ef 55%,#f97316);box-shadow:0 4px 14px rgba(217,70,239,.5);animation:muhur 3.6s cubic-bezier(.5,0,.2,1) infinite}
.muhur svg{width:16px;height:16px}
.k{position:absolute;width:6px;height:6px;border-radius:2px;top:40%;left:50%;opacity:0;animation:k 3.6s ease-out infinite}
.k1{background:#818cf8;--x:-80px;--y:-70px}.k2{background:#e879f9;--x:70px;--y:-84px;animation-delay:.08s}.k3{background:#fb923c;--x:-50px;--y:-100px;animation-delay:.16s}.k4{background:#fde68a;--x:90px;--y:-40px;animation-delay:.04s}.k5{background:#a5b4fc;--x:-96px;--y:-30px;animation-delay:.12s}
@keyframes kapak{0%,12%{transform:rotateX(0);z-index:3}20%,84%{z-index:0}30%,74%{transform:rotateX(180deg)}92%,100%{transform:rotateX(0);z-index:3}}
@keyframes muhur{0%,10%{transform:scale(1);opacity:1}22%,80%{transform:scale(.4);opacity:0}94%,100%{transform:scale(1);opacity:1}}
@keyframes kart{0%,26%{transform:translateY(0)}46%,66%{transform:translateY(-62px)}84%,100%{transform:translateY(0)}}
@keyframes kalp{0%,44%{transform:scale(.3)}52%{transform:scale(1.15)}58%,100%{transform:scale(1)}}
@keyframes k{0%,40%{opacity:0;transform:translate(0,0) rotate(0)}48%{opacity:1}70%{opacity:0;transform:translate(var(--x),var(--y)) rotate(200deg)}100%{opacity:0}}
@keyframes nefes{0%,100%{opacity:.6}50%{opacity:1}}
.imza{position:fixed;left:0;right:0;bottom:max(18px,env(safe-area-inset-bottom));font-size:.82rem;letter-spacing:.02em;color:rgba(214,220,255,.55)}
.imza b{color:#eef0ff;font-weight:800;letter-spacing:-.01em}
.r{background:linear-gradient(100deg,#818cf8,#e879f9,#fb923c);-webkit-background-clip:text;background-clip:text;color:transparent}
h1{margin:0;font-size:clamp(1.6rem,1.1rem + 2.4vw,2.5rem);line-height:1.15;letter-spacing:-.035em}
p{margin:12px 0 0;color:rgba(214,220,255,.76);font-size:1.04rem;line-height:1.6}
.guven{display:inline-flex;align-items:center;gap:8px;margin-top:22px;padding:8px 14px;border-radius:999px;font-size:.88rem;color:#d6dcff;background:rgba(255,255,255,.06);border:1px solid rgba(255,255,255,.1)}
.guven svg{width:16px;height:16px;flex:none}
.cubuk{position:relative;width:180px;height:4px;margin:26px auto 0;border-radius:4px;background:rgba(255,255,255,.1);overflow:hidden}
.cubuk i{position:absolute;top:0;bottom:0;left:0;width:40%;border-radius:4px;background:linear-gradient(90deg,#818cf8,#e879f9,#fb923c);animation:y 1.4s ease-in-out infinite}
@keyframes y{from{transform:translateX(-100%)}to{transform:translateX(260%)}}
@media (prefers-reduced-motion:reduce){*,:before,:after{animation:none!important}.kapak{transform:rotateX(180deg)}.kart{transform:translateY(-50px)}.muhur{opacity:0}.cubuk i{width:100%}}
</style>
</head>
<body>
<main>
<div class="marka">{{{isaret}}}{{{ad}}}</div>
<div class="sahne" aria-hidden="true">
<div class="zarf"><div class="arka"></div><div class="kart"><b></b><i></i><i></i><u></u></div><div class="on"></div><div class="kapak"></div></div>
<div class="muhur"><svg viewBox="0 0 24 24"><path d="M6 6l6 6-6 6M13 6l6 6-6 6" fill="none" stroke="#fff" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"/></svg></div>
<span class="k k1"></span><span class="k k2"></span><span class="k k3"></span><span class="k k4"></span><span class="k k5"></span>
</div>
<h1>{{{baslik}}}</h1>
<p>{{{metin}}}</p>
<div class="guven"><svg viewBox="0 0 24 24" fill="none" stroke="#a5b4fc" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M12 3l7 3v6c0 4.5-3 7.5-7 9-4-1.5-7-4.5-7-9V6z"/><path d="M9 12l2 2 4-4"/></svg>Davetiyeler ve LCV yanıtları güvende</div>
<div class="cubuk" aria-hidden="true"><i></i></div>
</main>
<div class="imza">Geliştiren <b>&#199;evik<span class="r">Pos</span></b></div>
<script>
(function(){var n=0;function d(){fetch(location.pathname+(location.search?location.search+"&":"?")+"_b="+Date.now(),{method:"HEAD",cache:"no-store"}).then(function(r){if(r.status!==503){location.reload()}else{t()}}).catch(t)}function t(){n++;setTimeout(d,n<10?3000:6000)}t()})();
</script>
</body>
</html>
""";
    }

    private static string Bos(string? deger, string varsayilan) => string.IsNullOrWhiteSpace(deger) ? varsayilan : deger.Trim();
}

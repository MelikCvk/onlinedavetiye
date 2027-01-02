using System.Security.Claims;
using DavetiyeWeb.Models;
using DavetiyeWeb.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);

VeriYollari yollar;
try
{
    yollar = new VeriYollari(Path.Combine(builder.Environment.ContentRootPath, "App_Data"));
    yollar.YazmaDene();
}
catch (Exception ex) when (ex is UnauthorizedAccessException or IOException)
{
    // Sunucuda App_Data'ya yazma izni yoksa çökmek yerine açıklayıcı bir bakım sayfası göster
    var bakim = builder.Build();
    bakim.Logger.LogCritical(ex, "App_Data klasörüne yazılamıyor. Uygulama havuzu kullanıcısına yazma izni verin.");
    bakim.Run(async ctx =>
    {
        ctx.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
        ctx.Response.ContentType = "text/html; charset=utf-8";
        await ctx.Response.WriteAsync("<!DOCTYPE html><html lang=\"tr\"><meta charset=\"utf-8\"><meta name=\"viewport\" content=\"width=device-width,initial-scale=1\"><title>Kurulum sürüyor</title><body style=\"font-family:system-ui,sans-serif;max-width:40rem;margin:15vh auto;padding:0 16px;line-height:1.6\"><h1>Site kuruluyor</h1><p>Sunucuda <code>App_Data</code> klasörüne yazma izni verilmesi gerekiyor (Plesk → Dosya Yöneticisi → App_Data → İzinler).</p></body></html>");
    });
    bakim.Run();
    return;
}

const long AzamiIstek = 64 * 1024 * 1024;
builder.Services.AddSingleton(yollar);
builder.Services.AddSingleton<AyarDeposu>();
builder.Services.AddSingleton<SiteDeposu>();
builder.Services.AddSingleton<SayfaDeposu>();
builder.Services.AddSingleton<TalepDeposu>();
builder.Services.AddSingleton<BakimYazici>();
builder.Services.AddSingleton<MuzikKutuphanesi>();
builder.Services.AddSingleton<DavetiyeDeposu>();
builder.Services.AddSingleton<YoneticiDeposu>();
builder.Services.AddSingleton<PlanDeposu>();
builder.Services.AddSingleton<GoruntulenmeSayaci>();
builder.Services.AddSingleton<TasarimPaketDeposu>();
builder.Services.AddSingleton<VitrinSirasiDeposu>();
builder.Services.AddSingleton<OdemeDeposu>();
builder.Services.AddSingleton<KuponDeposu>();
builder.Services.AddSingleton<TasarimKatalogu>();
builder.Services.AddSingleton<SiparisSiniri>();
builder.Services.AddSingleton<YuklemeSiniri>();
builder.Services.AddSingleton<DosyaYukleyici>();
builder.Services.AddSingleton<LcvSiniri>();
builder.Services.AddSingleton<AlbumSiniri>();
builder.Services.AddSingleton<SablonDeposu>();
builder.Services.AddHostedService<Temizlik>();
builder.Services.AddHostedService<SicakTutma>(); // siteler uykuya düşmesin (ilk açılış gecikmesi)
// Hız: yalnızca statik CSS/JS/SVG sıkıştırılır (HTML sayfaları değil: form jetonları sıkıştırma saldırılarına açık kalmasın)
builder.Services.AddResponseCompression(o =>
{
    o.EnableForHttps = true;
    o.MimeTypes = ["text/css", "text/javascript", "application/javascript", "image/svg+xml"];
    o.Providers.Add<Microsoft.AspNetCore.ResponseCompression.BrotliCompressionProvider>();
    o.Providers.Add<Microsoft.AspNetCore.ResponseCompression.GzipCompressionProvider>();
});
builder.Services.Configure<Microsoft.AspNetCore.ResponseCompression.BrotliCompressionProviderOptions>(o => o.Level = System.IO.Compression.CompressionLevel.Optimal);
builder.Services.Configure<Microsoft.AspNetCore.ResponseCompression.GzipCompressionProviderOptions>(o => o.Level = System.IO.Compression.CompressionLevel.Optimal);

// Oturum çerezleri uygulama yeniden başlasa da geçerli kalsın
builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(yollar.AnahtarKlasoru))
    .SetApplicationName("cevikpos-davetiye");

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(o =>
    {
        o.LoginPath = "/yonetim/oturum";
        o.AccessDeniedPath = "/yonetim/oturum";
        o.Cookie.Name = "davetiye_yonetim";
        o.Cookie.Path = "/yonetim";
        o.Cookie.HttpOnly = true;
        o.Cookie.SameSite = SameSiteMode.Strict;
        o.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        o.ExpireTimeSpan = TimeSpan.FromHours(8);
        o.SlidingExpiration = true;
        // Şifre değişince diğer cihazlardaki oturumlar kapanır
        o.Events.OnValidatePrincipal = async ctx =>
        {
            var yonetici = ctx.HttpContext.RequestServices.GetRequiredService<YoneticiDeposu>();
            if (ctx.Principal?.FindFirstValue("damga") != yonetici.Damga || !yonetici.KurulduMu)
            {
                ctx.RejectPrincipal();
                await ctx.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            }
        };
    });
builder.Services.AddAuthorization();

builder.Services.AddRazorPages(o =>
    {
        o.Conventions.AuthorizeFolder("/Yonetim");
        o.Conventions.AllowAnonymousToPage("/Yonetim/Oturum");
        o.Conventions.AllowAnonymousToPage("/Yonetim/Kurulum");
        o.Conventions.AllowAnonymousToPage("/Yonetim/SifreYenile");
    })
    .AddMvcOptions(o =>
    {
        // Boş bırakılan alanlar null değil "" olarak gelsin; boş alan zorunlu sayılmasın
        o.ModelMetadataDetailsProviders.Add(new BosMetinSaglayici());
        TurkceDogrulama.Ekle(o);
        o.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
    });
builder.Services.Configure<RouteOptions>(o => o.LowercaseUrls = true);
// Türkçe karakterler HTML'de &#x131; gibi kodlanmadan, olduğu gibi yazılsın
builder.Services.Configure<Microsoft.Extensions.WebEncoders.WebEncoderOptions>(o =>
    o.TextEncoderSettings = new System.Text.Encodings.Web.TextEncoderSettings(System.Text.Unicode.UnicodeRanges.All));
// Fotoğraf ve müzik yüklemeleri (web.config'teki IIS sınırıyla aynı)
builder.Services.Configure<Microsoft.AspNetCore.Http.Features.FormOptions>(o => o.MultipartBodyLengthLimit = AzamiIstek);
builder.WebHost.ConfigureKestrel(o => o.Limits.MaxRequestBodySize = AzamiIstek);

var app = builder.Build();

// Uygulama açılırken servisleri hazırla (kurulum kodu dosyası, örnek davetiye vb. hemen oluşsun)
app.Services.GetRequiredService<DavetiyeDeposu>();
app.Services.GetRequiredService<YoneticiDeposu>();
app.Services.GetRequiredService<SablonDeposu>();
// Güncelleme sayfası her açılışta paneldeki marka ayarlarıyla yenilenir
app.Services.GetRequiredService<BakimYazici>().Yaz();

// Adres taşıma: App_Data/yonlendir.txt varsa (içinde yeni https taban adresi, ör. https://sahrelya.com.tr) bu kopyaya gelen
// her istek, yolu ve sorgusu korunarak 301 ile oraya gider. Dosyayı taşıma iş akışı (tasi.yml) eski sitenin klasörüne yazar;
// dosya yoksa hiçbir şey değişmez. 20 saniyede bir yeniden okunur.
var yonlendirDosyasi = Path.Combine(yollar.Kok, "yonlendir.txt");
Uri? yonlendirHedef = null;
var yonlendirOkuma = DateTime.MinValue;
app.Use(async (ctx, next) =>
{
    if (DateTime.UtcNow - yonlendirOkuma > TimeSpan.FromSeconds(20))
    {
        yonlendirOkuma = DateTime.UtcNow;
        try
        {
            var metin = File.Exists(yonlendirDosyasi) ? File.ReadAllText(yonlendirDosyasi).Trim() : null;
            yonlendirHedef = Uri.TryCreate(metin, UriKind.Absolute, out var u) && u.Scheme == Uri.UriSchemeHttps ? u : null;
        }
        catch (IOException) { }
    }
    // www.alanadi → alanadi (tek adres; Google'da kopya sayfa olmasın)
    var host = ctx.Request.Host.Host;
    if (host.StartsWith("www.", StringComparison.OrdinalIgnoreCase))
    {
        ctx.Response.StatusCode = StatusCodes.Status301MovedPermanently;
        ctx.Response.Headers.Location = "https://" + host[4..] + ctx.Request.PathBase + ctx.Request.Path + ctx.Request.QueryString;
        return;
    }
    var hedef = yonlendirHedef;
    if (hedef is not null && !string.Equals(hedef.Host, ctx.Request.Host.Host, StringComparison.OrdinalIgnoreCase))
    {
        ctx.Response.StatusCode = StatusCodes.Status301MovedPermanently;
        ctx.Response.Headers.Location = hedef.GetLeftPart(UriPartial.Authority) + ctx.Request.PathBase + ctx.Request.Path + ctx.Request.QueryString;
        return;
    }
    await next();
});

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/hata");
    // Panel şifresi ve misafir bilgileri şifresiz gitmesin: http → https
    app.UseHsts();
    app.UseHttpsRedirection();
}
app.UseStatusCodePagesWithReExecute("/hata", "?kod={0}");

app.Use(async (ctx, next) =>
{
    var b = ctx.Response.Headers;
    b.XContentTypeOptions = "nosniff";
    // Panel hiçbir çerçevede açılmaz; davetiyeler yalnızca kendi tanıtım sayfamızdaki telefon önizlemesinde açılabilir
    b.XFrameOptions = ctx.Request.Path.StartsWithSegments("/yonetim") ? "DENY" : "SAMEORIGIN";
    b["Referrer-Policy"] = "strict-origin-when-cross-origin";
    if (ctx.Request.Path.StartsWithSegments("/yonetim"))
    {
        b.CacheControl = "no-store";
        b["X-Robots-Tag"] = "noindex, nofollow";

        // Yönetici hesabı henüz yoksa her şey kurulum sayfasına gider
        var yonetici = ctx.RequestServices.GetRequiredService<YoneticiDeposu>();
        if (!yonetici.KurulduMu && !ctx.Request.Path.StartsWithSegments("/yonetim/kurulum"))
        {
            ctx.Response.Redirect("/yonetim/kurulum");
            return;
        }
    }
    await next();
});

app.UseResponseCompression();
var turler = new FileExtensionContentTypeProvider();
turler.Mappings[".m4a"] = "audio/mp4";
app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = c =>
    {
        // ?v= ile sürümlenen dosyalar ve fontlar uzun süre, diğerleri kısa süre önbellekte kalır
        c.Context.Response.Headers.CacheControl =
            c.Context.Request.Query.ContainsKey("v") || c.Context.Request.Path.StartsWithSegments("/fonts")
                ? "public, max-age=31536000, immutable"
                : "public, max-age=3600";
    }
});
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(yollar.YuklemeKlasoru),
    RequestPath = "/yuklenen",
    ContentTypeProvider = turler,
    OnPrepareResponse = c => c.Context.Response.Headers.CacheControl = "public, max-age=31536000, immutable"
});

var kutuphaneKlasoru = Path.Combine(yollar.Kok, "kutuphane");
Directory.CreateDirectory(kutuphaneKlasoru);
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(kutuphaneKlasoru),
    RequestPath = "/kutuphane",
    ContentTypeProvider = turler,
    OnPrepareResponse = c => c.Context.Response.Headers.CacheControl = "public, max-age=31536000, immutable"
});

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();

// Tanıtım sitesi ana ekrana eklendiğinde (Android) kullanılan bildirim
app.MapGet("/site.webmanifest", () => Results.Text(System.Text.Json.JsonSerializer.Serialize(new
{
    name = "Sahrelya · Online Davetiye",
    short_name = "Sahrelya",
    lang = "tr",
    start_url = "/",
    scope = "/",
    display = "browser",
    background_color = "#faf6f0",
    theme_color = "#faf6f0",
    icons = new object[]
    {
        new { src = "/uygulama/davetiye-192.png", sizes = "192x192", type = "image/png", purpose = "any" },
        new { src = "/uygulama/davetiye-512.png", sizes = "512x512", type = "image/png", purpose = "any" },
        new { src = "/uygulama/davetiye-maskable.png", sizes = "512x512", type = "image/png", purpose = "maskable" },
    },
}), "application/manifest+json; charset=utf-8"));

// Ana ekrana eklenen yönetim uygulamasının bildirimi (manifest)
app.MapGet(Uygulama.ManifestAdresi, () => Results.Text(Uygulama.Manifest(), "application/manifest+json; charset=utf-8"));

// Sekme ikonu: Site içeriği'nde logo yüklüyse o, değilse varsayılan işaret
app.MapGet("/site-ikonu", (SiteDeposu site) =>
{
    var logo = site.Oku().LogoYolu ?? "";
    return Results.Redirect(logo.StartsWith(DosyaYukleyici.WebYolu, StringComparison.Ordinal) ? logo : "/favicon-192.png"); // PNG: iPhone Safari sekmesi ve Google logosu SVG okumaz
});

static string SayfaAdresi(HttpRequest r, Davetiye d) => $"{r.Scheme}://{r.Host.ToUriComponent()}/{d.Kod}";

// Takvime ekle (.ics): telefonların takvim uygulamasında açılır
app.MapGet("/{kod}/takvim.ics", (string kod, HttpRequest r, DavetiyeDeposu depo) =>
{
    var d = depo.KodlaBul(kod);
    if (d is null || !d.Yayinda || d.SuresiDoldu(Gorunum.TurkiyeSaati())) return Results.NotFound();
    return Results.File(System.Text.Encoding.UTF8.GetBytes(Takvim.Ics(d, SayfaAdresi(r, d))),
        "text/calendar; charset=utf-8", d.Kod + ".ics");
});

// Davet sahibinin gizli bağlantısından yanıt listesi (Excel)
app.MapGet("/{kod}/liste.csv", (string kod, string? a, DavetiyeDeposu depo) =>
{
    var d = depo.KodlaBul(kod);
    if (d is null || d.SuresiDoldu(Gorunum.TurkiyeSaati()) || !Gorunum.EsitMi(a, d.SahipAnahtari)) return Results.NotFound();
    return Results.File(Csv.YanitListesi(depo.Yanitlar(d.Id)), "text/csv; charset=utf-8", $"{d.Kod}-lcv-listesi.csv");
});

// Davet sahibinin QR kodu (baskı için PNG)
app.MapGet("/{kod}/qr.png", (string kod, string? a, HttpRequest r, DavetiyeDeposu depo) =>
{
    var d = depo.KodlaBul(kod?.ToLowerInvariant());
    if (d is null || d.SuresiDoldu(Gorunum.TurkiyeSaati()) || !Gorunum.EsitMi(a, d.SahipAnahtari)) return Results.NotFound();
    return Results.File(Qr.Png(SayfaAdresi(r, d)), "image/png", $"{d.Kod}-qr.png");
});

// Davet sahibinin masa düzeni ve masraf defteri (otomatik kayıt). Gizli anahtar hem yetki hem CSRF koruması işlevi görür.
app.MapPost("/{kod}/plan", async (string kod, string? a, HttpRequest r, DavetiyeDeposu depo, PlanDeposu planlar) =>
{
    var d = depo.KodlaBul(kod?.ToLowerInvariant());
    if (d is null || d.SuresiDoldu(Gorunum.TurkiyeSaati()) || !Gorunum.EsitMi(a, d.SahipAnahtari)) return Results.NotFound();
    if (!r.HasJsonContentType()) return Results.StatusCode(StatusCodes.Status415UnsupportedMediaType);
    if (r.ContentLength is > 512 * 1024) return Results.StatusCode(StatusCodes.Status413PayloadTooLarge);
    DavetPlani? gelen;
    try { gelen = await r.ReadFromJsonAsync<DavetPlani>(DavetiyeDeposu.JsonSecenekleri); }
    catch (System.Text.Json.JsonException) { return Results.BadRequest(); }
    if (gelen is null) return Results.BadRequest();
    var (sonuc, plan) = planlar.Kaydet(d.Id, gelen);
    return sonuc == PlanKayitSonucu.Tamam
        ? Results.Json(new { surum = plan.Surum, plan }, DavetiyeDeposu.JsonSecenekleri)
        : Results.Json(new { cakisma = true, surum = plan.Surum, plan }, DavetiyeDeposu.JsonSecenekleri, statusCode: StatusCodes.Status409Conflict);
}).WithMetadata(new Microsoft.AspNetCore.Mvc.RequestSizeLimitAttribute(512 * 1024));

// Panelden yanıt listesi (Excel)
app.MapGet("/yonetim/yanitlar.csv", (string? id, DavetiyeDeposu depo) =>
{
    var d = depo.Bul(id);
    if (d is null) return Results.NotFound();
    return Results.File(Csv.YanitListesi(depo.Yanitlar(d.Id)), "text/csv; charset=utf-8", $"{d.Kod}-lcv-listesi.csv");
}).RequireAuthorization();

// Anı albümü (ZIP): davet sahibinin gizli bağlantısından ve panelden
app.MapGet("/{kod}/album.zip", (string kod, string? a, DavetiyeDeposu depo) =>
{
    var d = depo.KodlaBul(kod);
    if (d is null || d.SuresiDoldu(Gorunum.TurkiyeSaati()) || !Gorunum.EsitMi(a, d.SahipAnahtari) || depo.AlbumSayisi(d.Id) == 0) return Results.NotFound();
    return Results.File(depo.AlbumZip(d), "application/zip", $"{d.Kod}-ani-albumu.zip");
});
app.MapGet("/yonetim/album.zip", (string? id, DavetiyeDeposu depo) =>
{
    var d = depo.Bul(id);
    if (d is null || depo.AlbumSayisi(d.Id) == 0) return Results.NotFound();
    return Results.File(depo.AlbumZip(d), "application/zip", $"{d.Kod}-ani-albumu.zip");
}).RequireAuthorization();

// Davetiyelerde kişisel bilgi (isim, adres) var: arama motorları yalnızca tanıtım sayfalarını görsün
static string Kok(HttpRequest r) => $"{r.Scheme}://{r.Host.ToUriComponent()}";
app.MapGet("/robots.txt", (HttpRequest r) => Results.Text(Seo.Robots(Kok(r)), "text/plain; charset=utf-8"));
app.MapGet("/sitemap.xml", (HttpRequest r, SiteDeposu site, SayfaDeposu sayfalar, TasarimKatalogu katalog) =>
    Results.Text(Seo.SiteHaritasi(Kok(r), site.SonGuncelleme, sayfalar.Yayinda(), katalog.Liste().Select(t => t.Slug)), "application/xml; charset=utf-8"));

app.Run();

/// <summary>Formdaki boş metin kutularını null yerine "" olarak bağlar.</summary>
sealed class BosMetinSaglayici : IDisplayMetadataProvider
{
    public void CreateDisplayMetadata(DisplayMetadataProviderContext context)
    {
        if (context.Key.ModelType == typeof(string)) context.DisplayMetadata.ConvertEmptyStringToNull = false;
    }
}

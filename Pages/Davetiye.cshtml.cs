using DavetiyeWeb.Models;
using DavetiyeWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DavetiyeWeb.Pages;

/// <summary>Davetiye sayfasını çizmek için gereken her şey (yönetim önizlemesi de bunu kullanır).</summary>
public record DavetiyeGorunumu
{
    public required Davetiye D { get; init; }
    public required string SayfaAdresi { get; init; }
    public bool Onizleme { get; init; }
    public Yanit? OncekiYanit { get; init; }
    public string? Misafir { get; init; }
    public LcvFormu Form { get; init; } = new();
    public string? Hata { get; init; }
    public bool Kaydedildi { get; init; }
    /// <summary>Anı albümüne bu istekte yüklenen fotoğraf sayısı (teşekkür mesajı için).</summary>
    public int AlbumYuklenen { get; init; }
    public string? AlbumHata { get; init; }
    public DateTime Simdi { get; init; } = Gorunum.TurkiyeSaati();
    /// <summary>Müşteri düzenleyicisindeki canlı önizleme: üst şerit yok; <see cref="AcilisAtla"/> ile açılış perdesi atlanır.</summary>
    public bool Gomulu { get; init; }
    public bool AcilisAtla { get; init; }
    /// <summary>Açılış (zarf/perde) gösterilmez, davetiye açık gelir.</summary>
    public bool AcilisGizli => AcilisAtla || Kaydedildi || Hata is not null || AlbumYuklenen > 0 || AlbumHata is not null;
}

public class LcvFormu
{
    public string Ad { get; set; } = "";
    public bool? Geliyor { get; set; }
    public int Kisi { get; set; } = 1;
    public string Telefon { get; set; } = "";
    public string Not { get; set; } = "";
    /// <summary>Bot tuzağı: gerçek ziyaretçi bu alanı görmez, doldurmaz.</summary>
    public string Web { get; set; } = "";
}

[RequestSizeLimit(64 * 1024 * 1024)]
[RequestFormLimits(MultipartBodyLengthLimit = 64 * 1024 * 1024)]
public class DavetiyeModel(DavetiyeDeposu depo, LcvSiniri sinir, AlbumSiniri albumSiniri, DosyaYukleyici yukleyici, GoruntulenmeSayaci sayac) : PageModel
{
    /// <summary>Tek seferde yüklenebilecek fotoğraf sayısı.</summary>
    public const int AlbumTekSeferde = 20;

    [BindProperty] public LcvFormu Form { get; set; } = new();
    public DavetiyeGorunumu Veri { get; private set; } = null!;

    private string CerezAdi(Davetiye d) => "lcv_" + d.Id[..12];

    public IActionResult OnGet(string kod, string? ad)
    {
        var d = Yayindaki(kod);
        if (d is null) return NotFound();
        if (d.SuresiDoldu(Services.Gorunum.TurkiyeSaati())) return SureDoldu(d);
        sayac.Say(HttpContext, d.Id);
        var onceki = depo.YanitBul(d.Id, Request.Cookies[CerezAdi(d)]);
        var misafir = string.IsNullOrWhiteSpace(ad) ? null : ad.Trim()[..Math.Min(ad.Trim().Length, 60)];
        Veri = Olustur(d, onceki, misafir, onceki is null ? new LcvFormu { Ad = misafir ?? "" } : FormdanYanit(onceki));
        return Page();
    }

    public IActionResult OnPostLcv(string kod)
    {
        var d = Yayindaki(kod);
        if (d is null) return NotFound();
        if (d.SuresiDoldu(Services.Gorunum.TurkiyeSaati())) return SureDoldu(d);
        var oncekiId = Request.Cookies[CerezAdi(d)];
        var onceki = depo.YanitBul(d.Id, oncekiId);

        string? hata = null;
        Form.Ad = (Form.Ad ?? "").Trim();
        if (!d.LcvAlinabilir(Services.Gorunum.TurkiyeSaati())) hata = "Katılım yanıtları artık alınmıyor.";
        else if (Form.Ad.Length is < 2 or > 80) hata = "Lütfen adınızı ve soyadınızı yazın.";
        else if (Form.Geliyor is null) hata = "Katılıp katılamayacağınızı seçin.";
        else if (Form.Geliyor == true && (Form.Kisi < 1 || Form.Kisi > d.AzamiKisi)) hata = $"Kişi sayısı 1 ile {d.AzamiKisi} arasında olmalı.";
        else if ((Form.Telefon ?? "").Length > 30 || (Form.Not ?? "").Length > 500) hata = "Telefon veya not çok uzun.";

        // Bot tuzağı doluysa sessizce başarılı göster, kaydetme
        if (hata is null && !string.IsNullOrEmpty(Form.Web))
        {
            Veri = Olustur(d, onceki, null, Form, kaydedildi: true);
            return Page();
        }
        if (hata is null && onceki is null && !sinir.IzinVar(Services.Gorunum.Ip(HttpContext)))
            hata = "Çok fazla yanıt gönderildi. Lütfen biraz sonra tekrar deneyin.";

        if (hata is not null)
        {
            Veri = Olustur(d, onceki, null, Form, hata);
            return Page();
        }

        var yanit = depo.YanitKaydet(d.Id, new Yanit
        {
            Ad = Form.Ad,
            Geliyor = Form.Geliyor == true,
            Kisi = Form.Geliyor == true ? Form.Kisi : 0,
            Telefon = (Form.Telefon ?? "").Trim(),
            Not = (Form.Not ?? "").Trim()
        }, onceki?.Id);

        // Aynı tarayıcıdan tekrar gönderilirse yeni kayıt açılmaz, bu yanıt güncellenir
        Response.Cookies.Append(CerezAdi(d), yanit.Id, new CookieOptions
        {
            HttpOnly = true, SameSite = SameSiteMode.Lax, Secure = Request.IsHttps,
            Path = "/" + d.Kod, Expires = DateTimeOffset.UtcNow.AddYears(1)
        });
        return Redirect($"/{d.Kod}?kaydedildi=1#lcv");
    }

    public async Task<IActionResult> OnPostAlbumAsync(string kod, List<IFormFile> fotolar, string? yukleyen, string? web)
    {
        var d = Yayindaki(kod);
        if (d is null) return NotFound();
        var simdi = Services.Gorunum.TurkiyeSaati();
        if (d.SuresiDoldu(simdi)) return SureDoldu(d);
        var onceki = depo.YanitBul(d.Id, Request.Cookies[CerezAdi(d)]);
        IActionResult Hata(string mesaj)
        {
            Veri = Olustur(d, onceki, null, onceki is null ? new LcvFormu() : FormdanYanit(onceki)) with { AlbumHata = mesaj };
            return Page();
        }

        var dosyalar = fotolar.Where(f => f.Length > 0).ToList();
        if (!string.IsNullOrEmpty(web)) return Redirect($"/{d.Kod}?yuklendi={dosyalar.Count}#album"); // bot tuzağı
        if (!d.AlbumYuklenebilir(simdi)) return Hata("Anı albümü şu an fotoğraf kabul etmiyor.");
        if (dosyalar.Count == 0) return Hata("Lütfen en az bir fotoğraf seçin.");
        if (dosyalar.Count > AlbumTekSeferde) return Hata($"Tek seferde en fazla {AlbumTekSeferde} fotoğraf yükleyebilirsiniz.");
        if (depo.AlbumSayisi(d.Id) + dosyalar.Count > Davetiye.AzamiAlbum) return Hata("Albüm doldu, daha fazla fotoğraf eklenemiyor.");
        if (!albumSiniri.IzinVar(Services.Gorunum.Ip(HttpContext), dosyalar.Count)) return Hata("Çok fazla fotoğraf yüklendi. Lütfen biraz sonra tekrar deneyin.");

        var ad = (yukleyen ?? "").Trim();
        if (ad.Length > 60) ad = ad[..60];
        var yeni = new List<AlbumFoto>();
        string? hata = null;
        foreach (var f in dosyalar)
        {
            var (yol, h) = await yukleyici.GorselKaydetAsync(f);
            if (h is not null) { hata = $"{f.FileName}: {h}"; continue; }
            yeni.Add(new AlbumFoto { Yol = yol!, Ad = ad });
        }
        foreach (var x in depo.AlbumeEkle(d.Id, yeni)) { yukleyici.Sil(x.Yol); yeni.Remove(x); }
        if (yeni.Count == 0) return Hata(hata ?? "Fotoğraflar yüklenemedi.");
        return Redirect($"/{d.Kod}?yuklendi={yeni.Count}#album");
    }

    /// <summary>Yayındaki davetiye; süresi dolup pasife alınan da döner (teşekkür sayfası gösterilir).</summary>
    private Davetiye? Yayindaki(string kod)
    {
        var d = depo.KodlaBul(kod?.ToLowerInvariant());
        return d is { Yayinda: true } or { Pasif: true } ? d : null;
    }

    private IActionResult SureDoldu(Davetiye d)
    {
        Response.StatusCode = StatusCodes.Status410Gone;
        return Partial("_SureDoldu", d);
    }

    private DavetiyeGorunumu Olustur(Davetiye d, Yanit? onceki, string? misafir, LcvFormu form, string? hata = null, bool kaydedildi = false) => new()
    {
        D = d,
        SayfaAdresi = $"{Request.Scheme}://{Request.Host.ToUriComponent()}/{d.Kod}",
        OncekiYanit = onceki,
        Misafir = misafir,
        Form = form,
        Hata = hata,
        Kaydedildi = kaydedildi || (Request.Query["kaydedildi"] == "1" && onceki is not null),
        AlbumYuklenen = int.TryParse(Request.Query["yuklendi"], out var y) ? Math.Clamp(y, 0, AlbumTekSeferde) : 0
    };

    internal static LcvFormu FormdanYanit(Yanit y) => new()
    {
        Ad = y.Ad, Geliyor = y.Geliyor, Kisi = Math.Max(1, y.Kisi), Telefon = y.Telefon, Not = y.Not
    };
}

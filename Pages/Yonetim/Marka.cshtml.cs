using DavetiyeWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DavetiyeWeb.Pages.Yonetim;

public class MarkaModel(AyarDeposu ayarlar, DosyaYukleyici yukleyici, VeriYollari yollar) : PageModel
{
    [BindProperty] public IFormFile? Logo { get; set; }
    [BindProperty] public bool LogoKaldir { get; set; }
    [BindProperty] public string MarkaAdi { get; set; } = "";
    [BindProperty] public bool MarkaAdiGoster { get; set; }
    [BindProperty] public string BakimBaslik { get; set; } = "";
    [BindProperty] public string BakimMetin { get; set; } = "";

    public string LogoYolu { get; private set; } = "";
    public bool LogoVar => yukleyici.DiskYolu(LogoYolu) is not null;
    public string? Hata { get; private set; }

    public void OnGet()
    {
        var a = ayarlar.Oku();
        LogoYolu = a.LogoYolu;
        MarkaAdi = a.MarkaAdi;
        MarkaAdiGoster = a.MarkaAdiGoster;
        BakimBaslik = a.BakimBaslik;
        BakimMetin = a.BakimMetin;
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var a = ayarlar.Oku().Kopya();
        LogoYolu = a.LogoYolu;
        MarkaAdi = (MarkaAdi ?? "").Trim();
        BakimBaslik = (BakimBaslik ?? "").Trim();
        BakimMetin = (BakimMetin ?? "").Trim();

        if (MarkaAdi.Length is 0 or > 40) Hata = "Marka adı 1–40 karakter olmalı.";
        else if (BakimBaslik.Length is 0 or > 80) Hata = "Güncelleme sayfası başlığı 1–80 karakter olmalı.";
        else if (BakimMetin.Length is 0 or > 240) Hata = "Güncelleme sayfası açıklaması 1–240 karakter olmalı.";
        else if (Logo is { Length: > BakimSayfasi.AzamiLogo }) Hata = "Logo en fazla 1 MB olabilir.";
        if (Hata is not null) return Page();

        var eskiLogo = a.LogoYolu;
        if (Logo is { Length: > 0 })
        {
            var (yol, hata) = await yukleyici.GorselKaydetAsync(Logo);
            if (hata is not null) { Hata = hata; return Page(); }
            a.LogoYolu = yol!;
        }
        else if (LogoKaldir)
        {
            a.LogoYolu = "";
        }

        a.MarkaAdi = MarkaAdi;
        a.MarkaAdiGoster = MarkaAdiGoster;
        a.BakimBaslik = BakimBaslik;
        a.BakimMetin = BakimMetin;
        ayarlar.Kaydet(a);
        if (eskiLogo != a.LogoYolu) yukleyici.Sil(eskiLogo);

        TempData["Bilgi"] = "Logo ve marka ayarları kaydedildi. Güncelleme sayfası bir sonraki yayında bu hâliyle görünür.";
        return RedirectToPage();
    }

    /// <summary>Kayıtlı ayarlarla üretilen güncelleme sayfasını gösterir.</summary>
    public IActionResult OnGetOnizle()
    {
        var a = ayarlar.Oku();
        return Content(BakimSayfasi.Uret(a, BakimSayfasi.LogoVerisi(a.LogoYolu, yollar)), "text/html; charset=utf-8");
    }
}

using DavetiyeWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DavetiyeWeb.Pages.Yonetim;

public class MarkaModel(AyarDeposu ayarlar, SiteDeposu site, DosyaYukleyici yukleyici, BakimYazici bakim) : PageModel
{
    [BindProperty] public string MarkaAdi { get; set; } = "";
    [BindProperty] public bool MarkaAdiGoster { get; set; }
    [BindProperty] public string BakimBaslik { get; set; } = "";
    [BindProperty] public string BakimMetin { get; set; } = "";

    /// <summary>Site içeriğinde yüklü logo; yoksa null.</summary>
    public string? LogoYolu { get; private set; }
    public bool LogoBuyuk { get; private set; }
    public string? Hata { get; private set; }

    public void OnGet()
    {
        var a = ayarlar.Oku();
        MarkaAdi = a.MarkaAdi;
        MarkaAdiGoster = a.MarkaAdiGoster;
        BakimBaslik = a.BakimBaslik;
        BakimMetin = a.BakimMetin;
        LogoDoldur();
    }

    public IActionResult OnPost()
    {
        MarkaAdi = (MarkaAdi ?? "").Trim();
        BakimBaslik = (BakimBaslik ?? "").Trim();
        BakimMetin = (BakimMetin ?? "").Trim();

        if (MarkaAdi.Length is 0 or > 40) Hata = "Marka adı 1–40 karakter olmalı.";
        else if (BakimBaslik.Length is 0 or > 80) Hata = "Güncelleme sayfası başlığı 1–80 karakter olmalı.";
        else if (BakimMetin.Length is 0 or > 240) Hata = "Güncelleme sayfası açıklaması 1–240 karakter olmalı.";
        if (Hata is not null) { LogoDoldur(); return Page(); }

        var a = ayarlar.Oku().Kopya();
        a.MarkaAdi = MarkaAdi;
        a.MarkaAdiGoster = MarkaAdiGoster;
        a.BakimBaslik = BakimBaslik;
        a.BakimMetin = BakimMetin;
        ayarlar.Kaydet(a);

        TempData["Bilgi"] = "Kaydedildi. Güncelleme sayfası bir sonraki yayında bu hâliyle görünür.";
        return RedirectToPage();
    }

    /// <summary>Kayıtlı ayarlarla üretilen güncelleme sayfasını gösterir.</summary>
    public IActionResult OnGetOnizle() => Content(bakim.Onizleme(), "text/html; charset=utf-8");

    private void LogoDoldur()
    {
        var disk = yukleyici.DiskYolu(site.Oku().LogoYolu);
        LogoYolu = disk is null ? null : site.Oku().LogoYolu;
        LogoBuyuk = disk is not null && new FileInfo(disk).Length > BakimSayfasi.AzamiLogo;
    }
}

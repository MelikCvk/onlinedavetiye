using DavetiyeWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DavetiyeWeb.Pages.Yonetim;

/// <summary>İlk açılışta yönetici hesabı oluşturma. Kod App_Data/kurulum-kodu.txt dosyasındadır.</summary>
public class KurulumModel(YoneticiDeposu yonetici) : PageModel
{
    [BindProperty] public string Kod { get; set; } = "";
    [BindProperty] public string KullaniciAdi { get; set; } = "";
    [BindProperty] public string Sifre { get; set; } = "";
    [BindProperty] public string SifreTekrar { get; set; } = "";
    public string? Hata { get; private set; }

    public IActionResult OnGet() => yonetici.KurulduMu ? RedirectToPage("/Yonetim/Oturum") : Page();

    public async Task<IActionResult> OnPostAsync()
    {
        if (yonetici.KurulduMu) return RedirectToPage("/Yonetim/Oturum");

        Hata = Sifre != SifreTekrar ? "Şifreler birbirini tutmuyor." : yonetici.KurulumYap(Kod, KullaniciAdi, Sifre);
        if (Hata is not null)
        {
            Sifre = SifreTekrar = "";
            return Page();
        }

        await YonetimOturumu.GirisYapAsync(HttpContext, yonetici);
        TempData["Bilgi"] = "Hesabınız oluşturuldu. Hoş geldiniz!";
        return RedirectToPage("/Yonetim/Index");
    }
}

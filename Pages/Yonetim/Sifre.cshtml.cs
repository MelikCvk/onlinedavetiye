using DavetiyeWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DavetiyeWeb.Pages.Yonetim;

public class SifreModel(YoneticiDeposu yonetici) : PageModel
{
    [BindProperty] public string KullaniciAdi { get; set; } = "";
    [BindProperty] public string Mevcut { get; set; } = "";
    [BindProperty] public string Yeni { get; set; } = "";
    [BindProperty] public string YeniTekrar { get; set; } = "";
    [TempData] public string? Bilgi { get; set; }
    public string? Hata { get; private set; }

    public void OnGet() => KullaniciAdi = yonetici.KullaniciAdi;

    public async Task<IActionResult> OnPostAsync()
    {
        Hata = Yeni != YeniTekrar ? "Yeni şifreler birbirini tutmuyor." : yonetici.SifreDegistir(Mevcut, Yeni, KullaniciAdi);
        if (Hata is not null)
        {
            Mevcut = Yeni = YeniTekrar = "";
            return Page();
        }
        // Damga değişti: bu oturumu yeni damgayla yenile, diğer cihazlardakiler kapanır
        await YonetimOturumu.GirisYapAsync(HttpContext, yonetici);
        Bilgi = "Hesap bilgileri güncellendi. Diğer cihazlardaki oturumlar kapatıldı.";
        return RedirectToPage();
    }
}

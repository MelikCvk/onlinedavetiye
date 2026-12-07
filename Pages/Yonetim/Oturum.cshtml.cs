using DavetiyeWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DavetiyeWeb.Pages.Yonetim;

public class OturumModel(YoneticiDeposu yonetici) : PageModel
{
    [BindProperty] public string KullaniciAdi { get; set; } = "";
    [BindProperty] public string Sifre { get; set; } = "";
    [BindProperty(SupportsGet = true)] public string? ReturnUrl { get; set; }
    public string? Hata { get; private set; }

    public IActionResult OnGet() =>
        User.Identity?.IsAuthenticated == true ? Redirect(Donus()) : Page();

    public async Task<IActionResult> OnPostAsync()
    {
        switch (yonetici.Dogrula(KullaniciAdi, Sifre, YonetimOturumu.Ip(HttpContext)))
        {
            case GirisSonucu.Basarili:
                await YonetimOturumu.GirisYapAsync(HttpContext, yonetici);
                return Redirect(Donus());
            case GirisSonucu.Kilitli:
                Hata = "Çok sayıda hatalı deneme yapıldı. 15 dakika sonra tekrar deneyin.";
                break;
            default:
                Hata = "Kullanıcı adı veya şifre hatalı.";
                break;
        }
        Sifre = "";
        return Page();
    }

    private string Donus() =>
        !string.IsNullOrEmpty(ReturnUrl) && Url.IsLocalUrl(ReturnUrl) && ReturnUrl.StartsWith("/yonetim", StringComparison.OrdinalIgnoreCase)
            ? ReturnUrl : "/yonetim";
}

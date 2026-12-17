using DavetiyeWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DavetiyeWeb.Pages.Yonetim;

/// <summary>Şifremi unuttum: kod sunucuya (App_Data/sifre-yenileme-kodu.txt) yazılır, buradan yeni şifre belirlenir.</summary>
public class SifreYenileModel(YoneticiDeposu yonetici) : PageModel
{
    [BindProperty] public string Kod { get; set; } = "";
    [BindProperty] public string KullaniciAdi { get; set; } = "";
    [BindProperty] public string Sifre { get; set; } = "";
    [BindProperty] public string SifreTekrar { get; set; } = "";
    public string? Hata { get; private set; }
    public bool KodOlusturuldu { get; private set; }

    public void OnGet(int? olustu) => KodOlusturuldu = olustu == 1;

    public IActionResult OnPostKod()
    {
        yonetici.YenilemeKoduUret(YonetimOturumu.Ip(HttpContext));
        // Yönlendir: sayfa yenilenince kod tekrar üretilmesin, form doğru adrese gönderilsin
        return RedirectToPage(new { olustu = 1 });
    }

    public async Task<IActionResult> OnPostAsync()
    {
        KodOlusturuldu = true; // form açık kalsın
        Hata = Sifre != SifreTekrar ? "Şifreler birbirini tutmuyor." : yonetici.SifreYenile(Kod, KullaniciAdi, Sifre);
        if (Hata is not null)
        {
            Sifre = SifreTekrar = "";
            return Page();
        }

        await YonetimOturumu.GirisYapAsync(HttpContext, yonetici);
        TempData["Bilgi"] = "Şifreniz yenilendi. Diğer cihazlardaki oturumlar kapatıldı.";
        return RedirectToPage("/Yonetim/Index");
    }
}

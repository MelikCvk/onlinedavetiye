using DavetiyeWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DavetiyeWeb.Pages.Yonetim;

public class CopKutusuModel(DavetiyeDeposu depo) : PageModel
{
    public IReadOnlyList<DavetiyeDeposu.SilinenDavetiye> Liste { get; private set; } = [];

    public void OnGet() => Liste = depo.Silinenler();

    public IActionResult OnPostGeriYukle(string? anahtar)
    {
        var (d, mesaj) = depo.GeriYukle(anahtar);
        TempData["Bilgi"] = mesaj;
        return d is null ? RedirectToPage() : RedirectToPage("/Yonetim/Duzenle", new { id = d.Id });
    }

    public IActionResult OnPostSil(string? anahtar)
    {
        TempData["Bilgi"] = depo.KaliciSil(anahtar) ? "Kayıt kalıcı olarak silindi." : "Kayıt çöp kutusunda bulunamadı.";
        return RedirectToPage();
    }
}

using DavetiyeWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DavetiyeWeb.Pages.Yonetim;

/// <summary>Taslak dahil ek sayfanın yönetici önizlemesi.</summary>
public class SayfaOnizleModel(SiteDeposu site, SayfaDeposu sayfalar) : PageModel
{
    public VitrinSayfaGorunum Gorunum { get; private set; } = null!;

    public IActionResult OnGet(string id)
    {
        if (sayfalar.Bul(id) is not { } p) return NotFound();
        Gorunum = new(new VitrinCerceve(site.Oku(), true, sayfalar.Yayinda()), p, Onizleme: true);
        return Page();
    }
}

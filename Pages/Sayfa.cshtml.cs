using DavetiyeWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DavetiyeWeb.Pages;

/// <summary>Yönetim panelinden oluşturulan ek sayfa: /sayfa/{kod}. Taslaklar yalnızca panelden önizlenir.</summary>
public class SayfaModel(SiteDeposu site, SayfaDeposu sayfalar) : PageModel
{
    public VitrinSayfaGorunum Gorunum { get; private set; } = null!;

    public IActionResult OnGet(string kod)
    {
        if (sayfalar.KodlaBul(kod?.ToLowerInvariant()) is not { Yayinda: true } p) return NotFound();
        Gorunum = new(new VitrinCerceve(site.Oku(), true, sayfalar.Yayinda()), p);
        return Page();
    }
}

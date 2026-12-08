using DavetiyeWeb.Models;
using DavetiyeWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DavetiyeWeb.Pages.Yonetim;

public class SayfalarModel(SayfaDeposu sayfalar) : PageModel
{
    public IReadOnlyList<SiteSayfa> Liste { get; private set; } = [];

    public void OnGet() => Liste = sayfalar.Hepsi();

    public IActionResult OnPostTasi(string id, int yon)
    {
        sayfalar.Tasi(id, Math.Sign(yon));
        return Redirect(Url.Page("/Yonetim/Sayfalar") + "#s-" + id);
    }
}

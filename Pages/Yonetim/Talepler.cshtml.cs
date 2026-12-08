using DavetiyeWeb.Models;
using DavetiyeWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DavetiyeWeb.Pages.Yonetim;

public class TaleplerModel(TalepDeposu talepler) : PageModel
{
    public IReadOnlyList<Talep> Liste { get; private set; } = [];

    public void OnGet() => Liste = talepler.Hepsi();

    public IActionResult OnPostIsaretle(string id, bool okundu) { talepler.Isaretle(id, okundu); return Redirect(Url.Page("/Yonetim/Talepler") + "#t-" + id); }
    public IActionResult OnPostTumunuOku() { talepler.TumunuOku(); return RedirectToPage(); }
    public IActionResult OnPostSil(string id) { talepler.Sil(id); TempData["Bilgi"] = "Talep silindi."; return RedirectToPage(); }
}

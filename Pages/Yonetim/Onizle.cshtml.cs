using DavetiyeWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DavetiyeWeb.Pages.Yonetim;

/// <summary>Davetiyeyi (taslak olsa da) misafirin göreceği haliyle gösterir; LCV gönderimi kapalıdır.</summary>
public class OnizleModel(DavetiyeDeposu depo) : PageModel
{
    public DavetiyeGorunumu Veri { get; private set; } = null!;

    public IActionResult OnGet(string? id, string? ad)
    {
        var d = depo.Bul(id);
        if (d is null) return NotFound();
        Veri = new DavetiyeGorunumu
        {
            D = d,
            SayfaAdresi = $"{Request.Scheme}://{Request.Host.ToUriComponent()}/{d.Kod}",
            Onizleme = true,
            Misafir = string.IsNullOrWhiteSpace(ad) ? null : ad.Trim()
        };
        return Page();
    }
}

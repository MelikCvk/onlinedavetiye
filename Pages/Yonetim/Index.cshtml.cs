using DavetiyeWeb.Models;
using DavetiyeWeb.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DavetiyeWeb.Pages.Yonetim;

public class IndexModel(DavetiyeDeposu depo) : PageModel
{
    public IReadOnlyList<(Davetiye D, YanitOzeti O)> Liste { get; private set; } = [];
    public string Kok { get; private set; } = "";

    public void OnGet()
    {
        Kok = $"{Request.Scheme}://{Request.Host.ToUriComponent()}";
        var simdi = Gorunum.TurkiyeSaati().Date;
        // Önce yaklaşan etkinlikler (en yakın üstte), sonra geçmişler
        Liste = depo.Hepsi()
            .Select(d => (d, depo.Ozet(d.Id)))
            .OrderBy(x => x.d.Tarih < simdi)
            .ThenBy(x => x.d.Tarih < simdi ? -x.d.Tarih.Ticks : x.d.Tarih.Ticks)
            .ToList();
    }
}

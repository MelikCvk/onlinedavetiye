using DavetiyeWeb.Models;
using DavetiyeWeb.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DavetiyeWeb.Pages.Yonetim;

public class IndexModel(DavetiyeDeposu depo) : PageModel
{
    public IReadOnlyList<(Davetiye D, YanitOzeti O)> Liste { get; private set; } = [];
    public string Kok { get; private set; } = "";

    public IReadOnlyList<(Davetiye D, YanitOzeti O)> Pasifler { get; private set; } = [];

    public void OnGet()
    {
        // Sunucu uygulamayı boşta durdurmuş olabilir: süresi dolanları burada da temizle
        depo.SuresiDolanlariTemizle();
        Kok = $"{Request.Scheme}://{Request.Host.ToUriComponent()}";
        var simdi = Gorunum.TurkiyeSaati().Date;
        // Önce yaklaşan etkinlikler (en yakın üstte), sonra geçmişler
        Pasifler = depo.Hepsi().Where(d => d.Pasif).OrderByDescending(d => d.Tarih).Select(d => (d, depo.Ozet(d.Id))).ToList();
        Liste = depo.Hepsi()
            .Where(d => !d.Pasif)
            .Select(d => (d, depo.Ozet(d.Id)))
            .OrderBy(x => x.d.Tarih < simdi)
            .ThenBy(x => x.d.Tarih < simdi ? -x.d.Tarih.Ticks : x.d.Tarih.Ticks)
            .ToList();
    }
}

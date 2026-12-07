using DavetiyeWeb.Models;
using DavetiyeWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DavetiyeWeb.Pages.Yonetim;

public class SablonlarModel(SablonDeposu sablonlar, DavetiyeDeposu davetiyeler) : PageModel
{
    public IReadOnlyList<(Sablon S, int Kullanim)> Liste { get; private set; } = [];

    public void OnGet()
    {
        var hepsi = davetiyeler.Hepsi();
        Liste = sablonlar.Hepsi().Select(s => (s, hepsi.Count(d => d.SablonId == s.Id))).ToList();
    }

    public IActionResult OnPostTasi(string id, int yon)
    {
        var liste = sablonlar.Hepsi().ToList();
        var i = liste.FindIndex(s => s.Id == id);
        var j = i + yon;
        if (i < 0 || j < 0 || j >= liste.Count) return RedirectToPage();
        (liste[i], liste[j]) = (liste[j], liste[i]);
        for (var k = 0; k < liste.Count; k++)
        {
            if (liste[k].Sira == k + 1) continue;
            liste[k].Sira = k + 1;
            sablonlar.Kaydet(liste[k]);
        }
        return Redirect(Url.Page("/Yonetim/Sablonlar") + "#s-" + id);
    }
}

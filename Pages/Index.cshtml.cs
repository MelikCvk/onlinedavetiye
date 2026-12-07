using DavetiyeWeb.Models;
using DavetiyeWeb.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DavetiyeWeb.Pages;

public class IndexModel(DavetiyeDeposu depo) : PageModel
{
    /// <summary>Yayındaki satış demoları: (kod, düzen adı, isimler, kapak).</summary>
    public List<(string Kod, string Duzen, string Isimler, string? Kapak)> Demolar { get; } = [];

    public void OnGet()
    {
        foreach (var kod in new[] { "ornek-araba", "ornek", "ornek-kapadokya", "ornek-bogaz", "ornek-gece", "ornek-editoryal", "ornek-botanik", "ornek-kina", "ornek-mektup", "ornek-masal", "ornek-kemer", "ornek-klasik" })
        {
            if (depo.KodlaBul(kod) is not { Yayinda: true } d) continue;
            var duzen = (Stiller.Liste.FirstOrDefault(s => s.Kod == d.Stil).Ad ?? "Klasik").Replace("İmza · ", "").Replace("Sahne · ", "");
            Demolar.Add((kod, duzen, d.Isimler, Gorunum.GuvenliYol(d.KapakYolu) ? d.KapakYolu : null));
        }
    }
}

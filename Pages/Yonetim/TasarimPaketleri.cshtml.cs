using DavetiyeWeb.Models;
using DavetiyeWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DavetiyeWeb.Pages.Yonetim;

/// <summary>Tasarımları vitrindeki paketlere (Klasik / İmza / Premium) dağıtma.</summary>
public class TasarimPaketleriModel(TasarimPaketDeposu paketler, DavetiyeDeposu depo) : PageModel
{
    public record Satir(string Kod, string Ad, string Aciklama, string Paket, string Varsayilan, string? Ornek);

    public List<Satir> Satirlar { get; } = [];

    [BindProperty] public Dictionary<string, string> Secim { get; set; } = [];

    public void OnGet()
    {
        var ornekler = depo.Hepsi().Where(d => d.Demo && d.Yayinda && !d.Pasif)
            .GroupBy(d => d.Stil).ToDictionary(g => g.Key, g => g.OrderBy(d => d.Kod.Length).First().Kod);
        foreach (var (kod, ad, aciklama) in Stiller.Liste)
        {
            var temiz = ad.Replace("İmza · ", "").Replace("Premium · ", "");
            Satirlar.Add(new(kod, temiz, aciklama, paketler.Paket(kod), Stiller.Paket(kod), ornekler.GetValueOrDefault(kod)));
        }
    }

    public IActionResult OnPost()
    {
        // Formda olmayan tasarım mevcut paketinde kalır
        var tumu = Stiller.Liste.ToDictionary(s => s.Kod, s => Secim.TryGetValue(s.Kod, out var p) ? p : paketler.Paket(s.Kod));
        paketler.Kaydet(tumu);
        TempData["Bilgi"] = "Tasarım paketleri kaydedildi. Ana sayfadaki rozetler, filtre sayıları ve Premium vitrini hemen güncellendi.";
        return RedirectToPage();
    }

    public IActionResult OnPostSifirla()
    {
        paketler.Kaydet(new Dictionary<string, string>());
        TempData["Bilgi"] = "Tüm tasarımlar varsayılan paketlerine döndürüldü.";
        return RedirectToPage();
    }
}

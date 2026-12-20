using DavetiyeWeb.Models;
using DavetiyeWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DavetiyeWeb.Pages.Yonetim;

/// <summary>Tasarımları vitrindeki paketlere (Klasik / İmza / Premium) dağıtma ve vitrin sırası (sıra no, öne çıkar, gizle).</summary>
public class TasarimPaketleriModel(TasarimPaketDeposu paketler, VitrinSirasiDeposu vitrin, DavetiyeDeposu depo, GoruntulenmeSayaci sayac) : PageModel
{
    public record Satir(string Kod, string Ad, string Aciklama, string Paket, string Varsayilan, string? Ornek, VitrinSirasiDeposu.Ayar Vitrin, int Acilis);

    public List<Satir> Satirlar { get; } = [];

    [BindProperty] public Dictionary<string, string> Secim { get; set; } = [];
    [BindProperty] public Dictionary<string, string?> Sira { get; set; } = [];
    [BindProperty] public Dictionary<string, string?> One { get; set; } = [];
    [BindProperty] public Dictionary<string, string?> Gizli { get; set; } = [];

    public void OnGet()
    {
        var demolar = depo.Hepsi().Where(d => d.Demo && d.Yayinda && !d.Pasif).GroupBy(d => d.Stil).ToList();
        var ornekler = demolar.ToDictionary(g => g.Key, g => g.OrderBy(d => d.Kod.Length).First().Kod);
        var acilis = demolar.ToDictionary(g => g.Key, g => g.Sum(d => sayac.Sayi(d.Id)));
        var liste = new List<Satir>();
        foreach (var (kod, ad, aciklama) in Stiller.Liste)
        {
            var temiz = ad.Replace("İmza · ", "").Replace("Premium · ", "");
            liste.Add(new(kod, temiz, aciklama, paketler.Paket(kod), Stiller.Paket(kod), ornekler.GetValueOrDefault(kod), vitrin.Oku(kod), acilis.GetValueOrDefault(kod)));
        }
        // Vitrindeki sırayla; gizlenenler en sonda
        Satirlar.AddRange(liste.OrderBy(s => s.Vitrin.Gizli).ThenBy(s => VitrinSirasiDeposu.Anahtar(s.Vitrin)));
    }

    public IActionResult OnPost()
    {
        // Formda olmayan tasarım mevcut paketinde ve vitrin yerinde kalır (her satırda bir paket seçili olduğundan Secim satırın formda olduğunu gösterir)
        var tumu = Stiller.Liste.ToDictionary(s => s.Kod, s => Secim.TryGetValue(s.Kod, out var p) ? p : paketler.Paket(s.Kod));
        paketler.Kaydet(tumu);
        vitrin.Kaydet(Stiller.Liste.ToDictionary(s => s.Kod, s => Secim.ContainsKey(s.Kod)
            ? new VitrinSirasiDeposu.Ayar(VitrinSirasiDeposu.SiraNo(Sira.GetValueOrDefault(s.Kod)), One.ContainsKey(s.Kod), Gizli.ContainsKey(s.Kod))
            : vitrin.Oku(s.Kod)));
        TempData["Bilgi"] = "Kaydedildi. Ana sayfadaki paketler, rozetler ve vitrin sırası hemen güncellendi.";
        return RedirectToPage();
    }

    public IActionResult OnPostSifirla()
    {
        paketler.Kaydet(new Dictionary<string, string>());
        TempData["Bilgi"] = "Tüm tasarımlar varsayılan paketlerine döndürüldü.";
        return RedirectToPage();
    }

    public IActionResult OnPostVitrinSifirla()
    {
        vitrin.Kaydet(new Dictionary<string, VitrinSirasiDeposu.Ayar>());
        TempData["Bilgi"] = "Vitrin sırası varsayılana döndü: önerilen tasarımlar başta, gizlenen tasarım yok.";
        return RedirectToPage();
    }
}

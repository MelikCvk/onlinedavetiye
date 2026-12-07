using DavetiyeWeb.Models;
using DavetiyeWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DavetiyeWeb.Pages.Yonetim;

[RequestSizeLimit(16 * 1024 * 1024)]
public class MuziklerModel(MuzikKutuphanesi kutuphane, DavetiyeDeposu depo) : PageModel
{
    public IReadOnlyList<(string Kod, string Ad, string Yol, bool Hazir, int Kullanim, string? Id)> Liste { get; private set; } = [];
    public string? Hata { get; private set; }

    public void OnGet() => Doldur();

    public async Task<IActionResult> OnPostAsync(string ad, IFormFile? dosya)
    {
        if (string.IsNullOrWhiteSpace(ad) || ad.Trim().Length > 60) Hata = "Şarkıya 1–60 karakterlik bir ad verin.";
        else if (dosya is null || dosya.Length == 0) Hata = "MP3 veya M4A dosyası seçin.";
        else Hata = await kutuphane.EkleAsync(ad, dosya);
        if (Hata is not null) { Doldur(); return Page(); }
        TempData["Bilgi"] = $"“{ad.Trim()}” kütüphaneye eklendi. Artık her davetiyede seçebilirsiniz.";
        return RedirectToPage();
    }

    public IActionResult OnPostSil(string id)
    {
        var m = kutuphane.Hepsi().FirstOrDefault(x => x.Id == id);
        if (m is null) return RedirectToPage();
        var kullanan = depo.Hepsi().Count(d => d.MuzikYolu == m.Yol);
        if (kullanan > 0) TempData["Bilgi"] = $"“{m.Ad}” {kullanan} davetiyede kullanılıyor; önce o davetiyelerde başka müzik seçin.";
        else { kutuphane.Sil(id); TempData["Bilgi"] = $"“{m.Ad}” silindi."; }
        return RedirectToPage();
    }

    private void Doldur()
    {
        var hepsi = depo.Hepsi();
        var kutup = kutuphane.Hepsi().ToDictionary(m => m.Yol, m => m.Id);
        Liste = kutuphane.Secenekler()
            .Select(s => (s.Kod, s.Ad, s.Yol, s.Hazir, hepsi.Count(d => d.MuzikYolu == s.Yol), kutup.GetValueOrDefault(s.Yol)))
            .ToList();
    }
}

using DavetiyeWeb.Models;
using DavetiyeWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DavetiyeWeb.Pages.Yonetim;

public class SayfaDuzenleModel(SayfaDeposu sayfalar, DosyaYukleyici yukleyici) : PageModel
{
    [BindProperty] public SiteSayfa Sayfa { get; set; } = new();
    [BindProperty] public IFormFile? Gorsel { get; set; }
    [BindProperty] public bool GorselKaldir { get; set; }
    public bool Yeni { get; private set; }
    public string? Hata { get; private set; }

    public IActionResult OnGet(string? id)
    {
        if (id is null) { Yeni = true; Sayfa = new SiteSayfa { Yayinda = false }; return Page(); }
        if (sayfalar.Bul(id) is not { } p) return NotFound();
        Sayfa = p;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(string? id)
    {
        var eski = id is null ? null : sayfalar.Bul(id);
        if (id is not null && eski is null) return NotFound();
        Yeni = eski is null;

        var s = Sayfa;
        s.Id = eski?.Id ?? new SiteSayfa().Id;
        s.Sira = eski?.Sira ?? 0;
        s.Baslik = (s.Baslik ?? "").Trim();
        s.UstBaslik = (s.UstBaslik ?? "").Trim();
        s.Ozet = (s.Ozet ?? "").Trim();
        s.Icerik = (s.Icerik ?? "").Replace("\r\n", "\n").Trim();
        s.GorselYolu = eski?.GorselYolu;
        if (s.Baslik.Length == 0) { Hata = "Sayfa başlığı boş olamaz."; return Page(); }
        s.Kod = sayfalar.KodUret(s.Kod, s.Baslik.Replace("*", ""), s.Id);

        if (Gorsel is { Length: > 0 })
        {
            var (yol, hata) = await yukleyici.GorselKaydetAsync(Gorsel);
            if (hata is not null) { Hata = hata; return Page(); }
            yukleyici.Sil(s.GorselYolu);
            s.GorselYolu = yol;
        }
        else if (GorselKaldir) { yukleyici.Sil(s.GorselYolu); s.GorselYolu = null; }

        sayfalar.Kaydet(s);
        TempData["Bilgi"] = s.Yayinda ? $"“{s.Baslik.Replace("*", "")}” kaydedildi ve yayında." : $"“{s.Baslik.Replace("*", "")}” taslak olarak kaydedildi.";
        return Redirect($"/yonetim/sayfa-duzenle/{s.Id}");
    }

    public IActionResult OnPostSil(string id)
    {
        if (sayfalar.Bul(id) is { } p)
        {
            yukleyici.Sil(p.GorselYolu);
            sayfalar.Sil(id);
            TempData["Bilgi"] = $"“{p.Baslik.Replace("*", "")}” silindi.";
        }
        return RedirectToPage("/Yonetim/Sayfalar");
    }
}

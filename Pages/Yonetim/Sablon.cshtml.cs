using DavetiyeWeb.Models;
using DavetiyeWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DavetiyeWeb.Pages.Yonetim;

public class SablonModel(SablonDeposu sablonlar) : PageModel
{
    [BindProperty(SupportsGet = true)] public string? Id { get; set; }
    [BindProperty] public SablonFormu Form { get; set; } = new();
    public Sablon? Mevcut { get; private set; }

    public IActionResult OnGet()
    {
        if (Id is null)
        {
            var t = Turler.Liste[0];
            var s = new Sablon { Ad = "", UstBaslik = t.Baslik, DavetMetni = t.Metin, KapanisMetni = "Sizleri aramızda görmekten mutluluk duyarız." };
            s.BilgiMetni = SablonDeposu.BilgiMetniUret(s);
            Form = FormaAktar(s);
            return Page();
        }
        Mevcut = sablonlar.Bul(Id);
        if (Mevcut is null) return NotFound();
        Form = FormaAktar(Mevcut);
        return Page();
    }

    public IActionResult OnPost()
    {
        Mevcut = Id is null ? null : sablonlar.Bul(Id);
        if (Id is not null && Mevcut is null) return NotFound();
        if (!ModelState.IsValid) return Page();

        var s = Mevcut ?? new Sablon();
        FormdanAl(s);
        if (string.IsNullOrWhiteSpace(s.BilgiMetni)) s.BilgiMetni = SablonDeposu.BilgiMetniUret(s);
        sablonlar.Kaydet(s);
        TempData["Bilgi"] = Mevcut is null ? "Şablon oluşturuldu." : "Şablon kaydedildi.";
        return RedirectToPage("/Yonetim/Sablonlar");
    }

    /// <summary>Formdaki seçimlere göre bilgi isteme metnini yeniden yazar (kaydetmeden).</summary>
    public IActionResult OnPostMetniUret()
    {
        Mevcut = Id is null ? null : sablonlar.Bul(Id);
        var s = new Sablon();
        FormdanAl(s);
        ModelState.Remove("Form.BilgiMetni");
        Form.BilgiMetni = SablonDeposu.BilgiMetniUret(s);
        ViewData["MetinYenilendi"] = true;
        return Page();
    }

    public IActionResult OnPostSil()
    {
        var s = sablonlar.Bul(Id);
        if (s is null) return NotFound();
        sablonlar.Sil(s.Id);
        TempData["Bilgi"] = $"“{s.Ad}” şablonu silindi. Bu şablonla oluşturulan davetiyeler etkilenmez.";
        return RedirectToPage("/Yonetim/Sablonlar");
    }

    private void FormdanAl(Sablon s)
    {
        var f = Form;
        s.Ad = f.Ad.Trim();
        s.Tur = Turler.Var(f.Tur) ? f.Tur : "diger";
        s.Tema = Temalar.Var(f.Tema) ? f.Tema : "altin";
        s.Stil = Stiller.Var(f.Stil) ? f.Stil : "klasik";
        s.Isim1Etiket = f.Isim1Etiket.Trim();
        s.Isim2Etiket = f.Isim2Etiket.Trim();
        s.UstBaslik = f.UstBaslik.Trim();
        s.DavetMetni = f.DavetMetni.Trim();
        s.KapanisMetni = f.KapanisMetni.Trim();
        s.AileMetni = f.AileMetni; s.Program = f.Program; s.HaritaBaglantisi = f.HaritaBaglantisi;
        s.Kapak = f.Kapak; s.Galeri = f.Galeri; s.Muzik = f.Muzik; s.Lcv = f.Lcv; s.Hediye = f.Hediye; s.Album = f.Album;
        s.AzamiKisi = Math.Clamp(f.AzamiKisi, 1, 20);
        s.LcvNotu = f.LcvNotu.Trim();
        s.BilgiMetni = f.BilgiMetni.Replace("\r", "").Trim();
    }

    private static SablonFormu FormaAktar(Sablon s) => new()
    {
        Ad = s.Ad, Tur = s.Tur, Tema = s.Tema, Stil = s.Stil, Isim1Etiket = s.Isim1Etiket, Isim2Etiket = s.Isim2Etiket,
        UstBaslik = s.UstBaslik, DavetMetni = s.DavetMetni, KapanisMetni = s.KapanisMetni,
        AileMetni = s.AileMetni, Program = s.Program, HaritaBaglantisi = s.HaritaBaglantisi,
        Kapak = s.Kapak, Galeri = s.Galeri, Muzik = s.Muzik, Lcv = s.Lcv, Hediye = s.Hediye, Album = s.Album,
        AzamiKisi = s.AzamiKisi, LcvNotu = s.LcvNotu, BilgiMetni = s.BilgiMetni
    };
}

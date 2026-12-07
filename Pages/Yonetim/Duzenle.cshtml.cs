using DavetiyeWeb.Models;
using DavetiyeWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DavetiyeWeb.Pages.Yonetim;

[RequestSizeLimit(64 * 1024 * 1024)]
[RequestFormLimits(MultipartBodyLengthLimit = 64 * 1024 * 1024)]
public class DuzenleModel(DavetiyeDeposu depo, DosyaYukleyici yukleyici) : PageModel
{
    public const int AzamiGaleri = 12;
    public const int ProgramSatiri = 6;

    [BindProperty(SupportsGet = true)] public string? Id { get; set; }
    [BindProperty] public DavetiyeFormu Form { get; set; } = new();
    [BindProperty] public IFormFile? Kapak { get; set; }
    [BindProperty] public bool KapakKaldir { get; set; }
    [BindProperty] public List<IFormFile> GaleriYeni { get; set; } = [];
    [BindProperty] public List<string> GaleriKaldir { get; set; } = [];
    [BindProperty] public IFormFile? Muzik { get; set; }
    [BindProperty] public bool MuzikKaldir { get; set; }

    /// <summary>Kayıtlı hali; yeni davetiyede null.</summary>
    public Davetiye? Mevcut { get; private set; }
    public string Kok => $"{Request.Scheme}://{Request.Host.ToUriComponent()}";

    public IActionResult OnGet()
    {
        if (Id is null)
        {
            var tur = Turler.Liste[0];
            Form = new DavetiyeFormu { Tur = tur.Kod, UstBaslik = tur.Baslik, DavetMetni = tur.Metin, KapanisMetni = "Sizleri aramızda görmekten mutluluk duyarız." };
        }
        else
        {
            Mevcut = depo.Bul(Id);
            if (Mevcut is null) return NotFound();
            Form = FormaAktar(Mevcut);
        }
        ProgramSatirlariniDoldur();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        Mevcut = Id is null ? null : depo.Bul(Id);
        if (Id is not null && Mevcut is null) return NotFound();

        Dogrula();
        if (!ModelState.IsValid) return Hatali();

        var d = Mevcut is null ? new Davetiye() : depo.Kopya(Mevcut);
        FormdanAl(d);

        // Yeni dosyaları yükle; biri hatalıysa bu istekte yüklenenleri geri sil
        var yeniDosyalar = new List<string>();
        async Task<string?> Yukle(Task<(string? Yol, string? Hata)> is_, string alan)
        {
            var (yol, hata) = await is_;
            if (hata is not null) { ModelState.AddModelError(alan, hata); return null; }
            yeniDosyalar.Add(yol!);
            return yol;
        }

        var silinecek = new List<string?>();
        if (Kapak is { Length: > 0 })
        {
            var yol = await Yukle(yukleyici.GorselKaydetAsync(Kapak), nameof(Kapak));
            if (yol is not null) { silinecek.Add(d.KapakYolu); d.KapakYolu = yol; }
        }
        else if (KapakKaldir) { silinecek.Add(d.KapakYolu); d.KapakYolu = null; }

        foreach (var k in GaleriKaldir.Where(d.Galeri.Contains).ToList()) { d.Galeri.Remove(k); silinecek.Add(k); }
        foreach (var g in GaleriYeni.Where(g => g.Length > 0))
        {
            if (d.Galeri.Count >= AzamiGaleri) { ModelState.AddModelError(nameof(GaleriYeni), $"Galeride en fazla {AzamiGaleri} fotoğraf olabilir."); break; }
            var yol = await Yukle(yukleyici.GorselKaydetAsync(g), nameof(GaleriYeni));
            if (yol is null) break;
            d.Galeri.Add(yol);
        }

        if (Muzik is { Length: > 0 })
        {
            var yol = await Yukle(yukleyici.MuzikKaydetAsync(Muzik), nameof(Muzik));
            if (yol is not null) { silinecek.Add(d.MuzikYolu); d.MuzikYolu = yol; }
        }
        else if (MuzikKaldir) { silinecek.Add(d.MuzikYolu); d.MuzikYolu = null; }

        if (!ModelState.IsValid)
        {
            foreach (var y in yeniDosyalar) yukleyici.Sil(y);
            return Hatali();
        }

        depo.Kaydet(d);
        foreach (var s in silinecek) yukleyici.Sil(s);

        TempData["Bilgi"] = Mevcut is null
            ? (d.Yayinda ? "Davetiye oluşturuldu ve yayında." : "Davetiye taslak olarak oluşturuldu. Hazır olunca “Yayında” kutusunu işaretleyin.")
            : "Değişiklikler kaydedildi.";
        return RedirectToPage(new { id = d.Id });
    }

    public IActionResult OnPostSil()
    {
        var d = depo.Bul(Id);
        if (d is null) return NotFound();
        depo.Sil(d.Id);
        TempData["Bilgi"] = $"“{d.Isimler}” davetiyesi silindi (yedeği App_Data/silinenler klasöründe).";
        return RedirectToPage("/Yonetim/Index");
    }

    public IActionResult OnPostYeniAnahtar()
    {
        var d = depo.Bul(Id);
        if (d is null) return NotFound();
        var k = depo.Kopya(d);
        k.SahipAnahtari = Davetiye.YeniAnahtar();
        depo.Kaydet(k);
        TempData["Bilgi"] = "Müşteri linki yenilendi; eski link artık açılmaz.";
        return RedirectToPage(new { id = d.Id });
    }

    private IActionResult Hatali()
    {
        ProgramSatirlariniDoldur();
        return Page();
    }

    private void Dogrula()
    {
        Form.Kod = Gorunum.KisaKod(Form.Kod);
        if (Form.Kod.Length > 0)
        {
            if (!Gorunum.GecerliKod(Form.Kod))
                ModelState.AddModelError("Form.Kod", "En az 3 karakter; yalnızca harf, rakam ve tire kullanın.");
            else if (DavetiyeDeposu.AyrilmisKodlar.Contains(Form.Kod))
                ModelState.AddModelError("Form.Kod", "Bu ad sistem tarafından kullanılıyor, başka bir ad seçin.");
            else if (depo.KodKullaniliyor(Form.Kod, Mevcut?.Id))
                ModelState.AddModelError("Form.Kod", "Bu bağlantı adı başka bir davetiyede kullanılıyor.");
        }
        if (!Gorunum.GecerliAdres(Form.HaritaBaglantisi) && Form.HaritaBaglantisi.Trim().Length > 0)
            ModelState.AddModelError("Form.HaritaBaglantisi", "https:// ile başlayan bir bağlantı yapıştırın.");
        if (Form.Tarih is { } t && Form.LcvSonTarih is { } s && s.Date > t.Date)
            ModelState.AddModelError("Form.LcvSonTarih", "Son yanıt tarihi etkinlikten sonra olamaz.");
        foreach (var (p, i) in Form.Program.Select((p, i) => (p, i)))
        {
            if ((p.Saat?.Length ?? 0) > 10 || (p.Baslik?.Length ?? 0) > 60)
                ModelState.AddModelError($"Form.Program[{i}].Baslik", "Saat en fazla 10, başlık en fazla 60 karakter olabilir.");
        }
    }

    private void FormdanAl(Davetiye d)
    {
        var f = Form;
        d.Kod = f.Kod.Length > 0 ? f.Kod : depo.BosKod(Gorunum.KisaKod($"{f.Isim1} {f.Isim2}"), d.Id);
        d.Yayinda = f.Yayinda;
        d.Tur = Turler.Var(f.Tur) ? f.Tur : "diger";
        d.UstBaslik = f.UstBaslik.Trim();
        d.Isim1 = f.Isim1.Trim();
        d.Isim2 = f.Isim2.Trim();
        d.DavetMetni = f.DavetMetni.Trim();
        d.AileMetni = f.AileMetni.Trim();
        d.KapanisMetni = f.KapanisMetni.Trim();
        d.Tarih = f.Tarih!.Value;
        d.MekanAdi = f.MekanAdi.Trim();
        d.Adres = f.Adres.Trim();
        d.HaritaBaglantisi = f.HaritaBaglantisi.Trim();
        d.Program = f.Program
            .Where(p => !string.IsNullOrWhiteSpace(p.Baslik))
            .Select(p => new ProgramMaddesi { Saat = (p.Saat ?? "").Trim(), Baslik = p.Baslik.Trim() })
            .ToList();
        d.Tema = Temalar.Var(f.Tema) ? f.Tema : "altin";
        d.LcvAcik = f.LcvAcik;
        d.LcvSonTarih = f.LcvSonTarih?.Date;
        d.AzamiKisi = f.AzamiKisi;
        d.LcvNotu = f.LcvNotu.Trim();
        d.MusteriNotu = f.MusteriNotu.Trim();
    }

    private static DavetiyeFormu FormaAktar(Davetiye d) => new()
    {
        Kod = d.Kod, Yayinda = d.Yayinda, Tur = d.Tur, UstBaslik = d.UstBaslik, Isim1 = d.Isim1, Isim2 = d.Isim2,
        DavetMetni = d.DavetMetni, AileMetni = d.AileMetni, KapanisMetni = d.KapanisMetni, Tarih = d.Tarih,
        MekanAdi = d.MekanAdi, Adres = d.Adres, HaritaBaglantisi = d.HaritaBaglantisi,
        Program = d.Program.Select(p => new ProgramMaddesi { Saat = p.Saat, Baslik = p.Baslik }).ToList(),
        Tema = d.Tema, LcvAcik = d.LcvAcik, LcvSonTarih = d.LcvSonTarih, AzamiKisi = d.AzamiKisi, LcvNotu = d.LcvNotu,
        MusteriNotu = d.MusteriNotu
    };

    private void ProgramSatirlariniDoldur()
    {
        Form.Program = Form.Program.Take(ProgramSatiri).ToList();
        while (Form.Program.Count < ProgramSatiri) Form.Program.Add(new ProgramMaddesi());
    }
}

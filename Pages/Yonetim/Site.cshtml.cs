using DavetiyeWeb.Models;
using DavetiyeWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DavetiyeWeb.Pages.Yonetim;

/// <summary>Tanıtım sayfasının (ana sayfa) tüm yazıları, logosu, görselleri ve bölümleri.</summary>
[RequestSizeLimit(30 * 1024 * 1024)]
public class SiteModel(SiteDeposu site, DosyaYukleyici yukleyici, DavetiyeDeposu depo) : PageModel
{
    [BindProperty] public SiteIcerik Form { get; set; } = new();
    [BindProperty] public IFormFile? Logo { get; set; }
    [BindProperty] public bool LogoKaldir { get; set; }
    [BindProperty] public IFormFile? Paylasim { get; set; }
    [BindProperty] public bool PaylasimKaldir { get; set; }
    [BindProperty] public IFormFile? CagriFoto { get; set; }
    [BindProperty] public bool CagriFotoKaldir { get; set; }

    public string? Hata { get; private set; }
    /// <summary>Kategorilere eklenebilecek yayındaki davetiyeler (demolar önce).</summary>
    public IReadOnlyList<(string Kod, string Ad)> Davetiyeler { get; private set; } = [];

    public void OnGet()
    {
        Form = site.Oku();
        Doldur();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var eski = site.Oku();
        var f = Form;

        // Görseller: yeni yüklenirse eskisi silinir; "kaldır" seçilirse varsayılana döner
        (f.LogoYolu, var h1) = await GorselAsync(Logo, LogoKaldir, eski.LogoYolu);
        (f.PaylasimGorseli, var h2) = await GorselAsync(Paylasim, PaylasimKaldir, eski.PaylasimGorseli);
        (f.CagriGorseli, var h3) = await GorselAsync(CagriFoto, CagriFotoKaldir, eski.CagriGorseli);
        Hata = h1 ?? h2 ?? h3;
        if (Hata is not null) { Doldur(); return Page(); }

        // Tüm satırları silinen listeler formda hiç gelmez; varsayılan içerikle dolmasın
        bool Yok(string ad) => !Request.Form.Keys.Any(k => k.StartsWith($"Form.{ad}[", StringComparison.Ordinal));
        if (Yok(nameof(f.HeroMaddeler))) f.HeroMaddeler = [];
        if (Yok(nameof(f.HeroOnizlemeler))) f.HeroOnizlemeler = [];
        if (Yok(nameof(f.Serit))) f.Serit = [];
        if (Yok(nameof(f.Kategoriler))) f.Kategoriler = [];
        if (Yok(nameof(f.Ozellikler))) f.Ozellikler = [];
        if (Yok(nameof(f.Karsilastirma))) f.Karsilastirma = [];
        if (Yok(nameof(f.Adimlar))) f.Adimlar = [];
        if (Yok(nameof(f.Sorular))) f.Sorular = [];
        if (Yok(nameof(f.AltLinkler))) f.AltLinkler = [];
        if (Yok(nameof(f.Menu))) f.Menu = [];
        if (Yok(nameof(f.Paketler))) f.Paketler = [];

        // Boş bırakılan alanlar null gelir: hepsini "" yap (görsel yolları hariç)
        BosluklariDoldur(f);
        foreach (var liste in new System.Collections.IEnumerable[] { f.Menu, f.HeroOnizlemeler, f.Serit, f.Kategoriler, f.Ozellikler, f.Karsilastirma, f.Adimlar, f.Sorular, f.AltLinkler, f.Paketler })
            foreach (var o in liste) BosluklariDoldur(o);
        f.HeroMaddeler = f.HeroMaddeler.Select(x => x ?? "").ToList();

        // Temizlik: boş satırları at, metinleri kırp
        f.WhatsApp = SiteDeposu.NumaraTemizle(f.WhatsApp);
        f.HeroMaddeler = f.HeroMaddeler.Select(Kirp).Where(x => x.Length > 0).ToList();
        f.HeroOnizlemeler = f.HeroOnizlemeler.Where(x => !Bos(x.Ad) && !Bos(x.Kod))
            .Select(x => new SiteOnizleme { Ad = Kirp(x.Ad), Kod = Kirp(x.Kod).Trim('/').Split('/').Last() }).ToList();
        f.Serit = f.Serit.Where(x => !Bos(x.Deger)).ToList();
        f.Kategoriler = f.Kategoriler.Where(x => !Bos(x.Ad)).ToList();
        f.Ozellikler = f.Ozellikler.Where(x => !Bos(x.Baslik)).ToList();
        f.Karsilastirma = f.Karsilastirma.Where(x => !Bos(x.Konu) || !Bos(x.Sag)).ToList();
        f.Adimlar = f.Adimlar.Where(x => !Bos(x.Baslik)).ToList();
        f.Sorular = f.Sorular.Where(x => !Bos(x.Soru) && !Bos(x.Cevap)).ToList();
        f.AltLinkler = f.AltLinkler.Where(x => !Bos(x.Ad) && !Bos(x.Adres)).ToList();
        f.Menu = f.Menu.Where(x => !Bos(x.Ad) && !Bos(x.Adres)).ToList();
        f.Paketler = f.Paketler.Where(x => !Bos(x.Ad)).ToList();
        f.IletisimLinki = null;
        if (f.IletisimYontemi is not ("whatsapp" or "form")) f.IletisimYontemi = "whatsapp";
        // Search Console bazen tüm etiketi verir: yalnızca content değerini al
        var dg = Kirp(f.GoogleDogrulama);
        var ci = dg.IndexOf("content=", StringComparison.OrdinalIgnoreCase);
        if (ci >= 0) dg = dg[(ci + 8)..].Trim('"', '\'', ' ', '/', '>').Split('"', '\'')[0];
        f.GoogleDogrulama = new string(dg.Where(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_').ToArray());
        f.Instagram = Kirp(f.Instagram).TrimStart('@').Split('/', StringSplitOptions.RemoveEmptyEntries).LastOrDefault() ?? "";
        f.BolumSirasi = SiteBolumleri.Duzelt(f.BolumSirasi);
        var varsayilan = new SiteIcerik();
        f.RenkVurgu = Renk(f.RenkVurgu, varsayilan.RenkVurgu);
        f.RenkKoyu = Renk(f.RenkKoyu, varsayilan.RenkKoyu);
        f.RenkZemin = Renk(f.RenkZemin, varsayilan.RenkZemin);
        foreach (var o in f.Ozellikler) if (!Ikonlar.Var(o.Ikon)) o.Ikon = "yildiz";

        site.Kaydet(f);
        TempData["Bilgi"] = "Site içeriği kaydedildi. Değişiklikler ana sayfada hemen görünür.";
        return RedirectToPage();
    }

    /// <summary>Tüm içeriği ilk hâline döndürür (WhatsApp numarası ve görseller korunur).</summary>
    public IActionResult OnPostSifirla()
    {
        var eski = site.Oku();
        site.Kaydet(new SiteIcerik { WhatsApp = eski.WhatsApp, LogoYolu = eski.LogoYolu, PaylasimGorseli = eski.PaylasimGorseli, CagriGorseli = eski.CagriGorseli });
        TempData["Bilgi"] = "Yazılar ve bölümler varsayılan hâline döndürüldü.";
        return RedirectToPage();
    }

    private async Task<(string? Yol, string? Hata)> GorselAsync(IFormFile? dosya, bool kaldir, string? eski)
    {
        if (dosya is { Length: > 0 })
        {
            var (yol, hata) = await yukleyici.GorselKaydetAsync(dosya);
            if (hata is not null) return (eski, hata);
            yukleyici.Sil(eski);
            return (yol, null);
        }
        if (kaldir) { yukleyici.Sil(eski); return (null, null); }
        return (eski, null);
    }

    private void Doldur() =>
        Davetiyeler = depo.Hepsi().Where(d => d.Yayinda && !d.Pasif)
            .OrderByDescending(d => d.Demo).ThenBy(d => d.Kod)
            .Select(d => (d.Kod, $"{d.Isimler} · {(Stiller.Liste.FirstOrDefault(s => s.Kod == d.Stil).Ad ?? "Klasik")}")).ToList();

    private static readonly HashSet<string> GorselAlanlari = [nameof(SiteIcerik.LogoYolu), nameof(SiteIcerik.PaylasimGorseli), nameof(SiteIcerik.CagriGorseli)];

    private static void BosluklariDoldur(object o)
    {
        foreach (var p in o.GetType().GetProperties())
            if (p.PropertyType == typeof(string) && p.CanWrite && !GorselAlanlari.Contains(p.Name) && p.GetValue(o) is null) p.SetValue(o, "");
    }

    private static string Renk(string? d, string varsayilan) =>
        d is { Length: 7 } && d[0] == '#' && d.Skip(1).All(Uri.IsHexDigit) ? d.ToLowerInvariant() : varsayilan;

    private static bool Bos(string? s) => string.IsNullOrWhiteSpace(s);
    private static string Kirp(string? s) => (s ?? "").Trim();
}

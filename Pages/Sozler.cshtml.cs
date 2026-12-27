using DavetiyeWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DavetiyeWeb.Pages;

/// <summary>Davetiye sözleri: /davetiye-sozleri (tüm türler) ve /davetiye-sozleri/{slug} (bir tür). İçerik Services/DavetiyeSozleri.cs.</summary>
public class SozlerModel(TasarimKatalogu katalog, SiteDeposu site, SayfaDeposu sayfalar, OdemeDeposu odeme) : PageModel
{
    public SozSayfasi? S { get; private set; }
    public VitrinCerceve Cerceve { get; private set; } = null!;
    public List<TasarimSayfasi> Tasarimlar { get; private set; } = [];
    public bool OlusturAcik { get; private set; }
    public string? SeoSayfa { get; private set; }

    public IActionResult OnGet(string? slug)
    {
        if (slug is not null && (S = DavetiyeSozleri.Bul(slug)) is null) return NotFound();
        var yayinda = sayfalar.Yayinda();
        Cerceve = new(site.Oku(), true, yayinda);
        OlusturAcik = odeme.Oku().Hazir;
        if (S is not null)
        {
            var seo = TasarimKatalogu.TurBilgisi(S.Tur, "").Sayfa;
            SeoSayfa = yayinda.Any(p => p.Kod == seo) ? seo : null;
            var benzer = S.Tur == "soz" ? new[] { "soz", "nisan" } : [S.Tur];
            Tasarimlar = katalog.Liste().Where(t => benzer.Contains(t.Tur)).Take(8).ToList();
        }
        return Page();
    }

    public string OlusturLinki(string soz) => $"/olustur?tur={S!.Tur}&soz={Uri.EscapeDataString(soz)}";
}

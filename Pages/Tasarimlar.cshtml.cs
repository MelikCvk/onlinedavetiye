using DavetiyeWeb.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DavetiyeWeb.Pages;

/// <summary>Tüm tasarım sayfalarının kategorilere göre listesi: /tasarimlar (Google için iç bağlantı merkezi).</summary>
public class TasarimlarModel(TasarimKatalogu katalog, SiteDeposu site, SayfaDeposu sayfalar) : PageModel
{
    public List<IGrouping<string, TasarimSayfasi>> Gruplar { get; private set; } = [];
    public VitrinCerceve Cerceve { get; private set; } = null!;
    public int Toplam { get; private set; }

    public void OnGet()
    {
        var liste = katalog.Liste();
        Toplam = liste.Count;
        Gruplar = liste.GroupBy(t => t.Kategori).ToList();
        Cerceve = new(site.Oku(), true, sayfalar.Yayinda());
    }
}

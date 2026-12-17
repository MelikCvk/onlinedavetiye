using DavetiyeWeb.Models;
using DavetiyeWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DavetiyeWeb.Pages;

/// <summary>Davet sahibinin, gizli bağlantıyla yanıtları gördüğü sayfa (giriş gerektirmez).</summary>
public class ListeModel(DavetiyeDeposu depo) : PageModel
{
    public Davetiye D { get; private set; } = null!;
    public IReadOnlyList<Yanit> Yanitlar { get; private set; } = [];
    public string Anahtar { get; private set; } = "";
    public IReadOnlyList<AlbumFoto> Album { get; private set; } = [];
    public YanitOzeti Ozet { get; private set; } = null!;
    /// <summary>Etkinliğe kalan gün; geçtiyse negatif.</summary>
    public int KalanGun { get; private set; }
    public string DavetiyeAdresi { get; private set; } = "";
    public IReadOnlyList<Yanit> Dilekler { get; private set; } = [];

    public IActionResult OnGet(string kod, string? a)
    {
        var d = depo.KodlaBul(kod?.ToLowerInvariant());
        if (d is null || d.SuresiDoldu(Gorunum.TurkiyeSaati()) || !Gorunum.EsitMi(a, d.SahipAnahtari)) return NotFound();
        Response.Headers.CacheControl = "no-store";
        D = d;
        Anahtar = d.SahipAnahtari;
        Yanitlar = depo.Yanitlar(d.Id).OrderByDescending(y => y.Tarih).ToList();
        Album = depo.Album(d.Id);
        Ozet = YanitOzeti.Hesapla(Yanitlar);
        KalanGun = (d.Tarih.Date - Gorunum.TurkiyeSaati().Date).Days;
        DavetiyeAdresi = $"{Request.Scheme}://{Request.Host.ToUriComponent()}/{d.Kod}";
        Dilekler = Yanitlar.Where(y => !string.IsNullOrWhiteSpace(y.Not)).ToList();
        return Page();
    }
}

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

    public IActionResult OnGet(string kod, string? a)
    {
        var d = depo.KodlaBul(kod?.ToLowerInvariant());
        if (d is null || d.SuresiDoldu(Gorunum.TurkiyeSaati()) || !Gorunum.EsitMi(a, d.SahipAnahtari)) return NotFound();
        Response.Headers.CacheControl = "no-store";
        D = d;
        Anahtar = d.SahipAnahtari;
        Yanitlar = depo.Yanitlar(d.Id);
        Album = depo.Album(d.Id);
        return Page();
    }
}

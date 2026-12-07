using DavetiyeWeb.Models;
using DavetiyeWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DavetiyeWeb.Pages.Yonetim;

public class YanitlarModel(DavetiyeDeposu depo) : PageModel
{
    public Davetiye D { get; private set; } = null!;
    public IReadOnlyList<Yanit> Liste { get; private set; } = [];
    public string SahipLinki { get; private set; } = "";
    public IReadOnlyList<AlbumFoto> Album { get; private set; } = [];

    public IActionResult OnGet(string? id)
    {
        var d = depo.Bul(id);
        if (d is null) return NotFound();
        D = d;
        Liste = depo.Yanitlar(d.Id);
        Album = depo.Album(d.Id);
        SahipLinki = $"{Request.Scheme}://{Request.Host.ToUriComponent()}/{d.Kod}/liste?a={d.SahipAnahtari}";
        return Page();
    }

    public IActionResult OnPostFotoSil(string? id, string? fotoId)
    {
        var d = depo.Bul(id);
        if (d is null || fotoId is null) return NotFound();
        depo.AlbumFotoSil(d.Id, fotoId);
        TempData["Bilgi"] = "Fotoğraf silindi.";
        return Redirect($"/yonetim/yanitlar?id={d.Id}#album");
    }

    public IActionResult OnPostSil(string? id, string? yanitId)
    {
        var d = depo.Bul(id);
        if (d is null || yanitId is null) return NotFound();
        depo.YanitSil(d.Id, yanitId);
        TempData["Bilgi"] = "Yanıt silindi.";
        return RedirectToPage(new { id = d.Id });
    }
}

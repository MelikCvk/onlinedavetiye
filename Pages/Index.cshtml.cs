using DavetiyeWeb.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DavetiyeWeb.Pages;

public class IndexModel(DavetiyeDeposu depo) : PageModel
{
    public string? OrnekKod { get; private set; }

    public void OnGet() => OrnekKod = depo.KodlaBul("ornek") is { Yayinda: true } ? "ornek" : null;
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DavetiyeWeb.Pages;

[IgnoreAntiforgeryToken]
public class HataModel : PageModel
{
    public int Kod { get; private set; } = 500;

    public void OnGet(int? kod) => Kod = kod ?? 500;
    public void OnPost(int? kod) => Kod = kod ?? 500;
}

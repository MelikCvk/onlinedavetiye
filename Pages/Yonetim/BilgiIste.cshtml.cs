using DavetiyeWeb.Models;
using DavetiyeWeb.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DavetiyeWeb.Pages.Yonetim;

/// <summary>Sipariş gelince müşteriden bilgi istemek için şablona göre hazır mesaj.</summary>
public class BilgiIsteModel(SablonDeposu sablonlar) : PageModel
{
    public IReadOnlyList<Sablon> Liste { get; private set; } = [];
    public Sablon? Secili { get; private set; }

    public void OnGet(string? sablon)
    {
        Liste = sablonlar.Hepsi();
        Secili = sablonlar.Bul(sablon) ?? Liste.FirstOrDefault();
    }

    public static string Metin(Sablon s) =>
        string.IsNullOrWhiteSpace(s.BilgiMetni) ? SablonDeposu.BilgiMetniUret(s) : s.BilgiMetni;
}

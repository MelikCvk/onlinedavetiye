using DavetiyeWeb.Models;
using DavetiyeWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DavetiyeWeb.Pages;

/// <summary>Site içi "Bilgi al" formu: talepler Yönetim → Talepler'e düşer.</summary>
public class BilgiAlModel(SiteDeposu site, SayfaDeposu sayfalar, TalepDeposu talepler) : PageModel
{
    [BindProperty] public Talep Girdi { get; set; } = new();
    [BindProperty] public string? Site { get; set; }
    [BindProperty] public long Zaman { get; set; }

    public VitrinCerceve Cerceve { get; private set; } = null!;
    public BilgiFormu Form { get; private set; } = null!;

    public void OnGet(string? konu, bool tamam)
    {
        Cerceve = new(site.Oku(), true, sayfalar.Yayinda());
        var g = new Talep { Mesaj = Kisalt(konu, 1500), Kaynak = Kisalt(Request.Headers.Referer.ToString(), 200) };
        if (g.Kaynak.Length > 0 && Uri.TryCreate(g.Kaynak, UriKind.Absolute, out var u) && u.Host == Request.Host.Host) g.Kaynak = u.PathAndQuery;
        else g.Kaynak = "";
        Form = new(Cerceve, g, Tamam: tamam);
    }

    public IActionResult OnPost()
    {
        Cerceve = new(site.Oku(), true, sayfalar.Yayinda());
        var g = Girdi;
        g.AdSoyad = Kisalt(g.AdSoyad, 80);
        g.Telefon = Kisalt(g.Telefon, 30);
        g.Eposta = Kisalt(g.Eposta, 100);
        g.DavetTuru = Kisalt(g.DavetTuru, 40);
        g.Tarih = DateOnly.TryParse(g.Tarih, out var tarih) ? tarih.ToString("yyyy-MM-dd") : "";
        g.Mesaj = Kisalt(g.Mesaj, 1500);
        g.Kaynak = Kisalt(g.Kaynak, 200);
        if (!g.Kaynak.StartsWith('/')) g.Kaynak = "";

        // Bot: gizli alan dolu ya da form 2 saniyeden kısa sürede gönderildi → sessizce teşekkür et
        var gecen = DateTimeOffset.UtcNow.ToUnixTimeSeconds() - Zaman;
        if (!string.IsNullOrEmpty(Site) || gecen < 2) return Redirect("/bilgi-al?tamam=true#bilgi-formu");

        string? hata = null;
        if (g.AdSoyad.Length < 2) hata = "Lütfen adınızı yazın.";
        else if (g.Telefon.Count(char.IsAsciiDigit) < 10) hata = "Lütfen geçerli bir telefon numarası yazın.";
        else if (!talepler.IzinVar(HttpContext.Connection.RemoteIpAddress?.ToString())) hata = "Çok fazla deneme yapıldı. Lütfen birkaç dakika sonra tekrar deneyin.";
        if (hata is not null)
        {
            Form = new(Cerceve, g, hata);
            return Page();
        }

        talepler.Ekle(new Talep
        {
            AdSoyad = g.AdSoyad, Telefon = g.Telefon, Eposta = g.Eposta, DavetTuru = g.DavetTuru,
            Tarih = g.Tarih, Mesaj = g.Mesaj, Kaynak = g.Kaynak
        });
        return Redirect("/bilgi-al?tamam=true#bilgi-formu");
    }

    private static string Kisalt(string? s, int azami)
    {
        var t = (s ?? "").Trim();
        return t.Length > azami ? t[..azami] : t;
    }
}

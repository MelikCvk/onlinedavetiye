using DavetiyeWeb.Models;
using DavetiyeWeb.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DavetiyeWeb.Pages;

public class IndexModel(DavetiyeDeposu depo, AyarDeposu ayarlar) : PageModel
{
    /// <summary>WhatsApp numarası ayarlıysa hazır mesajlı wa.me linki, değilse iletişim sayfası.</summary>
    public string Iletisim(string mesaj)
    {
        var no = ayarlar.Oku().WhatsApp;
        return no.Length > 0 ? $"https://wa.me/{no}?text={Uri.EscapeDataString(mesaj)}" : "https://cevikpos.com/#iletisim";
    }
    public bool WhatsAppVar => ayarlar.Oku().WhatsApp.Length > 0;
    public int DemoSayisi => Kategoriler.Sum(k => k.Demolar.Count);

    public record DemoKart(string Kod, string Duzen, string Isimler, string? Kapak, string Stil);
    public record Kategori(string Id, string Ad, string Aciklama, List<DemoKart> Demolar);

    /// <summary>Yayındaki satış demoları, davet türüne göre gruplanmış.</summary>
    public List<Kategori> Kategoriler { get; } = [];

    private static readonly (string Id, string Ad, string Aciklama, string[] Kodlar)[] Sira =
    [
        ("dugun", "Düğün", "Gelin arabasından Boğaz gecesine, sinematik açılışlı düğün davetiyeleri.",
            ["ornek-araba", "ornek", "ornek-kapadokya", "ornek-bogaz", "ornek-gece", "ornek-editoryal", "ornek-botanik", "ornek-mektup", "ornek-kemer", "ornek-klasik"]),
        ("nisan", "Nişan & Söz", "Yüzük kutusu açılır, pırlanta parlar: nişan ve söz için zarif tasarımlar.",
            ["ornek-nisan", "ornek-nisan-botanik", "ornek-soz"]),
        ("kina", "Kına", "Kırmızı-altın, fenerli ve türkülü kına gecesi davetiyeleri.",
            ["ornek-kina", "ornek-kina-sinematik"]),
        ("sunnet", "Sünnet", "Şehzade perdesi ve masal temalı sünnet düğünü davetiyeleri.",
            ["ornek-sunnet", "ornek-masal"]),
        ("dogumgunu", "Doğum Günü", "Mumları üfle, konfeti patlasın: çocuk ve yetişkin doğum günü davetiyeleri.",
            ["ornek-dogumgunu", "ornek-dogumgunu-masal", "ornek-30-yas"])
    ];

    public void OnGet()
    {
        foreach (var (id, ad, aciklama, kodlar) in Sira)
        {
            var liste = new List<DemoKart>();
            foreach (var kod in kodlar)
            {
                if (depo.KodlaBul(kod) is not { Yayinda: true } d) continue;
                var duzen = (Stiller.Liste.FirstOrDefault(s => s.Kod == d.Stil).Ad ?? "Klasik").Replace("İmza · ", "").Replace("Sahne · ", "");
                var parantez = duzen.IndexOf(" (", StringComparison.Ordinal);
                if (parantez > 0) duzen = duzen[..parantez];
                liste.Add(new(kod, duzen, d.Isimler, Gorunum.GuvenliYol(d.KapakYolu) ? d.KapakYolu : null, d.Stil));
            }
            if (liste.Count > 0) Kategoriler.Add(new(id, ad, aciklama, liste));
        }
    }
}

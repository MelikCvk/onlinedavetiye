using DavetiyeWeb.Models;
using DavetiyeWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DavetiyeWeb.Pages;

/// <summary>Bir tasarımın Google'a açık tanıtım sayfası: /tasarim/{slug}. Canlı demo /{DemoKod} (noindex) olarak açılır.</summary>
public class TasarimModel(TasarimKatalogu katalog, SiteDeposu site, SayfaDeposu sayfalar, OdemeDeposu odeme) : PageModel
{
    public TasarimSayfasi T { get; private set; } = null!;
    public List<TasarimSayfasi> Benzerler { get; private set; } = [];
    public VitrinCerceve Cerceve { get; private set; } = null!;
    public decimal? Fiyat { get; private set; }
    public List<string> Ozellikler { get; private set; } = [];
    public bool OlusturAcik { get; private set; }
    public string? SeoBaslik { get; private set; }

    public IActionResult OnGet(string slug)
    {
        var liste = katalog.Liste();
        if (liste.FirstOrDefault(t => t.Slug == slug?.ToLowerInvariant()) is not { } t) return NotFound();
        T = t;
        var s = site.Oku();
        var yayinda = sayfalar.Yayinda();
        Cerceve = new(s, true, yayinda);
        Fiyat = SelfServis.Fiyat(s, t.Paket);
        Ozellikler = (s.Paketler.FirstOrDefault(p => Vitrin.PaketKodu(p.Ad) == t.Paket)?.Ozellikler ?? "")
            .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
        OlusturAcik = odeme.Oku().Hazir;
        SeoBaslik = t.SeoSayfa is null ? null : yayinda.FirstOrDefault(p => p.Kod == t.SeoSayfa)?.Baslik.Replace("*", "");
        // Önce aynı tür, sonra aynı paket; en fazla 8
        Benzerler = liste.Where(x => x.Slug != t.Slug)
            .OrderBy(x => x.Kategori == t.Kategori ? 0 : x.Paket == t.Paket ? 1 : 2).Take(8).ToList();
        return Page();
    }

    /// <summary>Türe özgü tanıtım cümlesi (sayfa metnini zenginleştirir).</summary>
    public static string TurMetni(string tur) => tur switch
    {
        "nisan" => "Nişan töreninizin tarihini, saatini ve mekânını tek bir linkte toplayın; aileleriniz ve arkadaşlarınız katılımını bir dokunuşla bildirsin.",
        "soz" => "Söz merasiminiz için sade ve zarif bir davet: ailelerin adı, tarih, saat ve konum tek ekranda; misafirler katılımını hemen iletir.",
        "kina" => "Kına gecenizin heyecanını misafirlerinize müzikle ulaştırın; program, mekân, yol tarifi ve katılım yanıtları tek bir linkte.",
        "sunnet" => "Sünnet düğününüz için çocuğunuzun adına özel, neşeli bir davet; program akışı, mekân konumu ve katılım yanıtları tek linkte.",
        "dogumgunu" => "Doğum günü partiniz için eğlenceli bir davet: geri sayım, parti programı, konum ve kimlerin geleceğini gösteren katılım listesi.",
        "bebek" => "Baby shower, cinsiyet partisi, diş buğdayı ya da mevlit için sıcak bir davet; misafirleriniz tarihi takvimine tek dokunuşla ekler.",
        "mezuniyet" => "Mezuniyet töreniniz ya da balonuz için gurur dolu bir davet; tarih, saat, mekân ve katılım yanıtları tek linkte.",
        "asker" => "Asker uğurlama yemeğiniz için anlamlı bir davet; uğurlama programı, konum ve katılım yanıtları tek linkte.",
        "acilis" => "Açılışınız, galanız ya da lansmanınız için profesyonel bir davet; program, konum ve katılım listesi tek linkte, markanıza uygun.",
        _ => "Düğününüzün tarihini, saatini, mekânını ve programını tek bir linkte toplayın; misafirleriniz katılımını bir dokunuşla bildirsin, yol tarifini haritadan alsın."
    };
}

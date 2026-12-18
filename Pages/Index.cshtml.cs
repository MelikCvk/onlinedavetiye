using DavetiyeWeb.Models;
using DavetiyeWeb.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DavetiyeWeb.Pages;

/// <summary>Tanıtım sayfası: tüm içerik yönetim panelindeki "Site içeriği" sayfasından gelir.</summary>
public class IndexModel(DavetiyeDeposu depo, SiteDeposu site, SayfaDeposu sayfalar) : PageModel
{
    public record DemoKart(string Kod, string Duzen, string Isimler, string? Kapak, string Stil)
    {
        public string Paket => Stiller.Paket(Stil);
    }
    public record Kategori(string Id, string Ad, List<DemoKart> Demolar);

    public SiteIcerik Icerik { get; private set; } = new();
    public List<Kategori> Kategoriler { get; } = [];
    public int DemoSayisi => Kategoriler.Sum(k => k.Demolar.Count);
    public bool WhatsAppVar => Vitrin.WhatsAppla(Icerik);
    public VitrinCerceve Cerceve => new(Icerik, false, sayfalar.Yayinda(), DemoSayisi, Kategoriler.Count);
    /// <summary>Sahne vitrini için sinematik tasarımlar (her düzen bir kez).</summary>
    public List<DemoKart> Sahneler => Kategoriler.SelectMany(k => k.Demolar).Where(x => x.Paket == "sahne").DistinctBy(x => x.Stil).ToList();
    public Dictionary<string, int> PaketSayilari => Kategoriler.SelectMany(k => k.Demolar).GroupBy(x => x.Paket).ToDictionary(g => g.Key, g => g.Count());
    public string? IlkKapak => Kategoriler.SelectMany(k => k.Demolar).FirstOrDefault(x => x.Kapak is not null)?.Kapak;

    public string Iletisim(string mesaj) => Vitrin.Iletisim(Icerik, mesaj);

    /// <summary>Şerit değerlerindeki {tasarim}/{kategori} yer tutucularını doldurur.</summary>
    public string Doldur(string metin) => metin
        .Replace("{tasarim}", DemoSayisi.ToString()).Replace("{kategori}", Kategoriler.Count.ToString())
        .Replace("{yil}", DateTime.Now.Year.ToString());

    /// <summary>Yalnızca #rrggbb biçimindeki renk sayfaya yazılır.</summary>
    public string Renk(string? deger, string varsayilan) =>
        deger is { Length: 7 } && deger[0] == '#' && deger.Skip(1).All(Uri.IsHexDigit) ? deger : varsayilan;

    public void OnGet()
    {
        Icerik = site.Oku();
        var kullanilan = new HashSet<string>();
        foreach (var k in Icerik.Kategoriler)
        {
            if (string.IsNullOrWhiteSpace(k.Ad)) continue;
            var liste = new List<DemoKart>();
            foreach (var kod in k.Kodlar.Split([',', ' ', '\n', ';'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                var temiz = kod.Trim('/').Split('/').Last();
                if (depo.KodlaBul(temiz) is not { Yayinda: true, Pasif: false } d) continue;
                var duzen = (Stiller.Liste.FirstOrDefault(s => s.Kod == d.Stil).Ad ?? "Klasik").Replace("İmza · ", "").Replace("Sahne · ", "");
                var parantez = duzen.IndexOf(" (", StringComparison.Ordinal);
                if (parantez > 0) duzen = duzen[..parantez];
                liste.Add(new(d.Kod, duzen, d.Isimler, Gorunum.GuvenliYol(d.KapakYolu) ? d.KapakYolu : null, d.Stil));
            }
            if (liste.Count == 0) continue;
            var id = Gorunum.KisaKod(k.Ad);
            while (!kullanilan.Add(id)) id += "-2";
            Kategoriler.Add(new(id, k.Ad, liste));
        }
    }
}

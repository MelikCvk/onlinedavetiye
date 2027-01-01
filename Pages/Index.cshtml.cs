using DavetiyeWeb.Models;
using DavetiyeWeb.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DavetiyeWeb.Pages;

/// <summary>Tanıtım sayfası: tüm içerik yönetim panelindeki "Site içeriği" sayfasından gelir.</summary>
public class IndexModel(DavetiyeDeposu depo, SiteDeposu site, SayfaDeposu sayfalar, TasarimPaketDeposu paketler, VitrinSirasiDeposu vitrin) : PageModel
{
    public record DemoKart(string Kod, string Duzen, string Isimler, string? Kapak, string Stil, string Paket, string Tur = "dugun");
    public record Kategori(string Id, string Ad, List<DemoKart> Demolar);
    /// <summary>Vitrindeki kart, panelde verilen sırayla (filtreler bu sırayı korur).</summary>
    public record Kart(Kategori K, DemoKart D);

    public SiteIcerik Icerik { get; private set; } = new();
    public List<Kategori> Kategoriler { get; } = [];
    public List<Kart> Kartlar { get; } = [];
    public int DemoSayisi => Kategoriler.Sum(k => k.Demolar.Count);
    public bool WhatsAppVar => Vitrin.WhatsAppla(Icerik);
    public VitrinCerceve Cerceve => new(Icerik, false, sayfalar.Yayinda(), DemoSayisi, Kategoriler.Count);
    /// <summary>Premium koleksiyon vitrini (her düzen bir kez).</summary>
    public List<DemoKart> Sahneler => Kartlar.Select(x => x.D).Where(x => x.Paket == "premium").DistinctBy(x => x.Stil).ToList();
    public Dictionary<string, int> PaketSayilari => Kategoriler.SelectMany(k => k.Demolar).GroupBy(x => x.Paket).ToDictionary(g => g.Key, g => g.Count());
    public string? IlkKapak => Kartlar.Select(x => x.D).FirstOrDefault(x => x.Kapak is not null)?.Kapak;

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
                if (depo.KodlaBul(temiz) is not { Yayinda: true, Pasif: false } d || vitrin.Oku(d.Stil).Gizli) continue;
                var duzen = (Stiller.Liste.FirstOrDefault(s => s.Kod == d.Stil).Ad ?? "Klasik").Replace("İmza · ", "").Replace("Premium · ", "");
                var parantez = duzen.IndexOf(" (", StringComparison.Ordinal);
                if (parantez > 0) duzen = duzen[..parantez];
                liste.Add(new(d.Kod, duzen, d.Isimler, Gorunum.GuvenliYol(d.KapakYolu) && !Stiller.KlasikYeni(d.Stil) ? d.KapakYolu : null, d.Stil, paketler.Paket(d.Stil), d.Tur));
            }
            if (liste.Count == 0) continue;
            var id = Gorunum.KisaKod(k.Ad);
            while (!kullanilan.Add(id)) id += "-2";
            Kategoriler.Add(new(id, k.Ad, liste));
        }

        // Önce öne çıkanlar (her tasarımın ilk kartı, aynı tasarım art arda gelmesin), sonra sıra numarası
        // verilenler; geri kalanlar panelde girilen kategori/kod sırasıyla (OrderBy kararlıdır).
        var adet = new Dictionary<string, int>();
        var anahtarli = new List<(Kart Kart, (int, int, int) Anahtar)>();
        foreach (var k in Kategoriler)
            foreach (var d in k.Demolar)
            {
                var a = vitrin.Oku(d.Stil);
                var kacinci = adet[d.Stil] = adet.GetValueOrDefault(d.Stil) + 1;
                var (one, sira) = VitrinSirasiDeposu.Anahtar(a);
                anahtarli.Add((new(k, d), (one, a.One ? kacinci : 0, sira)));
            }
        Kartlar.AddRange(anahtarli.OrderBy(x => x.Anahtar).Select(x => x.Kart));
    }
}

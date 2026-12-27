using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using DavetiyeWeb.Models;
using Microsoft.AspNetCore.Html;

namespace DavetiyeWeb.Services;

/// <summary>Tanıtım sayfası ve ek sayfalar için ortak yardımcılar.</summary>
public static partial class Vitrin
{
    public const string WaSimge = "<svg viewBox=\"0 0 24 24\" aria-hidden=\"true\" class=\"wa\"><path d=\"M12 2a10 10 0 0 0-8.6 15.1L2 22l5-1.3A10 10 0 1 0 12 2zm0 18.2a8.2 8.2 0 0 1-4.2-1.1l-.3-.2-3 .8.8-2.9-.2-.3A8.2 8.2 0 1 1 12 20.2zm4.5-6.1c-.2-.1-1.5-.7-1.7-.8-.2-.1-.4-.1-.6.1l-.8 1c-.1.2-.3.2-.5.1a6.7 6.7 0 0 1-3.3-2.9c-.2-.4.2-.4.7-1.3.1-.2 0-.3 0-.4l-.8-1.8c-.2-.5-.4-.4-.6-.4h-.5a1 1 0 0 0-.7.3 3 3 0 0 0-.9 2.2 5.2 5.2 0 0 0 1.1 2.7 11.8 11.8 0 0 0 4.5 4c1.7.7 2.3.8 3.2.6.5-.1 1.5-.6 1.7-1.2.2-.6.2-1.1.2-1.2-.1-.1-.3-.2-.5-.3z\"/></svg>";

    /// <summary>Paket adından tasarım paketi kodu: "klasik", "imza", "premium" ya da eşleşmezse null.</summary>
    public static string? PaketKodu(string? ad)
    {
        var k = (ad ?? "").ToLower(Gorunum.Tr);
        return k.Contains("premium") || k.Contains("sahne") ? "premium" : k.Contains("imza") ? "imza" : k.Contains("klasik") ? "klasik" : null;
    }

    public static bool WhatsAppVar(SiteIcerik s) => s.WhatsApp.Length > 0;
    /// <summary>Düğmeler WhatsApp'ı mı açıyor (yoksa site içi form mu)?</summary>
    public static bool WhatsAppla(SiteIcerik s) => WhatsAppVar(s) && s.IletisimYontemi != "form";

    /// <summary>WhatsApp seçiliyse hazır mesajlı wa.me linki, değilse site içi "Bilgi al" formu (mesaj konu olarak taşınır).</summary>
    public static string Iletisim(SiteIcerik s, string mesaj) => WhatsAppla(s)
        ? WhatsAppLinki(s, mesaj)
        : "/bilgi-al" + (string.IsNullOrWhiteSpace(mesaj) || mesaj == s.WhatsAppMesaji ? "" : "?konu=" + Uri.EscapeDataString(mesaj));

    /// <summary>WhatsApp kapalıyken "WhatsApp'tan yazın" gibi yanıltıcı düğme yazılarını "Bize ulaşın" yapar.</summary>
    public static string DugmeYazisi(SiteIcerik s, string? yazi) =>
        !WhatsAppla(s) && (yazi ?? "").Contains("whatsapp", StringComparison.OrdinalIgnoreCase) ? "Bize ulaşın" : yazi ?? "";

    /// <summary>Ek sayfa metnindeki yasal yer tutucuları ({veri-sorumlusu}, {adres}, {eposta}, {site}, {tarih}) doldurur.</summary>
    public static string YerTutucular(SiteIcerik s, string? metin, DateTime guncelleme)
    {
        if (string.IsNullOrEmpty(metin) || !metin.Contains('{')) return metin ?? "";
        string Ilk(params string?[] d) => d.FirstOrDefault(x => !string.IsNullOrWhiteSpace(x))?.Trim() ?? "";
        var site = Ilk(string.Join(" ", new[] { s.SiteAdi, s.SiteAltAdi }.Where(x => !string.IsNullOrWhiteSpace(x))), "Online Davetiye");
        return metin
            .Replace("{veri-sorumlusu}", Ilk(s.VeriSorumlusu, site))
            .Replace("{adres}", Ilk(s.VeriSorumlusuAdres, s.Adres, "yazılı başvuru adresi için lütfen e-posta ile iletişime geçin"))
            .Replace("{eposta}", Ilk(s.KvkkEposta, s.Eposta, "sitedeki Bilgi al formu"))
            .Replace("{site}", site)
            .Replace("{tarih}", guncelleme.AddHours(3).ToString("d MMMM yyyy", Gorunum.Tr));
    }

    public static string WhatsAppLinki(SiteIcerik s, string mesaj) => $"https://wa.me/{s.WhatsApp}?text={Uri.EscapeDataString(mesaj)}";

    /// <summary>Alt sayfada "#sss" gibi bölüm linkleri ana sayfaya ("/#sss") gider.</summary>
    public static string Link(string? adres, bool altSayfa)
    {
        var l = SiteDeposu.GuvenliLink(adres);
        return altSayfa && l.StartsWith('#') && l.Length > 1 ? "/" + l : l;
    }

    /// <summary>Yalnızca #rrggbb biçimindeki renk sayfaya yazılır.</summary>
    public static string Renk(string? deger, string varsayilan) =>
        deger is { Length: 7 } && deger[0] == '#' && deger.Skip(1).All(Uri.IsHexDigit) ? deger : varsayilan;

    public static string Telefonlink(string tel) => "tel:" + new string(tel.Where(c => char.IsAsciiDigit(c) || c == '+').ToArray());

    /// <summary>
    /// Ek sayfa metnini güvenli HTML'e çevirir. Desteklenen: boş satırla paragraf, "## " / "### " başlık,
    /// "- " madde, "1. " numaralı madde, "> " alıntı, **kalın**, *italik*, [yazı](adres).
    /// </summary>
    public static IHtmlContent Bicimle(string? metin)
    {
        var sb = new StringBuilder();
        string? acikListe = null;
        var paragraf = new List<string>();
        void ParagrafKapat()
        {
            if (paragraf.Count == 0) return;
            sb.Append("<p>").Append(string.Join("<br>", paragraf.Select(Satir))).Append("</p>");
            paragraf.Clear();
        }
        void ListeKapat()
        {
            if (acikListe is null) return;
            sb.Append($"</{acikListe}>");
            acikListe = null;
        }
        foreach (var hamSatir in (metin ?? "").Replace("\r", "").Split('\n'))
        {
            var t = hamSatir.TrimEnd();
            var numara = Numarali().Match(t);
            if (t.Length == 0) { ParagrafKapat(); ListeKapat(); continue; }
            if (t.StartsWith("### ")) { ParagrafKapat(); ListeKapat(); sb.Append("<h3>").Append(Satir(t[4..])).Append("</h3>"); }
            else if (t.StartsWith("## ")) { ParagrafKapat(); ListeKapat(); sb.Append("<h2>").Append(Satir(t[3..])).Append("</h2>"); }
            else if (t.StartsWith("> ")) { ParagrafKapat(); ListeKapat(); sb.Append("<blockquote>").Append(Satir(t[2..])).Append("</blockquote>"); }
            else if (t.StartsWith("- ") || t.StartsWith("• ") || numara.Success)
            {
                ParagrafKapat();
                var tur = numara.Success ? "ol" : "ul";
                if (acikListe != tur) { ListeKapat(); sb.Append($"<{tur}>"); acikListe = tur; }
                sb.Append("<li>").Append(Satir(numara.Success ? t[numara.Length..] : t[2..])).Append("</li>");
            }
            else { ListeKapat(); paragraf.Add(t); }
        }
        ParagrafKapat(); ListeKapat();
        return new HtmlString(sb.ToString());
    }

    private static string Satir(string ham)
    {
        var s = WebUtility.HtmlEncode(ham);
        s = Baglanti().Replace(s, m =>
        {
            var adres = SiteDeposu.GuvenliLink(WebUtility.HtmlDecode(m.Groups[2].Value));
            var dis = adres.StartsWith("http");
            return $"<a href=\"{WebUtility.HtmlEncode(adres)}\"{(dis ? " target=\"_blank\" rel=\"noopener\"" : "")}>{m.Groups[1].Value}</a>";
        });
        s = Kalin().Replace(s, "<strong>$1</strong>");
        s = Italik().Replace(s, "<em>$1</em>");
        return s;
    }

    [GeneratedRegex(@"\[([^\]]+)\]\(([^)\s]+)\)")] private static partial Regex Baglanti();
    [GeneratedRegex(@"\*\*([^*]+)\*\*")] private static partial Regex Kalin();
    [GeneratedRegex(@"(?<![\w*])\*([^*\n]+)\*(?![\w*])")] private static partial Regex Italik();
    [GeneratedRegex(@"^\d{1,2}[.)] ")] private static partial Regex Numarali();
}

/// <summary>Vitrin sayfalarının ortak üst/alt parçalarına giden veri.</summary>
public sealed record VitrinCerceve(SiteIcerik S, bool AltSayfa, IReadOnlyList<SiteSayfa> Sayfalar, int DemoSayisi = 0, int KategoriSayisi = 0)
{
    public string BilgiLinki => Vitrin.Iletisim(S, S.WhatsAppMesaji);
    public bool Dis => BilgiLinki.StartsWith("http");
    public string? Hedef => Dis ? "_blank" : null;
    public string? Rel => Dis ? "noopener" : null;
    public string Doldur(string? metin) => (metin ?? "")
        .Replace("{tasarim}", DemoSayisi.ToString()).Replace("{kategori}", KategoriSayisi.ToString())
        .Replace("{yil}", DateTime.Now.Year.ToString());
}

/// <summary>Ek sayfanın tam görünümü için veri.</summary>
public sealed record VitrinSayfaGorunum(VitrinCerceve Cerceve, SiteSayfa Sayfa, bool Onizleme = false);

/// <summary>"Bilgi al" formunun görünümü.</summary>
public sealed record BilgiFormu(VitrinCerceve Cerceve, Talep Girdi, string? Hata = null, bool Tamam = false, bool Baslikli = true);

/// <summary>Google için yapılandırılmış veri (JSON-LD) ve site haritası.</summary>
public static class Seo
{
    private static readonly System.Text.Json.JsonSerializerOptions Secenek = new() { DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull };

    public static IHtmlContent JsonLd(object veri) =>
        new HtmlString("<script type=\"application/ld+json\">" + System.Text.Json.JsonSerializer.Serialize(veri, Secenek) + "</script>");

    public static string Duz(string? metin) => (metin ?? "").Replace("*", "").Trim();

    /// <summary>İşletme ve web sitesi bilgisi (tüm vitrin sayfalarında).</summary>
    public static object Isletme(SiteIcerik s, string kok)
    {
        var ad = string.Join(" ", new[] { s.SiteAdi, s.SiteAltAdi }.Where(x => !string.IsNullOrWhiteSpace(x)));
        var sameAs = string.IsNullOrWhiteSpace(s.Instagram) ? null : new[] { "https://instagram.com/" + s.Instagram.TrimStart('@') };
        var telefon = !string.IsNullOrWhiteSpace(s.Telefon) ? s.Telefon : s.WhatsApp.Length > 0 ? "+" + s.WhatsApp : null;
        return new Dictionary<string, object?>
        {
            ["@context"] = "https://schema.org",
            ["@graph"] = new object[]
            {
                new Dictionary<string, object?>
                {
                    ["@type"] = "Organization", ["@id"] = kok + "/#isletme", ["name"] = string.IsNullOrWhiteSpace(ad) ? "Online Davetiye" : ad,
                    ["url"] = kok + "/", ["logo"] = kok + "/site-ikonu", ["description"] = Duz(s.SayfaAciklamasi),
                    ["telephone"] = telefon, ["email"] = string.IsNullOrWhiteSpace(s.Eposta) ? null : s.Eposta,
                    ["address"] = string.IsNullOrWhiteSpace(s.Adres) ? null : new Dictionary<string, object?> { ["@type"] = "PostalAddress", ["streetAddress"] = s.Adres, ["addressCountry"] = "TR" },
                    ["sameAs"] = sameAs
                },
                new Dictionary<string, object?>
                {
                    ["@type"] = "WebSite", ["@id"] = kok + "/#site", ["url"] = kok + "/", ["name"] = string.IsNullOrWhiteSpace(s.SiteAdi) ? "Online Davetiye" : s.SiteAdi,
                    ["inLanguage"] = "tr-TR", ["publisher"] = new Dictionary<string, object?> { ["@id"] = kok + "/#isletme" }
                }
            }
        };
    }

    public static object? Sss(SiteIcerik s)
    {
        var sorular = s.Sorular.Where(x => !string.IsNullOrWhiteSpace(x.Soru) && !string.IsNullOrWhiteSpace(x.Cevap)).ToList();
        if (!s.SssGoster || sorular.Count == 0) return null;
        return new Dictionary<string, object?>
        {
            ["@context"] = "https://schema.org", ["@type"] = "FAQPage",
            ["mainEntity"] = sorular.Select(x => new Dictionary<string, object?>
            {
                ["@type"] = "Question", ["name"] = x.Soru,
                ["acceptedAnswer"] = new Dictionary<string, object?> { ["@type"] = "Answer", ["text"] = x.Cevap }
            }).ToList()
        };
    }

    public static object Iz(string kok, string ad, string yol) => new Dictionary<string, object?>
    {
        ["@context"] = "https://schema.org", ["@type"] = "BreadcrumbList",
        ["itemListElement"] = new object[]
        {
            new Dictionary<string, object?> { ["@type"] = "ListItem", ["position"] = 1, ["name"] = "Ana sayfa", ["item"] = kok + "/" },
            new Dictionary<string, object?> { ["@type"] = "ListItem", ["position"] = 2, ["name"] = ad, ["item"] = kok + yol }
        }
    };

    public static string Robots(string kok) =>
        "# Davetiyelerde kişisel bilgi var: yalnızca tanıtım sayfaları taranır\n" +
        "User-agent: *\nAllow: /$\nAllow: /sayfa/\nAllow: /bilgi-al\nAllow: /tasarim/\nAllow: /tasarimlar$\nAllow: /davetiye-sozleri\nAllow: /assets/\nAllow: /fonts/\nAllow: /img/\nAllow: /favicon.svg\nAllow: /sitemap.xml\nAllow: /demo/\nAllow: /site.webmanifest\nAllow: /site-ikonu\nDisallow: /\n\n" +
        $"Sitemap: {kok}/sitemap.xml\n";

    public static string SiteHaritasi(string kok, DateTime siteGuncelleme, IEnumerable<SiteSayfa> sayfalar, IEnumerable<string>? tasarimlar = null)
    {
        var sb = new StringBuilder("<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n<urlset xmlns=\"http://www.sitemaps.org/schemas/sitemap/0.9\">\n");
        void Ekle(string yol, DateTime t, string oncelik) =>
            sb.Append($"  <url><loc>{WebUtility.HtmlEncode(kok + yol)}</loc><lastmod>{t:yyyy-MM-dd}</lastmod><priority>{oncelik}</priority></url>\n");
        Ekle("/", siteGuncelleme, "1.0");
        foreach (var p in sayfalar) Ekle("/sayfa/" + p.Kod, p.Guncelleme, p.Kod.StartsWith("online-") ? "0.9" : "0.6");
        var t = tasarimlar?.ToList() ?? [];
        if (t.Count > 0) Ekle("/tasarimlar", siteGuncelleme, "0.8");
        foreach (var slug in t) Ekle("/tasarim/" + slug, siteGuncelleme, "0.7");
        Ekle("/davetiye-sozleri", siteGuncelleme, "0.8");
        foreach (var x in DavetiyeSozleri.Liste) Ekle("/davetiye-sozleri/" + x.Slug, siteGuncelleme, "0.8");
        Ekle("/bilgi-al", siteGuncelleme, "0.5");
        return sb.Append("</urlset>\n").ToString();
    }
}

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

    public static bool WhatsAppVar(SiteIcerik s) => s.WhatsApp.Length > 0;

    /// <summary>WhatsApp numarası varsa hazır mesajlı wa.me linki, yoksa iletişim linki.</summary>
    public static string Iletisim(SiteIcerik s, string mesaj) => WhatsAppVar(s)
        ? $"https://wa.me/{s.WhatsApp}?text={Uri.EscapeDataString(mesaj)}"
        : SiteDeposu.GuvenliLink(s.IletisimLinki);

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

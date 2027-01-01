using DavetiyeWeb.Models;

namespace DavetiyeWeb.Services;

/// <summary>Vitrindeki bir tasarımın Google'a açık tanıtım sayfası (/tasarim/{Slug}). Demo davetiyenin kendisi (/{DemoKod}) noindex kalır.</summary>
public sealed record TasarimSayfasi(string Slug, string DemoKod, string Duzen, string Aciklama, string Stil, string Paket,
    string Tur, string Kategori, string? Kapak, string Isimler, string Anahtar, string? SeoSayfa);

/// <summary>
/// Tasarım sayfalarının listesi: Site içeriği → Kategoriler'deki yayındaki demolardan, vitrinde gizlenenler hariç.
/// Aynı tasarım birden çok kategoride geçse bile tek sayfa (ilk geçtiği kategori) üretilir.
/// </summary>
public sealed class TasarimKatalogu(DavetiyeDeposu depo, SiteDeposu site, TasarimPaketDeposu paketler, VitrinSirasiDeposu vitrin, SayfaDeposu sayfalar)
{
    /// <summary>Demo kodundan sayfa adresi: "ornek-kina-nar" → "kina-nar"; ana demo "ornek" → "sinematik-dugun".</summary>
    public static string Slug(string demoKod) => demoKod == "ornek" ? "sinematik-dugun" : demoKod.StartsWith("ornek-", StringComparison.Ordinal) ? demoKod[6..] : demoKod;

    /// <summary>Türün aranan adı ve ilgili SEO sayfası.</summary>
    public static (string Anahtar, string Sayfa) TurBilgisi(string tur, string demoKod) => tur switch
    {
        "nisan" => ("Nişan Davetiyesi", "online-nisan-davetiyesi"),
        "soz" => ("Söz Davetiyesi", "online-nisan-davetiyesi"),
        "kina" => ("Kına Davetiyesi", "online-kina-davetiyesi"),
        "sunnet" => ("Sünnet Davetiyesi", "online-sunnet-davetiyesi"),
        "dogumgunu" => ("Doğum Günü Davetiyesi", "online-dogum-gunu-davetiyesi"),
        "bebek" => ("Bebek Davetiyesi", "online-bebek-davetiyesi"),
        "mezuniyet" => ("Mezuniyet Davetiyesi", "online-mezuniyet-davetiyesi"),
        "asker" => ("Asker Uğurlama Davetiyesi", "online-asker-ugurlama-davetiyesi"),
        "acilis" => (demoKod.Contains("kurumsal") ? "Kurumsal Davetiye" : "Açılış Davetiyesi", "online-acilis-davetiyesi"),
        _ => ("Düğün Davetiyesi", "online-dugun-davetiyesi")
    };

    /// <summary>"İmza · Kış Masalı" → "Kış Masalı"; "Premium · Telefonu Salla (Sünnet)" → "Telefonu Salla".</summary>
    public static string DuzenAdi(string stil)
    {
        var duzen = (Stiller.Liste.FirstOrDefault(s => s.Kod == stil).Ad ?? "Klasik").Replace("İmza · ", "").Replace("Premium · ", "");
        var parantez = duzen.IndexOf(" (", StringComparison.Ordinal);
        return parantez > 0 ? duzen[..parantez] : duzen;
    }

    public List<TasarimSayfasi> Liste()
    {
        var sonuc = new List<TasarimSayfasi>();
        var gorulen = new HashSet<string>();
        var yayindaSayfalar = sayfalar.Yayinda().Select(p => p.Kod).ToHashSet();
        foreach (var k in site.Oku().Kategoriler)
        {
            if (string.IsNullOrWhiteSpace(k.Ad)) continue;
            foreach (var kod in k.Kodlar.Split([',', ' ', '\n', ';'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                var temiz = kod.Trim('/').Split('/').Last();
                if (depo.KodlaBul(temiz) is not { Yayinda: true, Pasif: false } d || vitrin.Oku(d.Stil).Gizli) continue;
                var slug = Slug(d.Kod);
                if (!gorulen.Add(slug)) continue;
                var (anahtar, seo) = TurBilgisi(d.Tur, d.Kod);
                sonuc.Add(new(slug, d.Kod, DuzenAdi(d.Stil), (Stiller.Liste.FirstOrDefault(s => s.Kod == d.Stil).Aciklama ?? "").TrimEnd('.', ' '),
                    d.Stil, paketler.Paket(d.Stil), d.Tur, k.Ad, Gorunum.GuvenliYol(d.KapakYolu) && !Stiller.KlasikYeni(d.Stil) ? d.KapakYolu : null, d.Isimler,
                    anahtar, yayindaSayfalar.Contains(seo) ? seo : null));
            }
        }
        return sonuc;
    }

    public TasarimSayfasi? Bul(string? slug) => string.IsNullOrEmpty(slug) ? null : Liste().FirstOrDefault(t => t.Slug == slug.ToLowerInvariant());
}

/// <summary>Kart görseli (Index'teki yardımcıların paylaşılan kopyası): küçük kopya, çizimli tasarımın kart görseli, WebP kaynakları.</summary>
public static class KartGorseli
{
    public static string? Yol(Microsoft.Extensions.FileProviders.IFileProvider d, string? kapak, string stil)
    {
        var yol = kapak ?? (d.GetFileInfo("/demo/k/kart-" + stil + ".jpg").Exists ? "/demo/kart-" + stil + ".jpg" : null);
        if (yol is null || !yol.StartsWith("/demo/", StringComparison.Ordinal)) return yol;
        var kucuk = "/demo/k/" + yol["/demo/".Length..];
        return d.GetFileInfo(kucuk).Exists ? kucuk : yol;
    }

    public static Microsoft.AspNetCore.Html.IHtmlContent Html(Microsoft.Extensions.FileProviders.IFileProvider d, string yol, string alt, string boyutlar, bool tembel = true)
    {
        Func<string, string> e = s => System.Net.WebUtility.HtmlEncode(s);
        var img = $"<img src=\"{e(yol)}\" alt=\"{e(alt)}\"{(tembel ? " loading=\"lazy\" decoding=\"async\"" : "")}>";
        if (yol.StartsWith("/demo/k/", StringComparison.Ordinal) && yol.EndsWith(".jpg", StringComparison.Ordinal))
        {
            var kok = yol[..^4];
            if (d.GetFileInfo(kok + ".webp").Exists && d.GetFileInfo(kok + "-360.webp").Exists)
                return new Microsoft.AspNetCore.Html.HtmlString($"<picture><source type=\"image/webp\" srcset=\"{e(kok)}-360.webp 360w, {e(kok)}.webp 560w\" sizes=\"{boyutlar}\">{img}</picture>");
        }
        return new Microsoft.AspNetCore.Html.HtmlString(img);
    }
}

using DavetiyeWeb.Models;
using DavetiyeWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DavetiyeWeb.Pages;

/// <summary>Davet sahibinin, gizli bağlantıyla yanıtları gördüğü sayfa (giriş gerektirmez).</summary>
public class ListeModel(DavetiyeDeposu depo, PlanDeposu planlar, GoruntulenmeSayaci sayac) : PageModel
{
    public Davetiye D { get; private set; } = null!;
    public IReadOnlyList<Yanit> Yanitlar { get; private set; } = [];
    public string Anahtar { get; private set; } = "";
    public IReadOnlyList<AlbumFoto> Album { get; private set; } = [];
    public YanitOzeti Ozet { get; private set; } = null!;
    /// <summary>Davetiyenin kaç kez açıldığı (aynı cihazdan tekrarlar sayılmaz).</summary>
    public int Goruntulenme => sayac.Sayi(D.Id);
    /// <summary>Etkinliğe kalan gün; geçtiyse negatif.</summary>
    public int KalanGun { get; private set; }
    public string DavetiyeAdresi { get; private set; } = "";
    public IReadOnlyList<Yanit> Dilekler { get; private set; } = [];
    /// <summary>Masa düzeni + masraf defteri ve LCV'de "geliyorum" diyenler (masaya yerleştirmek için), sayfaya JSON olarak gömülür.</summary>
    public string PlanJson { get; private set; } = "{}";
    public string QrSvg { get; private set; } = "";
    // Varsayılan kodlayıcı (<, >, &, ' kaçırılır): <script> içine gömmek için güvenli
    private static readonly System.Text.Json.JsonSerializerOptions GomuluJson = new(System.Text.Json.JsonSerializerDefaults.Web);

    public IActionResult OnGet(string kod, string? a)
    {
        var d = depo.KodlaBul(kod?.ToLowerInvariant());
        if (d is null || d.SuresiDoldu(Gorunum.TurkiyeSaati()) || !Gorunum.EsitMi(a, d.SahipAnahtari)) return NotFound();
        Response.Headers.CacheControl = "no-store";
        D = d;
        Anahtar = d.SahipAnahtari;
        Yanitlar = depo.Yanitlar(d.Id).OrderByDescending(y => y.Tarih).ToList();
        Album = depo.Album(d.Id);
        Ozet = YanitOzeti.Hesapla(Yanitlar);
        KalanGun = (d.Tarih.Date - Gorunum.TurkiyeSaati().Date).Days;
        DavetiyeAdresi = $"{Request.Scheme}://{Request.Host.ToUriComponent()}/{d.Kod}";
        Dilekler = Yanitlar.Where(y => !string.IsNullOrWhiteSpace(y.Not)).ToList();
        QrSvg = Qr.Svg(DavetiyeAdresi);
        var gelenler = Yanitlar.Where(y => y.Geliyor)
            .OrderBy(y => y.Ad, StringComparer.Create(Gorunum.Tr, true))
            .Select(y => new { id = y.Id, ad = y.Ad, kisi = Math.Max(1, y.Kisi) });
        PlanJson = System.Text.Json.JsonSerializer.Serialize(new
        {
            plan = planlar.Oku(d.Id),
            gelenler,
            kategoriler = PlanDeposu.Kategoriler,
            adres = $"/{d.Kod}/plan?a={d.SahipAnahtari}"
        }, GomuluJson);
        return Page();
    }
}

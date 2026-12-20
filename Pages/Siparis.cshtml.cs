using DavetiyeWeb.Models;
using DavetiyeWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DavetiyeWeb.Pages;

/// <summary>
/// Müşterinin sipariş sayfası (gizli anahtarlı link): ödeme bilgileri, "ödemeyi yaptım" bildirimi, önizleme,
/// ödeme onaylanınca davetiye linki ve QR kod.
/// </summary>
public class SiparisModel(DavetiyeDeposu depo, SiteDeposu site, SayfaDeposu sayfalar, OdemeDeposu odeme, TasarimPaketDeposu paketler) : PageModel
{
    [BindProperty(SupportsGet = true)] public string? A { get; set; }

    public Davetiye D { get; private set; } = null!;
    public SiteIcerik S { get; private set; } = new();
    public OdemeAyarlari Odeme { get; private set; } = new();
    public VitrinCerceve Cerceve => new(S, true, sayfalar.Yayinda());
    public bool Odendi => SelfServis.Odendi(D);
    public bool Canli => D.Yayinda && !D.Pasif;
    public string Kok => $"{Request.Scheme}://{Request.Host.ToUriComponent()}";
    public string DavetiyeLinki => $"{Kok}/{D.Kod}";
    public string ListeLinki => $"{Kok}/{D.Kod}/liste?a={Uri.EscapeDataString(D.SahipAnahtari)}";
    public string SayfaLinki => Kok + SelfServis.SiparisLinki(D);
    public string DuzenleLinki => $"/olustur?id={D.Id}&a={Uri.EscapeDataString(D.SahipAnahtari)}";
    public string TasarimAdi => OlusturModel.Ad(Stiller.Liste.FirstOrDefault(s => s.Kod == D.Stil).Ad ?? D.Stil);
    public string PaketAdi => Stiller.PaketAdi(paketler.Paket(D.Stil));
    public string? DekontLinki => Odeme.DekontWhatsApp && Vitrin.WhatsAppVar(S)
        ? Vitrin.WhatsAppLinki(S, $"Merhaba, {D.SiparisNo} numaralı davetiye siparişimin ödemesini yaptım ({Gorunum.Tl(D.Ucret)}). Dekontu gönderiyorum.")
        : null;
    public string YardimLinki => Vitrin.Iletisim(S, $"Merhaba, {D.SiparisNo} numaralı davetiye siparişim hakkında yardım almak istiyorum.");

    private bool Yukle(string id)
    {
        if (depo.Bul(id) is not { MusteriOlusturdu: true } d || !SelfServis.AnahtarDogru(d, A)) return false;
        D = d;
        S = site.Oku();
        Odeme = odeme.Oku();
        return true;
    }

    public IActionResult OnGet(string id) => Yukle(id) ? Page() : NotFound();

    /// <summary>Sipariş sayfasındaki telefon önizlemesi (taslak da olsa).</summary>
    public IActionResult OnGetOnizle(string id, bool acik)
    {
        if (!Yukle(id) || D.Pasif) return NotFound();
        return Partial("_DavetiyeIcerik", new DavetiyeGorunumu { D = D, SayfaAdresi = DavetiyeLinki, Onizleme = true, Gomulu = true, AcilisAtla = acik });
    }

    /// <summary>Müşteri havale/EFT yaptığını bildirir; panelde "ödeme bildirildi" görünür.</summary>
    public IActionResult OnPostBildir(string id)
    {
        if (!Yukle(id)) return NotFound();
        if (!Odendi && D.OdemeBildirimi is null)
        {
            var k = depo.Kopya(D);
            k.OdemeBildirimi = Gorunum.TurkiyeSaati();
            depo.Kaydet(k);
        }
        return Redirect(SelfServis.SiparisLinki(D) + "&bildirildi=1");
    }
}

using DavetiyeWeb.Models;
using DavetiyeWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DavetiyeWeb.Pages.Yonetim;

/// <summary>Self-servis sipariş: açma/kapama, havale/EFT hesapları ve ödeme sayfası notu.</summary>
public class OdemeModel(OdemeDeposu odeme, SiteDeposu site, DavetiyeDeposu depo) : PageModel
{
    public const int HesapSatiri = 3;

    [BindProperty] public bool SelfServisAcik { get; set; }
    [BindProperty] public List<BankaHesabi> Hesaplar { get; set; } = [];
    [BindProperty] public string Not { get; set; } = "";
    [BindProperty] public bool DekontWhatsApp { get; set; }

    public IReadOnlyList<(string Paket, decimal? Fiyat)> Fiyatlar { get; private set; } = [];
    public bool WhatsAppVar { get; private set; }
    public int BekleyenSiparis { get; private set; }

    public void OnGet()
    {
        var a = odeme.Oku();
        SelfServisAcik = a.SelfServisAcik;
        Hesaplar = a.Hesaplar.Select(h => new BankaHesabi { Banka = h.Banka, AliciAdi = h.AliciAdi, Iban = h.Iban }).ToList();
        Not = a.Not;
        DekontWhatsApp = a.DekontWhatsApp;
        Hazirla();
    }

    public IActionResult OnPost()
    {
        var hesaplar = Hesaplar
            .Where(h => !string.IsNullOrWhiteSpace(h.Iban) || !string.IsNullOrWhiteSpace(h.Banka) || !string.IsNullOrWhiteSpace(h.AliciAdi))
            .Select(h => new BankaHesabi { Banka = h.Banka.Trim(), AliciAdi = h.AliciAdi.Trim(), Iban = h.Iban.Trim() })
            .ToList();
        for (var i = 0; i < hesaplar.Count; i++)
        {
            if (!Gorunum.GecerliIban(hesaplar[i].Iban)) ModelState.AddModelError("", $"{i + 1}. hesabın IBAN'ı TR ile başlamalı ve 26 karakter olmalı.");
            else hesaplar[i].Iban = Gorunum.IbanBicimle(hesaplar[i].Iban);
            if (hesaplar[i].Banka.Length == 0 || hesaplar[i].AliciAdi.Length == 0) ModelState.AddModelError("", $"{i + 1}. hesabın banka ve alıcı adını yazın.");
        }
        if (SelfServisAcik && hesaplar.Count == 0) ModelState.AddModelError("", "Siparişi açmak için en az bir hesap girin.");
        if (Not.Length > 500) ModelState.AddModelError("", "Not en fazla 500 karakter olabilir.");
        if (!ModelState.IsValid)
        {
            Hazirla();
            return Page();
        }
        odeme.Kaydet(new OdemeAyarlari
        {
            SelfServisAcik = SelfServisAcik, Hesaplar = hesaplar, DekontWhatsApp = DekontWhatsApp,
            Not = string.IsNullOrWhiteSpace(Not) ? OdemeAyarlari.VarsayilanNot : Not.Trim()
        });
        TempData["Bilgi"] = SelfServisAcik ? "Kaydedildi. Müşteriler artık siteden kendi davetiyesini oluşturabilir." : "Kaydedildi. Siteden sipariş kapalı; ziyaretçiler size yazarak sipariş verir.";
        return RedirectToPage();
    }

    private void Hazirla()
    {
        var s = site.Oku();
        Fiyatlar = TasarimPaketDeposu.Paketler.Select(p => (p, SelfServis.Fiyat(s, p))).ToList();
        WhatsAppVar = Vitrin.WhatsAppVar(s);
        BekleyenSiparis = depo.Hepsi().Count(d => d.MusteriOlusturdu && !d.Pasif && !SelfServis.Odendi(d));
        while (Hesaplar.Count < HesapSatiri) Hesaplar.Add(new BankaHesabi());
    }
}

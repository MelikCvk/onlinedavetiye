using DavetiyeWeb.Models;
using DavetiyeWeb.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DavetiyeWeb.Pages.Yonetim;

public class IndexModel(DavetiyeDeposu depo, AyarDeposu ayarlar, GoruntulenmeSayaci sayac) : PageModel
{
    public string SureDolunca => ayarlar.Oku().SureDolunca;

    public IReadOnlyList<(Davetiye D, YanitOzeti O)> Liste { get; private set; } = [];
    public string Kok { get; private set; } = "";

    public IReadOnlyList<(Davetiye D, YanitOzeti O)> Pasifler { get; private set; } = [];

    public int Goruntulenme(string davetiyeId) => sayac.Sayi(davetiyeId);
    public int SilinenSayisi { get; private set; }

    // Ödemeler özeti (örnek davetiyeler hariç)
    public bool UcretGirilmis { get; private set; }
    public int BuAySiparis { get; private set; }
    public decimal BuAyTutar { get; private set; }
    public decimal BuAyTahsil { get; private set; }
    public decimal Bekleyen { get; private set; }
    public int BekleyenSayi { get; private set; }
    public decimal ToplamTahsil { get; private set; }

    public void OnGet()
    {
        // Sunucu uygulamayı boşta durdurmuş olabilir: süresi dolanları burada da temizle
        depo.SuresiDolanlariTemizle();
        Kok = $"{Request.Scheme}://{Request.Host.ToUriComponent()}";
        var simdi = Gorunum.TurkiyeSaati().Date;
        // Önce yaklaşan etkinlikler (en yakın üstte), sonra geçmişler
        Pasifler = depo.Hepsi().Where(d => d.Pasif).OrderByDescending(d => d.Tarih).Select(d => (d, depo.Ozet(d.Id))).ToList();
        Liste = depo.Hepsi()
            .Where(d => !d.Pasif)
            .Select(d => (d, depo.Ozet(d.Id)))
            .OrderBy(x => x.d.Tarih < simdi)
            .ThenBy(x => x.d.Tarih < simdi ? -x.d.Tarih.Ticks : x.d.Tarih.Ticks)
            .ToList();

        var gercek = depo.Hepsi().Where(d => !d.Demo).ToList();
        var buAy = gercek.Where(d => d.Olusturma.Year == simdi.Year && d.Olusturma.Month == simdi.Month).ToList();
        UcretGirilmis = gercek.Any(d => d.Ucret > 0);
        BuAySiparis = buAy.Count;
        BuAyTutar = buAy.Sum(d => d.Ucret);
        BuAyTahsil = buAy.Sum(d => Math.Min(d.Odenen, d.Ucret));
        Bekleyen = gercek.Sum(d => d.KalanOdeme);
        BekleyenSayi = gercek.Count(d => d.KalanOdeme > 0);
        ToplamTahsil = gercek.Sum(d => Math.Min(d.Odenen, d.Ucret));
        SilinenSayisi = depo.Silinenler().Count;
    }

    public Microsoft.AspNetCore.Mvc.IActionResult OnPostAyar(string? sureDolunca)
    {
        var a = ayarlar.Oku().Kopya();
        a.SureDolunca = sureDolunca == "sil" ? "sil" : "pasif";
        ayarlar.Kaydet(a);
        TempData["Bilgi"] = sureDolunca == "sil"
            ? "Süresi dolan davetiyeler artık tamamen silinecek."
            : "Süresi dolan davetiyeler pasife alınacak; linki yeniden kullanabilirsiniz.";
        return RedirectToPage();
    }

    /// <summary>Self-servis siparişin havale/EFT'si geldi: ödendi işaretlenir, davetiye yayına alınır.</summary>
    public Microsoft.AspNetCore.Mvc.IActionResult OnPostOdendi(string? id)
    {
        if (depo.Bul(id) is not { MusteriOlusturdu: true, Pasif: false } d) return NotFound();
        var k = depo.Kopya(d);
        k.Odenen = k.Ucret;
        k.Yayinda = true;
        depo.Kaydet(k);
        TempData["Bilgi"] = $"Ödeme onaylandı, /{k.Kod} yayında. Link müşterinin sipariş sayfasında göründü; teslim mesajını WhatsApp'tan da gönderebilirsiniz.";
        return RedirectToPage("/Yonetim/Duzenle", new { id = k.Id });
    }
}

using DavetiyeWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DavetiyeWeb.Pages.Yonetim;

/// <summary>İndirim kodları: oluştur, durdur/başlat, sitede duyur, sil. Kullanım siparişlerden sayılır.</summary>
public class KuponlarModel(KuponDeposu kuponlar, DavetiyeDeposu depo, OdemeDeposu odeme) : PageModel
{
    public sealed class YeniKupon
    {
        public string Kod { get; set; } = "";
        public string Paket { get; set; } = "hepsi";
        public string Tur { get; set; } = "yuzde";
        public decimal? Deger { get; set; }
        public DateTime? SonGun { get; set; }
        public int? Sinir { get; set; }
        public bool Duyur { get; set; } = true;
    }

    public record Satir(Kupon K, int Kullanim, int Odenen, string Durum, bool Gecerli);

    [BindProperty] public YeniKupon Yeni { get; set; } = new();
    public List<Satir> Liste { get; private set; } = [];
    public bool SiparisAcik { get; private set; }

    public void OnGet() => Hazirla();

    public IActionResult OnPost()
    {
        var kod = KuponKurali.Normal(Yeni.Kod);
        var liste = kuponlar.Hepsi().ToList();
        if (!KuponKurali.GecerliKod(kod)) ModelState.AddModelError("", "Kod 3–20 karakter olmalı; yalnızca harf (A–Z), rakam ve tire kullanın.");
        else if (liste.Any(k => k.Kod == kod)) ModelState.AddModelError("", $"{kod} kodu zaten var.");
        if (Yeni.Paket is not ("hepsi" or "klasik" or "imza" or "premium")) ModelState.AddModelError("", "Geçerli paketi seçin.");
        if (Yeni.Tur is not ("yuzde" or "tutar")) ModelState.AddModelError("", "İndirim türünü seçin.");
        else if (Yeni.Deger is not { } d || d <= 0) ModelState.AddModelError("", "İndirim miktarını yazın.");
        else if (Yeni.Tur == "yuzde" && d > 90) ModelState.AddModelError("", "Yüzde indirim en fazla %90 olabilir.");
        else if (d > 100000) ModelState.AddModelError("", "İndirim tutarı çok büyük.");
        if (Yeni.SonGun is { } g && g.Date < Gorunum.TurkiyeSaati().Date) ModelState.AddModelError("", "Son gün bugünden önce olamaz.");
        if (Yeni.Sinir is { } s && (s < 1 || s > 100000)) ModelState.AddModelError("", "Kullanım sınırı 1 ile 100.000 arasında olmalı (boş = sınırsız).");
        if (!ModelState.IsValid)
        {
            Hazirla();
            return Page();
        }
        if (Yeni.Duyur) liste = liste.Select(Kopya).Select(k => { k.Duyur = false; return k; }).ToList();
        liste.Insert(0, new Kupon
        {
            Kod = kod, Paket = Yeni.Paket, Tur = Yeni.Tur, Deger = Yeni.Tur == "yuzde" ? Math.Round(Yeni.Deger!.Value, 2) : Math.Round(Yeni.Deger!.Value, 0),
            SonGun = Yeni.SonGun?.Date, Sinir = Yeni.Sinir, Aktif = true, Duyur = Yeni.Duyur, Olusturma = DateTime.UtcNow
        });
        kuponlar.Kaydet(liste);
        TempData["Bilgi"] = $"{kod} kodu oluşturuldu." + (Yeni.Duyur ? (odeme.Oku().Hazir ? " Sitenin üstündeki şeritte görünüyor." : " Siteden sipariş kapalı olduğu için şerit şu an görünmez.") : "");
        return RedirectToPage();
    }

    public IActionResult OnPostDurum(string kod) => Degistir(kod, k => k.Aktif = !k.Aktif, k => k.Aktif ? $"{k.Kod} yeniden kullanıma açıldı." : $"{k.Kod} durduruldu; yeni siparişte kullanılamaz.");

    public IActionResult OnPostDuyur(string kod)
    {
        var acilacak = kuponlar.Bul(kod) is { Duyur: false };
        return Degistir(kod, k => k.Duyur = acilacak, k => k.Duyur ? $"{k.Kod} sitenin üstündeki şeritte duyuruluyor." : $"{k.Kod} şeritten kaldırıldı.", tekDuyuru: acilacak);
    }

    public IActionResult OnPostSil(string kod)
    {
        var liste = kuponlar.Hepsi().Where(k => k.Kod != KuponKurali.Normal(kod)).ToList();
        kuponlar.Kaydet(liste);
        TempData["Bilgi"] = "Kod silindi. Bu kodla verilmiş siparişlerin indirimi korunur.";
        return RedirectToPage();
    }

    private IActionResult Degistir(string kod, Action<Kupon> islem, Func<Kupon, string> mesaj, bool tekDuyuru = false)
    {
        var n = KuponKurali.Normal(kod);
        var liste = kuponlar.Hepsi().Select(Kopya).ToList();
        if (liste.FirstOrDefault(k => k.Kod == n) is not { } hedef) return RedirectToPage();
        if (tekDuyuru) foreach (var k in liste) k.Duyur = false;
        islem(hedef);
        kuponlar.Kaydet(liste);
        TempData["Bilgi"] = mesaj(hedef);
        return RedirectToPage();
    }

    private static Kupon Kopya(Kupon k) => new()
    {
        Kod = k.Kod, Paket = k.Paket, Tur = k.Tur, Deger = k.Deger, SonGun = k.SonGun, Sinir = k.Sinir, Aktif = k.Aktif, Duyur = k.Duyur, Olusturma = k.Olusturma
    };

    private void Hazirla()
    {
        SiparisAcik = odeme.Oku().Hazir;
        var hepsi = depo.Hepsi();
        Liste = kuponlar.Hepsi().Select(k =>
        {
            var kullanim = KuponKurali.Kullanim(hepsi, k.Kod);
            var durum = !k.Aktif ? "Durduruldu" : KuponKurali.SuresiDoldu(k) ? "Süresi doldu" : k.Sinir is { } s && kullanim >= s ? "Hakkı doldu" : "Aktif";
            return new Satir(k, kullanim, KuponKurali.Odenen(hepsi, k.Kod), durum, durum == "Aktif");
        }).ToList();
    }
}

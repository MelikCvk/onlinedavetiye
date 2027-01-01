using DavetiyeWeb.Models;
using DavetiyeWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DavetiyeWeb.Pages;

/// <summary>Self-servis formu: yönetim formunun alanları + müşteri yüklemeleri ve iletişim bilgisi.</summary>
public class MusteriFormu : DavetiyeFormu
{
    public string? KapakYolu { get; set; }
    public List<string> Galeri { get; set; } = [];
    public string MusteriAdi { get; set; } = "";
    public bool Onay { get; set; }
}

/// <summary>
/// Müşteri davetiyesini kendisi oluşturur: tür → tasarım ve bilgiler (canlı önizleme) → sipariş.
/// Sipariş taslak olarak kaydedilir; havale/EFT panelden "Ödendi" ile onaylanınca yayına alınır.
/// </summary>
public class OlusturModel(DavetiyeDeposu depo, SiteDeposu site, SayfaDeposu sayfalar, SablonDeposu sablonlar, TasarimPaketDeposu paketler,
    VitrinSirasiDeposu vitrin, OdemeDeposu odeme, KuponDeposu kuponlar, MuzikKutuphanesi kutuphane, DosyaYukleyici yukleyici, SiparisSiniri siparisSiniri,
    YuklemeSiniri yuklemeSiniri, IWebHostEnvironment ortam) : PageModel
{
    public const int AzamiGaleri = 12;
    public const int ProgramSatiri = 6;
    /// <summary>Satır satır hikâye/konuşma metni kullanan premium tasarımlar.</summary>
    public static readonly string[] HikayeStilleri = ["hikaye", "sinema", "arama", "mesaj", "calan"];

    public record Tasarim(string Kod, string Ad, string Paket, string? Gorsel, bool TureUygun, decimal? Fiyat);

    [BindProperty(SupportsGet = true)] public string? Tur { get; set; }
    [BindProperty(SupportsGet = true)] public string? Stil { get; set; }
    [BindProperty(SupportsGet = true)] public string? Id { get; set; }
    [BindProperty(SupportsGet = true)] public string? A { get; set; }
    /// <summary>Duyuru şeridinden gelen indirim kodu (/olustur?kupon=KOD); kaydedince siparişe uygulanır.</summary>
    [BindProperty(SupportsGet = true)] public string? Kupon { get; set; }
    /// <summary>Davetiye sözleri sayfasından gelen hazır davet metni (/olustur?tur=..&amp;soz=..).</summary>
    [BindProperty(SupportsGet = true)] public string? Soz { get; set; }
    [BindProperty] public MusteriFormu Form { get; set; } = new();

    public SiteIcerik S { get; private set; } = new();
    public OdemeAyarlari Odeme { get; private set; } = new();
    public VitrinCerceve Cerceve => new(S, true, sayfalar.Yayinda());
    public Sablon? Sablon { get; private set; }
    public Davetiye? Mevcut { get; private set; }
    public bool TurSecimi { get; private set; }
    public List<Tasarim> Tasarimlar { get; } = [];
    private Dictionary<string, Davetiye> _demolar = [];

    public IEnumerable<(string Kod, string Ad, string Yol, bool Hazir)> Muzikler => kutuphane.Secenekler().Where(m => m.Hazir);
    public bool CiftIsim => Sablon?.CiftIsim ?? Turler.Liste.FirstOrDefault(t => t.Kod == Tur).CiftIsim;
    public string Isim1Etiketi => Sablon is null ? (CiftIsim ? "Birinci isim" : "İsim") : Sablon.Isim1Etiket + " adı";
    public string Isim2Etiketi => Sablon is { CiftIsim: true } ? Sablon.Isim2Etiket + " adı" : "İkinci isim";
    public string Kok => $"{Request.Scheme}://{Request.Host.ToUriComponent()}";
    public string? KvkkLinki => sayfalar.Yayinda().Any(p => p.Kod == YasalSayfalar.KvkkKod) ? "/sayfa/" + YasalSayfalar.KvkkKod : null;
    public string? SozlesmeLinki => sayfalar.Yayinda().FirstOrDefault(p => p.Kod.StartsWith("mesafeli-satis", StringComparison.Ordinal)) is { } p ? "/sayfa/" + p.Kod : null;
    /// <summary>"Siz hazırlayın" bağlantısının başı; mesaj sayfada eklenir.</summary>
    public string IletisimTabani => Vitrin.WhatsAppla(S) ? $"https://wa.me/{S.WhatsApp}?text=" : "/bilgi-al?konu=";
    public bool Odendi => Mevcut is not null && SelfServis.Odendi(Mevcut);
    public string TurAdi => Turler.Ad(Tur);

    public IActionResult OnGet()
    {
        Hazirla();
        if (Id is not null)
        {
            if (Mevcut is null) return NotFound();
            if (Mevcut.Pasif) return Redirect(SelfServis.SiparisLinki(Mevcut));
            Form = Formla(Mevcut);
        }
        else if (!Odeme.Hazir || TurSecimi) return Page();
        else
        {
            Form = VarsayilanForm();
            if (!string.IsNullOrWhiteSpace(Soz)) { var m = Soz.Trim().Replace("\r", ""); Form.DavetMetni = m.Length > 600 ? m[..600] : m; }
        }
        ProgramSatirlari();
        return Page();
    }

    /// <summary>Canlı önizleme: formdaki bilgilerle (kaydetmeden) davetiyeyi çizer. acik=true açılış perdesini atlar.</summary>
    public IActionResult OnPostOnizle(bool acik)
    {
        Hazirla();
        if (TurSecimi || (Id is not null && Mevcut is null)) return NotFound();
        var d = Mevcut is null ? new Davetiye { Kod = "onizleme", Tur = Tur! } : depo.Kopya(Mevcut);
        Aktar(d, onizleme: true);
        return Partial("_DavetiyeIcerik", new DavetiyeGorunumu { D = d, SayfaAdresi = $"{Kok}/{d.Kod}", Onizleme = true, Gomulu = true, AcilisAtla = acik });
    }

    /// <summary>Fotoğraf yükler (düzenleyici tek tek gönderir); siparişe bağlanmayan dosya 2 gün sonra silinir.</summary>
    public async Task<IActionResult> OnPostYukleAsync(IFormFile? dosya)
    {
        Hazirla();
        if (!Odeme.Hazir && Mevcut is null) return NotFound();
        if (!yuklemeSiniri.IzinVar(Gorunum.Ip(HttpContext)))
            return new JsonResult(new { hata = "Çok fazla fotoğraf yüklendi. Lütfen biraz sonra tekrar deneyin." }) { StatusCode = 429 };
        var (yol, hata) = await yukleyici.GorselKaydetAsync(dosya, musteri: true);
        return hata is null ? new JsonResult(new { yol }) : new JsonResult(new { hata }) { StatusCode = 400 };
    }

    public IActionResult OnPostKaydet()
    {
        Hazirla();
        if (Id is not null && Mevcut is null) return NotFound();
        if (Mevcut is { Pasif: true }) return Redirect(SelfServis.SiparisLinki(Mevcut));
        if (Mevcut is null && (!Odeme.Hazir || TurSecimi)) return RedirectToPage();
        if (Request.Form["Site"].ToString().Length > 0) return BadRequest(); // bot tuzağı
        Dogrula();
        if (ModelState.IsValid && Mevcut is null && !siparisSiniri.IzinVar(Gorunum.Ip(HttpContext)))
            ModelState.AddModelError("", "Çok fazla sipariş denemesi yapıldı. Lütfen biraz sonra tekrar deneyin.");
        if (!ModelState.IsValid)
        {
            ProgramSatirlari();
            return Page();
        }
        var d = Mevcut is null ? new Davetiye { MusteriOlusturdu = true, SablonId = Sablon?.Id, Tur = Tur! } : depo.Kopya(Mevcut);
        Aktar(d, onizleme: false);
        depo.Kaydet(d);
        return Redirect(SelfServis.SiparisLinki(d) + (Mevcut is null ? "&yeni=1" : "&kaydedildi=1"));
    }

    private void Hazirla()
    {
        S = site.Oku();
        Odeme = odeme.Oku();
        if (Id is not null)
        {
            Mevcut = depo.Bul(Id) is { MusteriOlusturdu: true } m && SelfServis.AnahtarDogru(m, A) ? m : null;
            if (Mevcut is null) return;
            Tur = Mevcut.Tur;
            if (!Stiller.Var(Stil)) Stil = Mevcut.Stil;
        }
        var demolar = depo.Hepsi().Where(d => d.Demo && d.Yayinda && !d.Pasif).ToList();
        // Vitrinden ?stil ile gelindiyse tür tasarımın örneğinden; ?tur=sec tür seçimini açar
        if (Tur is null && Stil is not null) Tur = demolar.FirstOrDefault(d => d.Stil == Stil)?.Tur;
        TurSecimi = !Turler.Var(Tur);
        if (TurSecimi) return;

        var tumSablonlar = sablonlar.Hepsi();
        // Formdaki tasarım (POST) ya da adresteki ?stil
        if (Request.HasFormContentType && Stiller.Var(Form.Stil)) Stil = Form.Stil;
        _demolar = demolar.GroupBy(d => d.Stil).ToDictionary(g => g.Key, g => g.OrderByDescending(d => d.Tur == Tur).First());
        var uygun = demolar.Where(d => d.Tur == Tur).Select(d => d.Stil).Concat(tumSablonlar.Where(s => s.Tur == Tur).Select(s => s.Stil)).ToHashSet();
        // Vitrin sırasıyla; bu türün tasarımları önce, vitrinde gizlenenler hariç (siparişin kendi tasarımı kalır)
        Tasarimlar.AddRange(Stiller.Liste
            .Where(x => !vitrin.Oku(x.Kod).Gizli || x.Kod == Mevcut?.Stil)
            .OrderBy(x => !uygun.Contains(x.Kod)).ThenBy(x => VitrinSirasiDeposu.Anahtar(vitrin.Oku(x.Kod)))
            .Select(x =>
            {
                var paket = paketler.Paket(x.Kod);
                return new Tasarim(x.Kod, Ad(x.Ad), paket, KartGorseli(x.Kod), uygun.Contains(x.Kod), SelfServis.Fiyat(S, paket));
            }));
        // Tasarım verilmediyse bu türün vitrindeki ilk (en iyi) tasarımı; şablon: tür + tasarım, yoksa türün ilk şablonu
        if (!Tasarimlar.Any(t => t.Kod == Stil)) Stil = Tasarimlar.FirstOrDefault()?.Kod;
        Sablon = tumSablonlar.FirstOrDefault(s => s.Tur == Tur && s.Stil == Stil) ?? tumSablonlar.FirstOrDefault(s => s.Tur == Tur);
    }

    public static string Ad(string stilAdi)
    {
        var ad = stilAdi.Replace("İmza · ", "").Replace("Premium · ", "");
        var p = ad.IndexOf(" (", StringComparison.Ordinal);
        return p > 0 ? ad[..p] : ad;
    }

    /// <summary>Vitrin kartındaki küçük görsel (fotoğraflı tasarımda demo kapağı, çizimlide kart-{stil}.jpg).</summary>
    private string? KartGorseli(string stil)
    {
        bool Var(string yol) => ortam.WebRootFileProvider.GetFileInfo(yol).Exists;
        var kapak = Stiller.KlasikYeni(stil) ? null : _demolar.GetValueOrDefault(stil)?.KapakYolu;
        if (kapak is not null && kapak.StartsWith("/demo/", StringComparison.Ordinal))
            return Var("/demo/k/" + kapak[6..]) ? "/demo/k/" + kapak[6..] : kapak;
        return Var($"/demo/k/kart-{stil}.jpg") ? $"/demo/k/kart-{stil}.jpg" : null;
    }

    private MusteriFormu VarsayilanForm()
    {
        var t = Turler.Liste.First(x => x.Kod == Tur);
        var demo = _demolar.GetValueOrDefault(Stil ?? "");
        return new MusteriFormu
        {
            Tur = Tur!, Stil = Stil ?? "klasik", Tema = Sablon?.Tema ?? demo?.Tema ?? "altin",
            UstBaslik = Sablon?.UstBaslik ?? t.Baslik, DavetMetni = Sablon?.DavetMetni ?? t.Metin,
            KapanisMetni = Sablon?.KapanisMetni ?? "Sizleri aramızda görmekten mutluluk duyarız.",
            HazirMuzik = kutuphane.Kod(demo?.MuzikYolu) ?? (Sablon?.Muzik ?? true ? "muzik-kutusu" : ""),
            LcvAcik = Sablon?.Lcv ?? true, AzamiKisi = Sablon?.AzamiKisi ?? 5, LcvNotu = Sablon?.LcvNotu ?? ""
        };
    }

    private MusteriFormu Formla(Davetiye d) => new()
    {
        Kod = d.Kod, Tur = d.Tur, Stil = Stil ?? d.Stil, Tema = d.Tema, UstBaslik = d.UstBaslik, Isim1 = d.Isim1, Isim2 = d.Isim2,
        DavetMetni = d.DavetMetni, AileMetni = d.AileMetni, KapanisMetni = d.KapanisMetni, Tarih = d.Tarih,
        MekanAdi = d.MekanAdi, Adres = d.Adres, HaritaBaglantisi = d.HaritaBaglantisi,
        Program = d.Program.Select(p => new ProgramMaddesi { Saat = p.Saat, Baslik = p.Baslik }).ToList(),
        EkEtkinlikAcik = d.EkEtkinlikAcik, EkEtkinlikBaslik = d.EkEtkinlikBaslik, EkEtkinlikTarih = d.EkEtkinlikTarih,
        EkEtkinlikMekan = d.EkEtkinlikMekan, EkEtkinlikAdres = d.EkEtkinlikAdres, EkEtkinlikHarita = d.EkEtkinlikHarita,
        HikayeMetni = d.HikayeMetni, Sehirler = d.Sehirler, KapakYolu = d.KapakYolu, Galeri = d.Galeri.ToList(),
        HazirMuzik = string.IsNullOrEmpty(d.MuzikYolu) ? "" : kutuphane.Kod(d.MuzikYolu) ?? "ozel",
        HediyeMetni = d.HediyeMetni, Iban = d.Iban, IbanSahibi = d.IbanSahibi, AlbumAcik = d.AlbumAcik,
        LcvAcik = d.LcvAcik, LcvSonTarih = d.LcvSonTarih, AzamiKisi = d.AzamiKisi, LcvNotu = d.LcvNotu,
        MusteriAdi = d.MusteriAdi, MusteriTelefon = d.MusteriTelefon, Onay = true
    };

    private void ProgramSatirlari()
    {
        Form.Program = Form.Program.Take(ProgramSatiri).ToList();
        while (Form.Program.Count < ProgramSatiri) Form.Program.Add(new ProgramMaddesi());
    }

    private void Dogrula()
    {
        var f = Form;
        var t = Tasarimlar.FirstOrDefault(x => x.Kod == f.Stil);
        if (t is null) ModelState.AddModelError("Form.Stil", "Bir tasarım seçin.");
        else if (t.Fiyat is null) ModelState.AddModelError("Form.Stil", "Bu tasarımın fiyatı henüz belirlenmedi; “Biz hazırlayalım” ile bize yazın.");
        else if (Odendi && t.Paket != paketler.Paket(Mevcut!.Stil))
            ModelState.AddModelError("Form.Stil", "Ödemesi yapılmış siparişte paket değişmez; aynı paketten bir tasarım seçin ya da bize yazın.");
        if (CiftIsim && string.IsNullOrWhiteSpace(f.Isim2)) ModelState.AddModelError("Form.Isim2", "İkinci ismi de yazın.");
        if (f.Tarih is { } tarih && tarih.Date < Gorunum.TurkiyeSaati().Date && tarih != Mevcut?.Tarih) ModelState.AddModelError("Form.Tarih", "Geçmiş bir tarih seçilemez.");
        if (string.IsNullOrWhiteSpace(f.MekanAdi)) ModelState.AddModelError("Form.MekanAdi", "Mekân adını yazın.");
        f.Kod = Gorunum.KisaKod(f.Kod);
        if (f.Kod.Length > 0 && Mevcut is not { Yayinda: true })
        {
            if (!Gorunum.GecerliKod(f.Kod)) ModelState.AddModelError("Form.Kod", "En az 3 karakter; yalnızca harf, rakam ve tire kullanın.");
            else if (DavetiyeDeposu.AyrilmisKodlar.Contains(f.Kod)) ModelState.AddModelError("Form.Kod", "Bu link kullanılamıyor, başka bir ad yazın.");
            else if (depo.KodKullaniliyor(f.Kod, Mevcut?.Id)) ModelState.AddModelError("Form.Kod", "Bu link başka bir davetiyede kullanılıyor, başka bir ad yazın.");
        }
        if (f.HaritaBaglantisi.Trim().Length > 0 && !Gorunum.GecerliAdres(f.HaritaBaglantisi))
            ModelState.AddModelError("Form.HaritaBaglantisi", "https:// ile başlayan bir bağlantı yapıştırın.");
        if (f.EkEtkinlikAcik)
        {
            if (string.IsNullOrWhiteSpace(f.EkEtkinlikBaslik)) ModelState.AddModelError("Form.EkEtkinlikBaslik", "Etkinliğin adını yazın (ör. Kına Gecesi).");
            if (f.EkEtkinlikTarih is null) ModelState.AddModelError("Form.EkEtkinlikTarih", "Ek etkinliğin tarih ve saatini seçin.");
            if (f.EkEtkinlikHarita.Trim().Length > 0 && !Gorunum.GecerliAdres(f.EkEtkinlikHarita))
                ModelState.AddModelError("Form.EkEtkinlikHarita", "https:// ile başlayan bir bağlantı yapıştırın.");
        }
        if (f.Tarih is { } tt && f.LcvSonTarih is { } s && s.Date > tt.Date) ModelState.AddModelError("Form.LcvSonTarih", "Son yanıt tarihi etkinlikten sonra olamaz.");
        if (f.Iban.Trim().Length > 0 && !Gorunum.GecerliIban(f.Iban)) ModelState.AddModelError("Form.Iban", "IBAN TR ile başlamalı ve 26 karakter olmalı.");
        if (f.HikayeMetni.Length > 1200 || f.Sehirler.Length > 120 || f.LcvNotu.Length > 300 || f.HediyeMetni.Length > 400 || f.EkEtkinlikBaslik.Length > 60)
            ModelState.AddModelError("", "Bazı metinler çok uzun; lütfen kısaltın.");
        foreach (var (p, i) in f.Program.Select((p, i) => (p, i)))
            if ((p.Saat?.Length ?? 0) > 10 || (p.Baslik?.Length ?? 0) > 60)
                ModelState.AddModelError($"Form.Program[{i}].Baslik", "Saat en fazla 10, başlık en fazla 60 karakter olabilir.");
        if (string.IsNullOrWhiteSpace(f.MusteriAdi) || f.MusteriAdi.Length > 80) ModelState.AddModelError("Form.MusteriAdi", "Adınızı ve soyadınızı yazın.");
        if (Gorunum.UluslararasiNumara(f.MusteriTelefon) is null) ModelState.AddModelError("Form.MusteriTelefon", "Numarayı 0532 123 45 67 biçiminde yazın.");
        if (!f.Onay) ModelState.AddModelError("Form.Onay", "Devam etmek için onaylayın.");
    }

    /// <summary>Formu davetiyeye yazar. Önizlemede boş alanlar örnek değerlerle, boş kapak tasarımın örnek fotoğrafıyla dolar.</summary>
    private void Aktar(Davetiye d, bool onizleme)
    {
        var f = Form;
        var stil = Tasarimlar.Any(t => t.Kod == f.Stil) ? f.Stil : Stil ?? "klasik";
        string Ya(string? deger, string ornek) => string.IsNullOrWhiteSpace(deger) && onizleme ? ornek : (deger ?? "").Trim();

        if (!onizleme && !d.Yayinda)
        {
            if (f.Kod.Length > 0) d.Kod = f.Kod;
            else if (string.IsNullOrEmpty(d.Kod)) d.Kod = depo.YeniKod($"{f.Isim1} {(CiftIsim ? f.Isim2 : "")}");
        }
        d.Stil = stil;
        d.Tema = Temalar.Var(f.Tema) ? f.Tema : "altin";
        d.UstBaslik = Ya(f.UstBaslik, Turler.Liste.First(t => t.Kod == Tur).Baslik);
        d.Isim1 = Ya(f.Isim1, Sablon?.Isim1Etiket ?? "Adınız");
        d.Isim2 = CiftIsim ? Ya(f.Isim2, Sablon?.Isim2Etiket ?? "İkinci isim") : "";
        d.DavetMetni = f.DavetMetni.Trim();
        d.AileMetni = f.AileMetni.Trim();
        d.KapanisMetni = f.KapanisMetni.Trim();
        d.Tarih = f.Tarih ?? Gorunum.TurkiyeSaati().Date.AddDays(90).AddHours(19);
        d.MekanAdi = Ya(f.MekanAdi, "Mekân adı");
        d.Adres = f.Adres.Trim();
        d.HaritaBaglantisi = Gorunum.GecerliAdres(f.HaritaBaglantisi) ? f.HaritaBaglantisi.Trim() : "";
        d.Program = f.Program.Where(p => !string.IsNullOrWhiteSpace(p.Baslik))
            .Select(p => new ProgramMaddesi { Saat = (p.Saat ?? "").Trim(), Baslik = p.Baslik.Trim() }).Take(ProgramSatiri).ToList();
        d.EkEtkinlikAcik = f.EkEtkinlikAcik && (f.EkEtkinlikTarih is not null || !onizleme);
        d.EkEtkinlikBaslik = f.EkEtkinlikBaslik.Trim();
        d.EkEtkinlikTarih = f.EkEtkinlikTarih;
        d.EkEtkinlikMekan = f.EkEtkinlikMekan.Trim();
        d.EkEtkinlikAdres = f.EkEtkinlikAdres.Trim();
        d.EkEtkinlikHarita = Gorunum.GecerliAdres(f.EkEtkinlikHarita) ? f.EkEtkinlikHarita.Trim() : "";
        d.HikayeMetni = f.HikayeMetni.Trim();
        d.Sehirler = f.Sehirler.Trim();
        d.KapakYolu = Yukleme(f.KapakYolu) ?? (onizleme ? _demolar.GetValueOrDefault(stil)?.KapakYolu : null);
        d.Galeri = f.Galeri.Select(Yukleme).OfType<string>().Distinct().Take(AzamiGaleri).ToList();
        if (onizleme && d.VideoYolu is null) d.VideoYolu = _demolar.GetValueOrDefault(stil)?.VideoYolu;
        if (f.HazirMuzik != "ozel") d.MuzikYolu = kutuphane.Yol(f.HazirMuzik);
        d.HediyeMetni = f.HediyeMetni.Trim();
        d.Iban = Gorunum.GecerliIban(f.Iban) ? Gorunum.IbanBicimle(f.Iban) : "";
        d.IbanSahibi = d.Iban.Length > 0 ? f.IbanSahibi.Trim() : "";
        d.AlbumAcik = f.AlbumAcik;
        d.LcvAcik = f.LcvAcik;
        d.LcvSonTarih = f.LcvSonTarih?.Date;
        d.AzamiKisi = Math.Clamp(f.AzamiKisi, 1, 20);
        d.LcvNotu = f.LcvNotu.Trim();
        if (onizleme) return;
        d.MusteriAdi = f.MusteriAdi.Trim();
        d.MusteriTelefon = f.MusteriTelefon.Trim();
        if (!SelfServis.Odendi(d) && Tasarimlar.First(t => t.Kod == stil) is { Fiyat: { } fiyat } t)
            KuponKurali.Uygula(d, fiyat, t.Paket, string.IsNullOrWhiteSpace(Kupon) ? d.KuponKodu : Kupon, kuponlar, depo.Hepsi());
    }

    /// <summary>Yalnızca bu düzenleyiciden yüklenmiş ya da zaten siparişte olan dosyalar kabul edilir.</summary>
    private string? Yukleme(string? yol)
    {
        if (string.IsNullOrWhiteSpace(yol)) return null;
        if (Mevcut is not null && (Mevcut.KapakYolu == yol || Mevcut.Galeri.Contains(yol))) return yol;
        return yol.StartsWith(DosyaYukleyici.WebYolu + DosyaYukleyici.MusteriOnEki, StringComparison.Ordinal)
            && yukleyici.DiskYolu(yol) is { } disk && System.IO.File.Exists(disk) ? yol : null;
    }
}

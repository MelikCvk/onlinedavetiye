using DavetiyeWeb.Models;
using DavetiyeWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DavetiyeWeb.Pages.Yonetim;

[RequestSizeLimit(64 * 1024 * 1024)]
[RequestFormLimits(MultipartBodyLengthLimit = 64 * 1024 * 1024)]
public class DuzenleModel(DavetiyeDeposu depo, SablonDeposu sablonlar, DosyaYukleyici yukleyici, MuzikKutuphanesi kutuphane, TalepDeposu talepler) : PageModel
{
    public const int AzamiGaleri = 12;
    public const int ProgramSatiri = 6;

    [BindProperty(SupportsGet = true)] public string? Id { get; set; }
    /// <summary>Yeni davetiyede seçilen şablon ("hepsi": şablonsuz, tüm alanlar).</summary>
    [BindProperty(SupportsGet = true, Name = "sablon")] public string? SablonId { get; set; }
    /// <summary>Şablonun gizlediği alanları da göster.</summary>
    [BindProperty(SupportsGet = true)] public bool Tum { get; set; }
    /// <summary>Süresi dolmuş (pasif) davetiyenin linkini yeni bilgilerle tekrar kullan.</summary>
    [BindProperty(SupportsGet = true)] public bool Yeniden { get; set; }
    /// <summary>"Bilgi al" talebinden oluşturuluyorsa talebin kimliği: bilgiler forma dolar, kayıtta talep okundu olur.</summary>
    [BindProperty(SupportsGet = true, Name = "talep")] public string? TalepId { get; set; }
    public Talep? Talep { get; private set; }

    [BindProperty] public DavetiyeFormu Form { get; set; } = new();
    [BindProperty] public IFormFile? Kapak { get; set; }
    [BindProperty] public bool KapakKaldir { get; set; }
    [BindProperty] public List<IFormFile> GaleriYeni { get; set; } = [];
    [BindProperty] public List<string> GaleriKaldir { get; set; } = [];
    [BindProperty] public IFormFile? Muzik { get; set; }
    [BindProperty] public bool MuzikKaldir { get; set; }
    [BindProperty] public IFormFile? Video { get; set; }
    [BindProperty] public bool VideoKaldir { get; set; }

    /// <summary>Kayıtlı hali; yeni davetiyede null.</summary>
    public Davetiye? Mevcut { get; private set; }
    public Sablon? Sablon { get; private set; }
    public IReadOnlyList<(string Kod, string Ad, string Yol, bool Hazir)> MuzikSecenekleri => kutuphane.Secenekler();
    /// <summary>Yeni davetiyede önce şablon seçilir.</summary>
    public bool SablonSecimi { get; private set; }
    public IReadOnlyList<Sablon> Sablonlar { get; private set; } = [];
    public string Kok => $"{Request.Scheme}://{Request.Host.ToUriComponent()}";

    /// <summary>Bölüm formda görünsün mü: şablon yoksa ya da "tüm alanlar" açıksa hepsi görünür.</summary>
    public bool Goster(string bolum)
    {
        if (Sablon is null || Tum) return true;
        return bolum switch
        {
            "isim2" => Sablon.CiftIsim,
            "aile" => Sablon.AileMetni,
            "program" => Sablon.Program,
            "harita" => Sablon.HaritaBaglantisi,
            "kapak" => Sablon.Kapak,
            "galeri" => Sablon.Galeri,
            "muzik" => Sablon.Muzik,
            "lcv" => Sablon.Lcv,
            "hediye" => Sablon.Hediye,
            "album" => Sablon.Album,
            _ => true
        };
    }

    public string Isim1Etiketi => Sablon is null ? "Birinci isim" : Sablon.Isim1Etiket + " adı";
    public string Isim2Etiketi => Sablon is { CiftIsim: true } ? Sablon.Isim2Etiket + " adı" : "İkinci isim";

    public IActionResult OnGet()
    {
        if (Id is null)
        {
            Talep = talepler.Bul(TalepId);
            Sablonlar = sablonlar.Hepsi();
            Sablon = sablonlar.Bul(SablonId);
            if (Sablon is null && SablonId != "hepsi")
            {
                SablonSecimi = true;
                return Page();
            }
            Form = Sablon is null ? BosForm() : SablondanForm(Sablon);
            if (Talep is not null) TalepdenDoldur(Talep);
        }
        else
        {
            Mevcut = depo.Bul(Id);
            if (Mevcut is null) return NotFound();
            Sablon = sablonlar.Bul(Mevcut.SablonId);
            Form = FormaAktar(Mevcut);
            if (Mevcut.Pasif && Yeniden) { Form.Tarih = null; Form.Yayinda = true; Form.LcvSonTarih = null; Form.Ucret = null; Form.Odenen = null; }
        }
        ProgramSatirlariniDoldur();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        Mevcut = Id is null ? null : depo.Bul(Id);
        if (Id is not null && Mevcut is null) return NotFound();
        if (Mevcut is { Pasif: true } && !Yeniden) return RedirectToPage(new { id = Mevcut.Id });
        Sablon = sablonlar.Bul(Mevcut is null ? SablonId : Mevcut.SablonId);

        Dogrula();
        if (!ModelState.IsValid) return Hatali();

        var d = Mevcut is null ? new Davetiye { SablonId = Sablon?.Id } : depo.Kopya(Mevcut);
        var yenidenKullanildi = d.Pasif;
        if (d.Pasif) { d.Pasif = false; d.PasifTarihi = null; }
        FormdanAl(d);

        // Yeni dosyaları yükle; biri hatalıysa bu istekte yüklenenleri geri sil
        var yeniDosyalar = new List<string>();
        async Task<string?> Yukle(Task<(string? Yol, string? Hata)> is_, string alan)
        {
            var (yol, hata) = await is_;
            if (hata is not null) { ModelState.AddModelError(alan, hata); return null; }
            yeniDosyalar.Add(yol!);
            return yol;
        }

        var silinecek = new List<string?>();
        if (Kapak is { Length: > 0 })
        {
            var yol = await Yukle(yukleyici.GorselKaydetAsync(Kapak), nameof(Kapak));
            if (yol is not null) { silinecek.Add(d.KapakYolu); d.KapakYolu = yol; }
        }
        else if (KapakKaldir) { silinecek.Add(d.KapakYolu); d.KapakYolu = null; }

        foreach (var k in GaleriKaldir.Where(d.Galeri.Contains).ToList()) { d.Galeri.Remove(k); silinecek.Add(k); }
        foreach (var g in GaleriYeni.Where(g => g.Length > 0))
        {
            if (d.Galeri.Count >= AzamiGaleri) { ModelState.AddModelError(nameof(GaleriYeni), $"Galeride en fazla {AzamiGaleri} fotoğraf olabilir."); break; }
            var yol = await Yukle(yukleyici.GorselKaydetAsync(g), nameof(GaleriYeni));
            if (yol is null) break;
            d.Galeri.Add(yol);
        }

        if (Video is { Length: > 0 })
        {
            var yol = await Yukle(yukleyici.VideoKaydetAsync(Video), nameof(Video));
            if (yol is not null) { silinecek.Add(d.VideoYolu); d.VideoYolu = yol; }
        }
        else if (VideoKaldir) { silinecek.Add(d.VideoYolu); d.VideoYolu = null; }

        if (Muzik is { Length: > 0 })
        {
            var yol = await Yukle(yukleyici.MuzikKaydetAsync(Muzik), nameof(Muzik));
            if (yol is not null) { silinecek.Add(d.MuzikYolu); d.MuzikYolu = yol; }
        }
        else if (MuzikKaldir) { silinecek.Add(d.MuzikYolu); d.MuzikYolu = null; }
        else if (Goster("muzik") && Form.HazirMuzik != "ozel")
        {
            // Hazır müzik ya da müziksiz; önceki yüklenen dosya varsa silinir (hazır müzik dosyalarına dokunulmaz)
            var yeni = kutuphane.Yol(Form.HazirMuzik);
            if (yeni != d.MuzikYolu) { silinecek.Add(d.MuzikYolu); d.MuzikYolu = yeni; }
        }

        if (!ModelState.IsValid)
        {
            foreach (var y in yeniDosyalar) yukleyici.Sil(y);
            return Hatali();
        }

        depo.Kaydet(d);
        foreach (var s in silinecek) yukleyici.Sil(s);
        if (Mevcut is null && talepler.Bul(TalepId) is { } talep) talepler.Isaretle(talep.Id, true);

        TempData["Bilgi"] = yenidenKullanildi
            ? $"/{d.Kod} linki yeni bilgilerle tekrar aktif edildi. Teslim mesajını müşteriye gönderebilirsiniz."
            : Mevcut is null
            ? (d.Yayinda ? "Davetiye oluşturuldu. Aşağıdaki teslim mesajını müşteriye gönderebilirsiniz." : "Davetiye taslak olarak oluşturuldu. Hazır olunca “Yayında” kutusunu işaretleyin.")
            : "Değişiklikler kaydedildi.";
        return RedirectToPage(new { id = d.Id });
    }

    public IActionResult OnPostSil()
    {
        var d = depo.Bul(Id);
        if (d is null) return NotFound();
        depo.Sil(d.Id);
        TempData["Bilgi"] = $"“{d.Isimler}” davetiyesi çöp kutusuna taşındı. {DavetiyeDeposu.SilinenSaklamaGunu} gün içinde geri alabilirsiniz.";
        return RedirectToPage("/Yonetim/Index");
    }

    public IActionResult OnPostYeniAnahtar()
    {
        var d = depo.Bul(Id);
        if (d is null || d.Pasif) return NotFound();
        var k = depo.Kopya(d);
        k.SahipAnahtari = Davetiye.YeniAnahtar();
        depo.Kaydet(k);
        TempData["Bilgi"] = "Müşteri linki yenilendi; eski link artık açılmaz.";
        return RedirectToPage(new { id = d.Id });
    }

    private IActionResult Hatali()
    {
        ProgramSatirlariniDoldur();
        return Page();
    }

    private void Dogrula()
    {
        Form.Kod = Gorunum.KisaKod(Form.Kod);
        if (Form.Kod.Length > 0)
        {
            if (!Gorunum.GecerliKod(Form.Kod))
                ModelState.AddModelError("Form.Kod", "En az 3 karakter; yalnızca harf, rakam ve tire kullanın.");
            else if (DavetiyeDeposu.AyrilmisKodlar.Contains(Form.Kod))
                ModelState.AddModelError("Form.Kod", "Bu ad sistem tarafından kullanılıyor, başka bir ad seçin.");
            else if (depo.KodKullaniliyor(Form.Kod, Mevcut?.Id))
                ModelState.AddModelError("Form.Kod", "Bu bağlantı adı başka bir davetiyede kullanılıyor.");
        }
        if (Goster("harita") && Form.HaritaBaglantisi.Trim().Length > 0 && !Gorunum.GecerliAdres(Form.HaritaBaglantisi))
            ModelState.AddModelError("Form.HaritaBaglantisi", "https:// ile başlayan bir bağlantı yapıştırın.");
        if (Form.EkEtkinlikAcik)
        {
            if (string.IsNullOrWhiteSpace(Form.EkEtkinlikBaslik))
                ModelState.AddModelError("Form.EkEtkinlikBaslik", "Etkinliğin adını yazın (ör. Kına Gecesi).");
            if (Form.EkEtkinlikTarih is null)
                ModelState.AddModelError("Form.EkEtkinlikTarih", "Ek etkinliğin tarih ve saatini seçin.");
            if (Form.EkEtkinlikHarita.Trim().Length > 0 && !Gorunum.GecerliAdres(Form.EkEtkinlikHarita))
                ModelState.AddModelError("Form.EkEtkinlikHarita", "https:// ile başlayan bir bağlantı yapıştırın.");
        }
        if (Mevcut is { Pasif: true } && Form.Tarih is { } yt && yt.Date.AddDays(Davetiye.SaklamaGunu + 1) <= Gorunum.TurkiyeSaati())
            ModelState.AddModelError("Form.Tarih", "Yeniden kullanmak için yeni etkinlik tarihini girin.");
        if (Form.Tarih is { } t && Form.LcvSonTarih is { } s && s.Date > t.Date)
            ModelState.AddModelError("Form.LcvSonTarih", "Son yanıt tarihi etkinlikten sonra olamaz.");
        if (Goster("hediye") && Form.Iban.Trim().Length > 0 && !Gorunum.GecerliIban(Form.Iban))
            ModelState.AddModelError("Form.Iban", "IBAN TR ile başlamalı ve 26 karakter olmalı.");
        if (Form.MusteriTelefon.Trim().Length > 0 && Gorunum.UluslararasiNumara(Form.MusteriTelefon) is null)
            ModelState.AddModelError("Form.MusteriTelefon", "Numarayı 0532 123 45 67 biçiminde yazın.");
        if ((Form.Odenen ?? 0) > (Form.Ucret ?? 0))
            ModelState.AddModelError("Form.Odenen", (Form.Ucret ?? 0) == 0 ? "Önce ücreti yazın." : "Ödenen, ücretten fazla olamaz.");
        foreach (var (p, i) in Form.Program.Select((p, i) => (p, i)))
        {
            if ((p.Saat?.Length ?? 0) > 10 || (p.Baslik?.Length ?? 0) > 60)
                ModelState.AddModelError($"Form.Program[{i}].Baslik", "Saat en fazla 10, başlık en fazla 60 karakter olabilir.");
        }
    }

    /// <summary>Formdaki değerleri davetiyeye yazar. Şablonun gizlediği bölümlere dokunulmaz.</summary>
    private void FormdanAl(Davetiye d)
    {
        var f = Form;
        // Bağlantı adı boşsa: yeni davetiyede isimlerden + rastgele ek (tahmin edilemesin), düzenlemede eskisi kalır
        if (f.Kod.Length > 0) d.Kod = f.Kod;
        else if (string.IsNullOrEmpty(d.Kod)) d.Kod = depo.YeniKod($"{f.Isim1} {(Goster("isim2") ? f.Isim2 : "")}");
        d.Yayinda = f.Yayinda;
        // Tür şablondan gelir; şablonsuz davetiyede formdan seçilir
        if (Sablon is null) d.Tur = Turler.Var(f.Tur) ? f.Tur : "diger";
        else if (Mevcut is null) d.Tur = Sablon.Tur;
        d.UstBaslik = f.UstBaslik.Trim();
        d.Isim1 = f.Isim1.Trim();
        if (Goster("isim2")) d.Isim2 = f.Isim2.Trim();
        d.DavetMetni = f.DavetMetni.Trim();
        if (Goster("aile")) d.AileMetni = f.AileMetni.Trim();
        d.KapanisMetni = f.KapanisMetni.Trim();
        d.Tarih = f.Tarih!.Value;
        d.MekanAdi = f.MekanAdi.Trim();
        d.Adres = f.Adres.Trim();
        if (Goster("harita")) d.HaritaBaglantisi = f.HaritaBaglantisi.Trim();
        if (Goster("program"))
            d.Program = f.Program
                .Where(p => !string.IsNullOrWhiteSpace(p.Baslik))
                .Select(p => new ProgramMaddesi { Saat = (p.Saat ?? "").Trim(), Baslik = p.Baslik.Trim() })
                .ToList();
        d.EkEtkinlikAcik = f.EkEtkinlikAcik;
        d.EkEtkinlikBaslik = f.EkEtkinlikBaslik.Trim();
        d.EkEtkinlikTarih = f.EkEtkinlikTarih;
        d.EkEtkinlikMekan = f.EkEtkinlikMekan.Trim();
        d.EkEtkinlikAdres = f.EkEtkinlikAdres.Trim();
        d.EkEtkinlikHarita = f.EkEtkinlikHarita.Trim();
        d.YaziDegisiklikleri = f.YaziDegisiklikleri.Trim();
        d.Tema = Temalar.Var(f.Tema) ? f.Tema : "altin";
        d.Stil = Stiller.Var(f.Stil) ? f.Stil : "klasik";
        d.HikayeMetni = f.HikayeMetni.Trim();
        d.Sehirler = f.Sehirler.Trim();
        if (Goster("hediye"))
        {
            d.HediyeMetni = f.HediyeMetni.Trim();
            d.Iban = Gorunum.IbanBicimle(f.Iban);
            d.IbanSahibi = f.IbanSahibi.Trim();
        }
        if (Goster("album")) d.AlbumAcik = f.AlbumAcik;
        if (Goster("lcv"))
        {
            d.LcvAcik = f.LcvAcik;
            d.LcvSonTarih = f.LcvSonTarih?.Date;
            d.AzamiKisi = f.AzamiKisi;
            d.LcvNotu = f.LcvNotu.Trim();
        }
        else if (Mevcut is null) d.LcvAcik = false;
        d.MusteriNotu = f.MusteriNotu.Trim();
        d.MusteriTelefon = f.MusteriTelefon.Trim();
        d.Ucret = f.Ucret ?? 0;
        d.Odenen = Math.Min(f.Odenen ?? 0, d.Ucret);
    }

    /// <summary>Talepteki bilgileri yeni davetiye formuna aktarır (isimler bilerek boş bırakılır).</summary>
    private void TalepdenDoldur(Talep t)
    {
        if (DateOnly.TryParse(t.Tarih, out var gun) && gun.ToDateTime(TimeOnly.MinValue) >= Gorunum.TurkiyeSaati().Date)
            Form.Tarih = gun.ToDateTime(new TimeOnly(19, 0));
        if (Gorunum.UluslararasiNumara(t.Telefon) is not null) Form.MusteriTelefon = t.Telefon.Trim();
        var not = $"Talep: {t.AdSoyad}"
            + (string.IsNullOrWhiteSpace(t.Telefon) ? "" : " · " + t.Telefon.Trim())
            + (string.IsNullOrWhiteSpace(t.Eposta) ? "" : " · " + t.Eposta.Trim())
            + (string.IsNullOrWhiteSpace(t.DavetTuru) ? "" : " · " + t.DavetTuru.Trim())
            + (string.IsNullOrWhiteSpace(t.Mesaj) ? "" : "\n" + t.Mesaj.Trim());
        Form.MusteriNotu = not.Length > 1000 ? not[..1000] : not;
    }

    private static DavetiyeFormu BosForm()
    {
        var tur = Turler.Liste[0];
        return new DavetiyeFormu { Tur = tur.Kod, UstBaslik = tur.Baslik, DavetMetni = tur.Metin, KapanisMetni = "Sizleri aramızda görmekten mutluluk duyarız.", Yayinda = true };
    }

    private static DavetiyeFormu SablondanForm(Sablon s) => new()
    {
        Tur = s.Tur, Tema = s.Tema, Stil = s.Stil, HazirMuzik = s.Muzik ? "muzik-kutusu" : "", UstBaslik = s.UstBaslik, DavetMetni = s.DavetMetni, KapanisMetni = s.KapanisMetni,
        AlbumAcik = s.Album, LcvAcik = s.Lcv, AzamiKisi = s.AzamiKisi, LcvNotu = s.LcvNotu, Yayinda = true
    };

    private DavetiyeFormu FormaAktar(Davetiye d) => new()
    {
        Kod = d.Kod, Yayinda = d.Yayinda, Tur = d.Tur, UstBaslik = d.UstBaslik, Isim1 = d.Isim1, Isim2 = d.Isim2,
        DavetMetni = d.DavetMetni, AileMetni = d.AileMetni, KapanisMetni = d.KapanisMetni, Tarih = d.Tarih,
        MekanAdi = d.MekanAdi, Adres = d.Adres, HaritaBaglantisi = d.HaritaBaglantisi,
        Program = d.Program.Select(p => new ProgramMaddesi { Saat = p.Saat, Baslik = p.Baslik }).ToList(),
        EkEtkinlikAcik = d.EkEtkinlikAcik, EkEtkinlikBaslik = d.EkEtkinlikBaslik, EkEtkinlikTarih = d.EkEtkinlikTarih,
        EkEtkinlikMekan = d.EkEtkinlikMekan, EkEtkinlikAdres = d.EkEtkinlikAdres, EkEtkinlikHarita = d.EkEtkinlikHarita,
        YaziDegisiklikleri = d.YaziDegisiklikleri,
        Tema = d.Tema, Stil = d.Stil, HikayeMetni = d.HikayeMetni, Sehirler = d.Sehirler,
        HazirMuzik = string.IsNullOrEmpty(d.MuzikYolu) ? "" : kutuphane.Kod(d.MuzikYolu) ?? "ozel", HediyeMetni = d.HediyeMetni, Iban = d.Iban, IbanSahibi = d.IbanSahibi, AlbumAcik = d.AlbumAcik, LcvAcik = d.LcvAcik, LcvSonTarih = d.LcvSonTarih, AzamiKisi = d.AzamiKisi, LcvNotu = d.LcvNotu,
        MusteriNotu = d.MusteriNotu, MusteriTelefon = d.MusteriTelefon,
        Ucret = d.Ucret > 0 ? (int)Math.Round(d.Ucret) : null, Odenen = d.Odenen > 0 ? (int)Math.Round(d.Odenen) : null
    };

    private void ProgramSatirlariniDoldur()
    {
        Form.Program = Form.Program.Take(ProgramSatiri).ToList();
        while (Form.Program.Count < ProgramSatiri) Form.Program.Add(new ProgramMaddesi());
    }
}

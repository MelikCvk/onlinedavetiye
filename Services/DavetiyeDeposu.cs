using System.IO.Compression;
using System.Collections.Concurrent;
using System.Text.Encodings.Web;
using System.Text.Json;
using DavetiyeWeb.Models;

namespace DavetiyeWeb.Services;

/// <summary>App_Data altındaki dosya yolları. Bu klasör yayın paketine girmez.</summary>
public sealed class VeriYollari
{
    public VeriYollari(string kok)
    {
        Kok = kok;
        foreach (var k in new[] { Kok, YuklemeKlasoru, DavetiyeKlasoru, YanitKlasoru, AlbumKlasoru, SilinenKlasoru, PlanKlasoru }) Directory.CreateDirectory(k);
    }

    public string Kok { get; }
    public string YoneticiDosyasi => Path.Combine(Kok, "yonetici.json");
    public string KurulumKoduDosyasi => Path.Combine(Kok, "kurulum-kodu.txt");
    public string SifreYenilemeDosyasi => Path.Combine(Kok, "sifre-yenileme-kodu.txt");
    public string YuklemeKlasoru => Path.Combine(Kok, "yuklenen");
    public string DavetiyeKlasoru => Path.Combine(Kok, "davetiyeler");
    public string YanitKlasoru => Path.Combine(Kok, "yanitlar");
    public string SilinenKlasoru => Path.Combine(Kok, "silinenler");
    public string AlbumKlasoru => Path.Combine(Kok, "album");
    /// <summary>Davet sahibinin masa düzeni ve masraf defteri: plan/{davetiyeId}.json</summary>
    public string PlanKlasoru => Path.Combine(Kok, "plan");
    public string AnahtarKlasoru => Path.Combine(Kok, "anahtarlar");

    /// <summary>Sunucuda App_Data yazma izni yoksa burada hata verir.</summary>
    public void YazmaDene()
    {
        var deneme = Path.Combine(Kok, ".yazma-denemesi");
        File.WriteAllText(deneme, DateTime.UtcNow.ToString("O"));
        File.Delete(deneme);
    }
}

/// <summary>
/// Davetiyeleri ve LCV yanıtlarını JSON dosyalarında tutar; okumalar bellekteki kopyadan yapılır.
/// Silinen davetiye ve yanıtları App_Data/silinenler klasörüne taşınır (kalıcı silinmez).
/// </summary>
public sealed class DavetiyeDeposu
{
    internal static readonly JsonSerializerOptions JsonSecenekleri = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    /// <summary>Davetiye adresi olarak kullanılamayacak adlar (sitenin kendi yolları).</summary>
    public static readonly HashSet<string> AyrilmisKodlar =
        ["yonetim", "hata", "assets", "fonts", "yuklenen", "robots", "sitemap", "favicon", "liste", "api", "admin", "www", "ornek-davetiye", "bilgi-al", "sayfa", "site-ikonu", "olustur", "siparis", "tasarim", "tasarimlar", "davetiye-sozleri"];

    private readonly VeriYollari _yollar;
    private readonly DosyaYukleyici _dosyalar;
    private readonly ILogger<DavetiyeDeposu> _log;
    private readonly Lock _kilit = new();
    private readonly ConcurrentDictionary<string, Davetiye> _davetiyeler = new();
    private readonly ConcurrentDictionary<string, List<Yanit>> _yanitlar = new();
    private readonly ConcurrentDictionary<string, List<AlbumFoto>> _album = new();

    private readonly AyarDeposu _ayarlar;

    public DavetiyeDeposu(VeriYollari yollar, DosyaYukleyici dosyalar, AyarDeposu ayarlar, ILogger<DavetiyeDeposu> log)
    {
        _ayarlar = ayarlar;
        _yollar = yollar;
        _dosyalar = dosyalar;
        _log = log;
        foreach (var dosya in Directory.GetFiles(yollar.DavetiyeKlasoru, "*.json"))
        {
            var d = Oku<Davetiye>(dosya);
            if (d is null) continue;
            _davetiyeler[d.Id] = d;
            _yanitlar[d.Id] = Oku<List<Yanit>>(YanitDosyasi(d.Id)) ?? [];
            _album[d.Id] = Oku<List<AlbumFoto>>(AlbumDosyasi(d.Id)) ?? [];
        }
        DemolariGuncelle();
    }

    /// <summary>
    /// Demo sürümü yükseldiyse (ilk kurulum dahil) satış demolarını bir kez oluşturur/günceller.
    /// Aynı adı kullanan gerçek bir davetiyeye dokunulmaz; sonradan silinen demo bir sonraki sürüme kadar geri gelmez.
    /// </summary>
    private void DemolariGuncelle()
    {
        var surumDosyasi = Path.Combine(_yollar.Kok, "demo-surumu.txt");
        var kurulu = File.Exists(surumDosyasi) && int.TryParse(File.ReadAllText(surumDosyasi).Trim(), out var v) ? v : 0;
        if (kurulu >= OrnekDavetiye.Surum) return;
        foreach (var yeni in OrnekDavetiye.Liste())
        {
            var eski = KodlaBul(yeni.Kod);
            if (eski is { Demo: false }) continue;
            if (eski is not null) { yeni.Id = eski.Id; yeni.Olusturma = eski.Olusturma; yeni.MuzikYolu = eski.MuzikYolu; } // panelden seçilen müzik korunur
            Kaydet(yeni);
        }
        // Kaldırılan tasarımların demoları silinir (yalnızca demo kayıtları; müşteri davetiyelerine dokunulmaz)
        foreach (var kod in OrnekDavetiye.Kaldirilanlar)
        {
            if (KodlaBul(kod) is not { Demo: true } eskiDemo) continue;
            _davetiyeler.TryRemove(eskiDemo.Id, out _);
            _yanitlar.TryRemove(eskiDemo.Id, out _);
            foreach (var f in new[] { Path.Combine(_yollar.DavetiyeKlasoru, eskiDemo.Id + ".json"), YanitDosyasi(eskiDemo.Id) })
                if (File.Exists(f)) File.Delete(f);
        }
        File.WriteAllText(surumDosyasi, OrnekDavetiye.Surum.ToString());
        _log.LogInformation("Satış demoları {Surum}. sürüme güncellendi.", OrnekDavetiye.Surum);
    }

    public IReadOnlyList<Davetiye> Hepsi() =>
        _davetiyeler.Values.OrderByDescending(d => d.Olusturma).ToList();

    public Davetiye? Bul(string? id) => id is not null && _davetiyeler.TryGetValue(id, out var d) ? d : null;

    public Davetiye? KodlaBul(string? kod) =>
        string.IsNullOrEmpty(kod) ? null : _davetiyeler.Values.FirstOrDefault(d => d.Kod == kod);

    public bool KodKullaniliyor(string kod, string? haricId) =>
        _davetiyeler.Values.Any(d => d.Kod == kod && d.Id != haricId);

    /// <summary>
    /// Yeni davetiye için isimlerden temiz bağlantı adı: "Ömer & Ayşe" → "omer-ayse".
    /// Alınmışsa ya da sistem adıysa sonuna sayı eklenir: "omer-ayse-2".
    /// </summary>
    public string YeniKod(string isimler)
    {
        var temel = Gorunum.KisaKod(isimler);
        if (temel.Length < 3) temel = "davetiye";
        if (temel.Length > 40) temel = temel[..40].Trim('-');
        for (var i = 1; ; i++)
        {
            var kod = i == 1 ? temel : $"{temel}-{i}";
            if (!AyrilmisKodlar.Contains(kod) && !kod.StartsWith("ornek", StringComparison.Ordinal) && !KodKullaniliyor(kod, null)) return kod;
        }
    }

    /// <summary>Davetiyeyi kaydeder. Kayıtlı nesneyi değiştirmeyin; kopyasını düzenleyip buraya verin.</summary>
    public void Kaydet(Davetiye d)
    {
        lock (_kilit)
        {
            d.Guncelleme = Gorunum.TurkiyeSaati();
            if (d.Olusturma == default) d.Olusturma = d.Guncelleme;
            Yaz(Path.Combine(_yollar.DavetiyeKlasoru, d.Id + ".json"), d);
            _davetiyeler[d.Id] = d;
            _yanitlar.TryAdd(d.Id, []);
        }
    }

    public Davetiye Kopya(Davetiye d) =>
        JsonSerializer.Deserialize<Davetiye>(JsonSerializer.Serialize(d, JsonSecenekleri), JsonSecenekleri)!;

    /// <summary>
    /// Davetiyeyi çöp kutusuna taşır: davetiye, yanıtlar ve masa planı App_Data/silinenler klasöründe
    /// <see cref="SilinenSaklamaGunu"/> gün kalır, bu sürede panelden geri alınabilir. Kapak, galeri ve müzik
    /// dosyaları da o zamana kadar saklanır, sonra silinir. Misafirlerin anı albümü fotoğrafları hemen silinir.
    /// </summary>
    public void Sil(string id)
    {
        lock (_kilit)
        {
            if (!_davetiyeler.TryRemove(id, out var d)) return;
            _yanitlar.TryRemove(id, out _);
            AlbumuSil(id);
            var damga = Gorunum.TurkiyeSaati().ToString("yyyyMMdd-HHmmss");
            Tasi(Path.Combine(_yollar.DavetiyeKlasoru, id + ".json"), Path.Combine(_yollar.SilinenKlasoru, $"{damga}-{d.Kod}-davetiye.json"));
            Tasi(YanitDosyasi(id), Path.Combine(_yollar.SilinenKlasoru, $"{damga}-{d.Kod}-yanitlar.json"));
            Tasi(Path.Combine(_yollar.PlanKlasoru, id + ".json"), Path.Combine(_yollar.SilinenKlasoru, $"{damga}-{d.Kod}-plan.json"));
        }
    }

    // ---------- Çöp kutusu ----------

    public sealed record SilinenDavetiye(string Anahtar, Davetiye D, DateTime Silinme, DateTime KaliciSilinme, bool YanitVar);

    private static readonly System.Text.RegularExpressions.Regex SilinenAdi =
        new(@"^(\d{8}-\d{6})-[A-Za-z0-9-]+$", System.Text.RegularExpressions.RegexOptions.CultureInvariant);

    /// <summary>Çöp kutusundaki davetiyeler, en son silinen üstte.</summary>
    public IReadOnlyList<SilinenDavetiye> Silinenler()
    {
        var liste = new List<SilinenDavetiye>();
        foreach (var f in new DirectoryInfo(_yollar.SilinenKlasoru).GetFiles("*-davetiye.json"))
        {
            var anahtar = f.Name[..^"-davetiye.json".Length];
            var m = SilinenAdi.Match(anahtar);
            if (!m.Success) continue;
            Davetiye? d;
            try { d = JsonSerializer.Deserialize<Davetiye>(File.ReadAllText(f.FullName), JsonSecenekleri); }
            catch { continue; }
            if (d is null) continue;
            var silinme = DateTime.TryParseExact(m.Groups[1].Value, "yyyyMMdd-HHmmss", System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out var t) ? t : f.LastWriteTime;
            var kalici = f.LastWriteTimeUtc.AddDays(SilinenSaklamaGunu).AddHours(3); // Türkiye saati (UTC+3)
            liste.Add(new SilinenDavetiye(anahtar, d, silinme, kalici, File.Exists(Path.Combine(_yollar.SilinenKlasoru, anahtar + "-yanitlar.json"))));
        }
        return liste.OrderByDescending(x => x.Silinme).ToList();
    }

    private string? SilinenYolu(string? anahtar, string ek) =>
        anahtar is not null && SilinenAdi.IsMatch(anahtar) ? Path.Combine(_yollar.SilinenKlasoru, $"{anahtar}-{ek}.json") : null;

    /// <summary>Çöp kutusundaki davetiyeyi geri yükler. Bağlantı adı bu arada alındıysa yeni ad verilir.</summary>
    public (Davetiye? D, string Mesaj) GeriYukle(string? anahtar)
    {
        var dosya = SilinenYolu(anahtar, "davetiye");
        if (dosya is null || !File.Exists(dosya)) return (null, "Kayıt çöp kutusunda bulunamadı.");
        lock (_kilit)
        {
            Davetiye? d;
            try { d = JsonSerializer.Deserialize<Davetiye>(File.ReadAllText(dosya), JsonSecenekleri); }
            catch { d = null; }
            if (d is null || string.IsNullOrEmpty(d.Id)) return (null, "Kayıt okunamadı.");
            if (_davetiyeler.ContainsKey(d.Id)) return (null, "Bu davetiye zaten panelde.");

            var eskiKod = d.Kod;
            if (string.IsNullOrEmpty(d.Kod) || AyrilmisKodlar.Contains(d.Kod) || KodKullaniliyor(d.Kod, null))
                d.Kod = YeniKod(d.Isimler);
            // Silinmiş dosyalara bağlantı kalmasın (eski sürümde silinenlerin dosyaları hemen silinirdi)
            bool Var(string? yol) => _dosyalar.DiskYolu(yol) is not { } disk || File.Exists(disk);
            if (!Var(d.KapakYolu)) d.KapakYolu = null;
            if (!Var(d.MuzikYolu)) d.MuzikYolu = null;
            if (!Var(d.VideoYolu)) d.VideoYolu = null;
            d.Galeri = d.Galeri.Where(Var).ToList();

            var yanitlar = Oku<List<Yanit>>(SilinenYolu(anahtar, "yanitlar")!) ?? [];
            Kaydet(d);
            Yaz(YanitDosyasi(d.Id), yanitlar);
            _yanitlar[d.Id] = yanitlar;
            var plan = SilinenYolu(anahtar, "plan")!;
            if (File.Exists(plan)) File.Move(plan, Path.Combine(_yollar.PlanKlasoru, d.Id + ".json"), overwrite: true);
            File.Delete(dosya);
            var yanitYedegi = SilinenYolu(anahtar, "yanitlar")!;
            if (File.Exists(yanitYedegi)) File.Delete(yanitYedegi);
            return (d, d.Kod == eskiKod
                ? $"“{d.Isimler}” geri yüklendi; /{d.Kod} linki yeniden çalışıyor."
                : $"“{d.Isimler}” geri yüklendi. /{eskiKod} başka bir davetiyede kullanıldığı için yeni linki /{d.Kod} oldu.");
        }
    }

    /// <summary>Çöp kutusundaki kaydı ve dosyalarını beklemeden kalıcı olarak siler.</summary>
    public bool KaliciSil(string? anahtar)
    {
        var dosya = SilinenYolu(anahtar, "davetiye");
        if (dosya is null || !File.Exists(dosya)) return false;
        lock (_kilit)
        {
            SilinenDosyalariSil(dosya);
            foreach (var ek in new[] { "davetiye", "yanitlar", "plan" })
            {
                var f = SilinenYolu(anahtar, ek)!;
                if (File.Exists(f)) File.Delete(f);
            }
            return true;
        }
    }

    /// <summary>Çöp kutusundaki davetiyenin kapak, galeri ve müzik dosyalarını siler (panelde kullanılmıyorsa).</summary>
    private void SilinenDosyalariSil(string davetiyeDosyasi)
    {
        Davetiye? d;
        try { d = JsonSerializer.Deserialize<Davetiye>(File.ReadAllText(davetiyeDosyasi), JsonSecenekleri); }
        catch { return; }
        if (d is null || _davetiyeler.ContainsKey(d.Id)) return;
        var kullanilan = _davetiyeler.Values.SelectMany(x => x.Galeri.Append(x.KapakYolu).Append(x.MuzikYolu).Append(x.VideoYolu)).ToHashSet();
        foreach (var yol in d.Galeri.Append(d.KapakYolu).Append(d.MuzikYolu).Append(d.VideoYolu))
            if (yol is not null && !kullanilan.Contains(yol)) _dosyalar.Sil(yol);
    }

    public const int SilinenSaklamaGunu = 30;

    /// <summary>
    /// Etkinlikten <see cref="Davetiye.SaklamaGunu"/> gün sonra davetiyeyi pasife alır ve kişisel verileri siler:
    /// fotoğraflar, müzik, misafir yanıtları, metinler ve adres. Panelde yalnızca isimler, tarih ve müşteri notu kalır.
    /// Örnek (demo) davetiyenin tarihi ileri alınır. Silinenler klasöründeki eski yedekler de temizlenir.
    /// </summary>
    /// <summary>Ödemesi bildirilmeyen self-servis siparişlerin bekletildiği gün sayısı.</summary>
    public const int SiparisSaklamaGunu = 7;

    /// <summary>
    /// Self-servis düzenleyicide yüklenip hiçbir davetiyeye bağlanmayan fotoğrafları (2 günden eski) siler.
    /// Çöp kutusundaki kayıtların dosyalarına dokunulmaz (geri yüklenebilirler).
    /// </summary>
    private void SahipsizYuklemeleriSil()
    {
        var klasor = new DirectoryInfo(_yollar.YuklemeKlasoru);
        if (!klasor.Exists) return;
        var adaylar = klasor.GetFiles(DosyaYukleyici.MusteriOnEki + "*").Where(f => f.LastWriteTimeUtc < DateTime.UtcNow.AddDays(-2)).ToList();
        if (adaylar.Count == 0) return;
        var kullanilan = _davetiyeler.Values.SelectMany(d => d.Galeri.Append(d.KapakYolu)).OfType<string>().ToHashSet();
        var cop = string.Concat(new DirectoryInfo(_yollar.SilinenKlasoru).GetFiles("*-davetiye.json").Select(f => File.ReadAllText(f.FullName)));
        foreach (var f in adaylar)
            if (!kullanilan.Contains(DosyaYukleyici.WebYolu + f.Name) && !cop.Contains(f.Name, StringComparison.Ordinal))
                f.Delete();
    }

    public int SuresiDolanlariTemizle()
    {
        var simdi = Gorunum.TurkiyeSaati();
        var sayi = 0;
        foreach (var d in _davetiyeler.Values.ToList())
        {
            if (d.Demo)
            {
                if (simdi.Date > d.Tarih.Date)
                {
                    var k = Kopya(d);
                    while (k.Tarih.Date < simdi.Date.AddDays(60)) k.Tarih = k.Tarih.AddDays(91);
                    Kaydet(k);
                }
                continue;
            }
            // Ödemesi bildirilmeyen self-servis sipariş: çöp kutusuna (oradan geri alınabilir, 30 günde kalıcı silinir)
            if (d is { MusteriOlusturdu: true, Yayinda: false, OdemeBildirimi: null } && d.Odenen <= 0 && d.Olusturma < simdi.AddDays(-SiparisSaklamaGunu))
            {
                Sil(d.Id);
                _log.LogInformation("Ödenmeyen sipariş çöp kutusuna taşındı: {Kod}", d.Kod);
                sayi++;
                continue;
            }
            if (d.Pasif || simdi < d.BitisZamani) continue;

            // Kaydet kendi kilidini alır; aynı davetiye iki kez işlense de sonuç aynıdır
            var p = Kopya(d);
            p.Pasif = true;
            p.PasifTarihi = simdi;
            p.Yayinda = false;
            p.DavetMetni = p.AileMetni = p.KapanisMetni = p.MekanAdi = p.Adres = p.HaritaBaglantisi = p.LcvNotu = "";
            p.HediyeMetni = p.Iban = p.IbanSahibi = "";
            p.Program = [];
            p.KapakYolu = p.MuzikYolu = p.VideoYolu = null;
            p.HikayeMetni = p.Sehirler = "";
            p.EkEtkinlikAcik = false;
            p.EkEtkinlikTarih = null;
            p.EkEtkinlikBaslik = p.EkEtkinlikMekan = p.EkEtkinlikAdres = p.EkEtkinlikHarita = p.YaziDegisiklikleri = "";
            p.Galeri = [];
            p.SahipAnahtari = Davetiye.YeniAnahtar();
            Kaydet(p);
            DosyalariSil(d);
            if (_yanitlar.TryGetValue(d.Id, out var l)) lock (l) l.Clear();
            if (File.Exists(YanitDosyasi(d.Id))) File.Delete(YanitDosyasi(d.Id));
            AlbumuSil(d.Id);
            var plan = Path.Combine(_yollar.PlanKlasoru, d.Id + ".json");
            if (File.Exists(plan)) File.Delete(plan); // misafir adları kişisel veridir
            if (_ayarlar.Oku().SureDolunca == "sil") Sil(d.Id);

            _log.LogInformation("Süresi dolan davetiye pasife alındı, verileri silindi: {Kod}", d.Kod);
            sayi++;
        }

        SahipsizYuklemeleriSil();

        foreach (var f in new DirectoryInfo(_yollar.SilinenKlasoru).GetFiles())
            if (f.LastWriteTimeUtc < DateTime.UtcNow.AddDays(-SilinenSaklamaGunu))
            {
                if (f.Name.EndsWith("-davetiye.json", StringComparison.Ordinal)) lock (_kilit) SilinenDosyalariSil(f.FullName);
                f.Delete();
            }
        return sayi;
    }

    private void DosyalariSil(Davetiye d)
    {
        _dosyalar.Sil(d.KapakYolu);
        _dosyalar.Sil(d.MuzikYolu);
        _dosyalar.Sil(d.VideoYolu);
        foreach (var g in d.Galeri) _dosyalar.Sil(g);
    }

    // ---------- Yanıtlar ----------

    public IReadOnlyList<Yanit> Yanitlar(string davetiyeId)
    {
        if (!_yanitlar.TryGetValue(davetiyeId, out var l)) return [];
        lock (l) return l.OrderByDescending(y => y.Tarih).ToList();
    }

    public YanitOzeti Ozet(string davetiyeId) => YanitOzeti.Hesapla(Yanitlar(davetiyeId));

    public Yanit? YanitBul(string davetiyeId, string? yanitId)
    {
        if (yanitId is null || !_yanitlar.TryGetValue(davetiyeId, out var l)) return null;
        lock (l) return l.FirstOrDefault(y => y.Id == yanitId);
    }

    /// <summary>Yeni yanıt ekler; aynı tarayıcıdan gelen yanıt varsa (oncekiId) onu günceller.</summary>
    public Yanit YanitKaydet(string davetiyeId, Yanit yeni, string? oncekiId)
    {
        var l = _yanitlar.GetOrAdd(davetiyeId, _ => []);
        lock (l)
        {
            var eski = oncekiId is null ? null : l.FirstOrDefault(y => y.Id == oncekiId);
            if (eski is not null)
            {
                yeni.Id = eski.Id;
                yeni.Guncellendi = true;
                l.Remove(eski);
            }
            yeni.Tarih = Gorunum.TurkiyeSaati();
            l.Add(yeni);
            Yaz(YanitDosyasi(davetiyeId), l);
            return yeni;
        }
    }

    public void YanitSil(string davetiyeId, string yanitId)
    {
        if (!_yanitlar.TryGetValue(davetiyeId, out var l)) return;
        lock (l)
        {
            if (l.RemoveAll(y => y.Id == yanitId) > 0) Yaz(YanitDosyasi(davetiyeId), l);
        }
    }

    // ---------- Anı albümü ----------

    public IReadOnlyList<AlbumFoto> Album(string davetiyeId)
    {
        if (!_album.TryGetValue(davetiyeId, out var l)) return [];
        lock (l) return l.OrderByDescending(f => f.Tarih).ToList();
    }

    public int AlbumSayisi(string davetiyeId)
    {
        if (!_album.TryGetValue(davetiyeId, out var l)) return 0;
        lock (l) return l.Count;
    }

    /// <summary>Fotoğrafları albüme ekler; albüm dolduysa sığmayanlar eklenmez ve eklenmeyenler döner.</summary>
    public IReadOnlyList<AlbumFoto> AlbumeEkle(string davetiyeId, IEnumerable<AlbumFoto> fotolar)
    {
        var l = _album.GetOrAdd(davetiyeId, _ => []);
        var eklenmeyen = new List<AlbumFoto>();
        lock (l)
        {
            foreach (var f in fotolar)
            {
                if (l.Count >= Davetiye.AzamiAlbum) { eklenmeyen.Add(f); continue; }
                f.Tarih = Gorunum.TurkiyeSaati();
                l.Add(f);
            }
            Yaz(AlbumDosyasi(davetiyeId), l);
        }
        return eklenmeyen;
    }

    public void AlbumFotoSil(string davetiyeId, string fotoId)
    {
        if (!_album.TryGetValue(davetiyeId, out var l)) return;
        lock (l)
        {
            var f = l.FirstOrDefault(x => x.Id == fotoId);
            if (f is null) return;
            l.Remove(f);
            Yaz(AlbumDosyasi(davetiyeId), l);
            _dosyalar.Sil(f.Yol);
        }
    }

    /// <summary>Misafir fotoğrafları kişisel veridir: yedeği tutulmaz, hemen silinir.</summary>
    private void AlbumuSil(string davetiyeId)
    {
        if (_album.TryGetValue(davetiyeId, out var l))
        {
            lock (l)
            {
                foreach (var f in l) _dosyalar.Sil(f.Yol);
                l.Clear();
            }
        }
        if (File.Exists(AlbumDosyasi(davetiyeId))) File.Delete(AlbumDosyasi(davetiyeId));
    }

    /// <summary>Albümü ZIP olarak geçici dosyaya yazar; dosya okunup kapanınca silinir.</summary>
    public FileStream AlbumZip(Davetiye d)
    {
        var yol = Path.Combine(Path.GetTempPath(), "album-" + Guid.NewGuid().ToString("N") + ".zip");
        using (var zip = System.IO.Compression.ZipFile.Open(yol, System.IO.Compression.ZipArchiveMode.Create))
        {
            var sira = 0;
            foreach (var f in Album(d.Id).OrderBy(f => f.Tarih))
            {
                var kaynak = _dosyalar.DiskYolu(f.Yol);
                if (kaynak is null || !File.Exists(kaynak)) continue;
                var ad = Gorunum.KisaKod(f.Ad);
                var giris = $"{++sira:000}{(ad.Length > 0 ? "-" + ad : "")}{Path.GetExtension(kaynak)}";
                zip.CreateEntryFromFile(kaynak, giris, System.IO.Compression.CompressionLevel.NoCompression);
            }
        }
        return new FileStream(yol, FileMode.Open, FileAccess.Read, FileShare.None, 81920, FileOptions.DeleteOnClose | FileOptions.Asynchronous);
    }

    // ---------- Dosya işlemleri ----------

    private string AlbumDosyasi(string id) => Path.Combine(_yollar.AlbumKlasoru, id + ".json");

    private string YanitDosyasi(string id) => Path.Combine(_yollar.YanitKlasoru, id + ".json");

    private static void Yaz<T>(string hedef, T veri)
    {
        var gecici = hedef + ".tmp";
        File.WriteAllText(gecici, JsonSerializer.Serialize(veri, JsonSecenekleri));
        File.Move(gecici, hedef, overwrite: true);
    }

    private T? Oku<T>(string dosya) where T : class
    {
        if (!File.Exists(dosya)) return null;
        try
        {
            return JsonSerializer.Deserialize<T>(File.ReadAllText(dosya), JsonSecenekleri);
        }
        catch (Exception ex)
        {
            // Bozuk dosyanın üzerine yazmıyoruz: elle düzeltilebilsin diye kenara alınır
            _log.LogError(ex, "{Dosya} okunamadı, kenara alındı.", dosya);
            Tasi(dosya, dosya + ".bozuk-" + DateTime.UtcNow.Ticks);
            return null;
        }
    }

    private static void Tasi(string kaynak, string hedef)
    {
        if (!File.Exists(kaynak)) return;
        File.Move(kaynak, hedef, overwrite: true);
        // Saklama süresi taşındığı andan sayılsın
        File.SetLastWriteTimeUtc(hedef, DateTime.UtcNow);
    }
}

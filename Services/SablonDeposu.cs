using System.Text;
using System.Text.Json;
using DavetiyeWeb.Models;

namespace DavetiyeWeb.Services;

/// <summary>Davetiye şablonları (App_Data/sablonlar.json). İlk açılışta hazır şablonlar oluşturulur.</summary>
public sealed class SablonDeposu
{
    private readonly string _dosya;
    private readonly ILogger<SablonDeposu> _log;
    private readonly Lock _kilit = new();
    private List<Sablon> _liste;

    public SablonDeposu(VeriYollari yollar, ILogger<SablonDeposu> log)
    {
        _dosya = Path.Combine(yollar.Kok, "sablonlar.json");
        _log = log;
        _liste = Oku() ?? [];
        if (!File.Exists(_dosya))
        {
            _liste = Varsayilanlar();
            Yaz();
            File.WriteAllText(_surumDosyasi, Surum.ToString());
        }
        else EksikleriEkle();
    }

    /// <summary>Hazır şablon seti büyüdükçe artırılır; eksik hazır şablonlar (ada göre) bir kez eklenir.</summary>
    public const int Surum = 7;
    private string _surumDosyasi => Path.Combine(Path.GetDirectoryName(_dosya)!, "sablon-surumu.txt");

    private void EksikleriEkle()
    {
        var mevcut = File.Exists(_surumDosyasi) && int.TryParse(File.ReadAllText(_surumDosyasi).Trim(), out var v) ? v : 1;
        if (mevcut >= Surum) return;
        var adlar = _liste.Select(x => x.Ad).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var eksik = Varsayilanlar().Where(x => !adlar.Contains(x.Ad)).ToList();
        if (eksik.Count > 0)
        {
            _liste = [.. _liste, .. eksik];
            Yaz();
            _log.LogInformation("{Sayi} yeni hazır şablon eklendi.", eksik.Count);
        }
        File.WriteAllText(_surumDosyasi, Surum.ToString());
    }

    public IReadOnlyList<Sablon> Hepsi() => Volatile.Read(ref _liste).OrderBy(s => s.Sira).ThenBy(s => s.Ad).ToList();

    public Sablon? Bul(string? id) => id is null ? null : Volatile.Read(ref _liste).FirstOrDefault(s => s.Id == id);

    public void Kaydet(Sablon s)
    {
        lock (_kilit)
        {
            var yeni = _liste.Where(x => x.Id != s.Id).Append(s).ToList();
            if (s.Sira == 0) s.Sira = yeni.Max(x => x.Sira) + 1;
            Volatile.Write(ref _liste, yeni);
            Yaz();
        }
    }

    public void Sil(string id)
    {
        lock (_kilit)
        {
            Volatile.Write(ref _liste, _liste.Where(x => x.Id != id).ToList());
            Yaz();
        }
    }

    /// <summary>Şablonun alanlarına göre müşteriye gönderilecek "bilgilerinizi gönderin" mesajı.</summary>
    public static string BilgiMetniUret(Sablon s)
    {
        var maddeler = new List<string>();
        maddeler.Add(s.CiftIsim
            ? $"{s.Isim1Etiket} ve {s.Isim2Etiket.ToLower(Gorunum.Tr)} adı (davetiyede görünecek şekilde)"
            : $"{s.Isim1Etiket} adı (davetiyede görünecek şekilde)");
        maddeler.Add("Tarih ve saat");
        maddeler.Add("Mekânın adı ve açık adresi");
        if (s.HaritaBaglantisi) maddeler.Add("Mekânın Google Haritalar konum linki (Haritalar → Paylaş → Bağlantıyı kopyala)");
        if (s.AileMetni) maddeler.Add("Aile bilgisi, ör. anne ve baba isimleri (isteğe bağlı)");
        if (s.Program) maddeler.Add("Program akışı, ör. 19:00 Karşılama, 20:00 Yemek (isteğe bağlı)");
        if (s.Kapak) maddeler.Add("Kapak için 1 fotoğraf (dikey ya da kare olursa en güzel görünür)");
        if (s.Galeri) maddeler.Add("Galeri için en fazla 12 fotoğraf (isteğe bağlı)");
        if (s.Muzik) maddeler.Add("Davetiye açılınca çalmasını istediğiniz şarkının adı ya da MP3 dosyası (isteğe bağlı)");
        if (s.Hediye) maddeler.Add("Hediye için IBAN ve hesap sahibinin adı (isteğe bağlı; takı/hediye göndermek isteyen misafirler için)");
        if (s.Album) maddeler.Add("Anı albümü ister misiniz? (Misafirleriniz etkinlik günü çektikleri fotoğrafları davetiyeden size gönderir.)");
        if (s.Lcv) maddeler.Add($"Katılım yanıtları için son tarih ve bir davetlinin en fazla kaç kişiyle gelebileceği (varsayılan {s.AzamiKisi} kişi)");
        maddeler.Add("Davetiyede görmek istediğiniz özel bir metin varsa onu da yazabilirsiniz");

        var sb = new StringBuilder();
        sb.AppendLine("Merhaba! 😊");
        sb.AppendLine($"{Turler.Ad(s.Tur)} davetiyenizi hazırlayabilmemiz için aşağıdaki bilgileri bu mesaja yanıt olarak gönderebilir misiniz?");
        sb.AppendLine();
        for (var i = 0; i < maddeler.Count; i++) sb.AppendLine($"{i + 1}. {maddeler[i]}");
        sb.AppendLine();
        sb.AppendLine("Bilgileriniz gelince davetiyenizi hazırlayıp linkini size göndereceğiz.");
        sb.Append($"Not: Davetiyeniz etkinlikten {Davetiye.SaklamaGunu} gün sonra yayından kaldırılır; fotoğraflar ve misafir yanıtları silinir.");
        return sb.ToString();
    }

    /// <summary>Davetiye hazır olunca müşteriye gönderilen mesaj.</summary>
    public static string TeslimMetni(Davetiye d, string davetiyeLinki, string listeLinki)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Davetiyeniz hazır! 🎉");
        sb.AppendLine();
        sb.AppendLine("Davetiye linki (misafirlerinize bunu gönderin):");
        sb.AppendLine(davetiyeLinki);
        sb.AppendLine();
        sb.AppendLine("İpucu: Linkin sonuna ?ad=Ahmet Bey eklerseniz davetiye “Sevgili Ahmet Bey,” diye açılır.");
        if (d.LcvAcik || d.AlbumAcik)
        {
            sb.AppendLine();
            sb.AppendLine(d.LcvAcik && d.AlbumAcik ? "Katılım listeniz ve anı albümünüz (yalnızca sizin için, kimseyle paylaşmayın):"
                : d.LcvAcik ? "Katılım listeniz (yalnızca sizin için, kimseyle paylaşmayın):"
                : "Anı albümünüz (yalnızca sizin için, kimseyle paylaşmayın):");
            sb.AppendLine(listeLinki);
        }
        sb.AppendLine();
        sb.Append($"Davetiyeniz {Gorunum.KisaTarih(d.BitisZamani.AddDays(-1))} tarihine kadar açık kalır; sonra yayından kaldırılır ve bilgiler silinir.");
        return sb.ToString();
    }

    private List<Sablon>? Oku()
    {
        if (!File.Exists(_dosya)) return null;
        try { return JsonSerializer.Deserialize<List<Sablon>>(File.ReadAllText(_dosya), DavetiyeDeposu.JsonSecenekleri); }
        catch (Exception ex)
        {
            _log.LogError(ex, "sablonlar.json okunamadı.");
            File.Move(_dosya, _dosya + ".bozuk-" + DateTime.UtcNow.Ticks);
            return null;
        }
    }

    private void Yaz()
    {
        var gecici = _dosya + ".tmp";
        File.WriteAllText(gecici, JsonSerializer.Serialize(_liste, DavetiyeDeposu.JsonSecenekleri));
        File.Move(gecici, _dosya, overwrite: true);
    }

    private static List<Sablon> Varsayilanlar()
    {
        Sablon S(int sira, string ad, string tur, string tema, string e1, string e2, Action<Sablon>? ayar = null)
        {
            var t = Turler.Liste.First(x => x.Kod == tur);
            var s = new Sablon
            {
                Sira = sira, Ad = ad, Tur = tur, Tema = tema, Isim1Etiket = e1, Isim2Etiket = e2,
                UstBaslik = t.Baslik, DavetMetni = t.Metin, KapanisMetni = "Sizleri aramızda görmekten mutluluk duyarız."
            };
            ayar?.Invoke(s);
            s.BilgiMetni = BilgiMetniUret(s);
            return s;
        }
        return
        [
            S(0, "Düğün · Sinematik", "dugun", "altin", "Gelin", "Damat", s => { s.Stil = "sinematik"; s.Hediye = true; s.Album = true; }),
            S(10, "Düğün · Gelin Arabası", "dugun", "altin", "Gelin", "Damat", s => { s.Stil = "araba"; s.Hediye = true; s.Album = true; }),
            S(11, "Düğün · Kapadokya", "dugun", "altin", "Gelin", "Damat", s => { s.Stil = "balon"; s.Hediye = true; s.Album = true; }),
            S(12, "Düğün · Boğaz Gecesi", "dugun", "gece", "Gelin", "Damat", s => { s.Stil = "bogaz"; s.Hediye = true; s.Album = true; }),
            S(13, "Düğün · Yıldızlı Gece", "dugun", "gece", "Gelin", "Damat", s => { s.Stil = "gece"; s.Hediye = true; s.Album = true; }),
            S(14, "Düğün · Botanik", "dugun", "zeytin", "Gelin", "Damat", s => { s.Stil = "botanik"; s.Hediye = true; s.Album = true; }),
            S(15, "Düğün · Editoryal", "dugun", "altin", "Gelin", "Damat", s => { s.Stil = "editoryal"; s.Hediye = true; s.Album = true; }),
            S(16, "Düğün · Vintage Mektup", "dugun", "altin", "Gelin", "Damat", s => { s.Stil = "mektup"; s.Hediye = true; s.Album = true; }),
            S(20, "Nişan · Yüzük", "nisan", "gul", "Gelin adayı", "Damat adayı", s => { s.Stil = "yuzuk"; s.UstBaslik = "Nişanlanıyoruz"; }),
            S(21, "Nişan · Botanik", "nisan", "zeytin", "Gelin adayı", "Damat adayı", s => { s.Stil = "botanik"; s.Galeri = false; }),
            S(30, "Söz · Mektup", "soz", "altin", "Gelin adayı", "Damat adayı", s => { s.Stil = "mektup"; s.UstBaslik = "Söz kesiyoruz"; s.Galeri = false; s.Album = false; }),
            S(40, "Kına · Lale", "kina", "bordo", "Gelin", "Damat", s => s.Stil = "lale"),
            S(41, "Kına · Sinematik", "kina", "bordo", "Gelin", "Damat", s => s.Stil = "sinematik"),
            S(50, "Sünnet · Şehzade", "sunnet", "altin", "Sünnet olacak çocuğun", "", s => { s.Stil = "sehzade"; s.Galeri = false; s.Kapak = false; s.Hediye = true; }),
            S(51, "Sünnet · Masal", "sunnet", "altin", "Sünnet olacak çocuğun", "", s => { s.Stil = "masal"; s.Galeri = false; s.Kapak = false; }),
            S(60, "Doğum günü · Parti", "dogumgunu", "altin", "Doğum günü sahibinin", "", s =>
            {
                s.Stil = "parti"; s.AileMetni = false; s.Galeri = false; s.Kapak = false; s.AzamiKisi = 4; s.UstBaslik = "Doğum Günü Partime Davetlisin!";
                s.KapanisMetni = "Seni partimde görmek beni çok mutlu edecek!";
            }),
            S(61, "Doğum günü · Masal", "dogumgunu", "altin", "Doğum günü sahibinin", "", s =>
            {
                s.Stil = "masal"; s.AileMetni = false; s.Galeri = false; s.Kapak = false; s.AzamiKisi = 4;
                s.KapanisMetni = "Seni de aramızda görmek isteriz!";
            }),
            S(62, "Doğum günü · Yetişkin", "dogumgunu", "altin", "Doğum günü sahibinin", "", s =>
            {
                s.Stil = "editoryal"; s.AileMetni = false; s.AzamiKisi = 2; s.UstBaslik = "Let's celebrate";
                s.KapanisMetni = "Görüşmek üzere!";
            }),
            S(17, "Düğün · Art Deco", "dugun", "gece", "Gelin", "Damat", s => { s.Stil = "deco"; s.Hediye = true; s.Album = true; }),
            S(18, "Düğün · Ege", "dugun", "altin", "Gelin", "Damat", s => { s.Stil = "ege"; s.Hediye = true; s.Album = true; }),
            S(19, "Düğün · Kış Masalı", "dugun", "altin", "Gelin", "Damat", s => { s.Stil = "kis"; s.Hediye = true; s.Album = true; }),
            S(22, "Nişan · Şampanya", "nisan", "gul", "Gelin adayı", "Damat adayı", s => { s.Stil = "sampanya"; s.UstBaslik = "Nişanlanıyoruz"; s.Galeri = false; }),
            S(23, "Nişan · Kâğıt Kesik", "nisan", "gul", "Gelin adayı", "Damat adayı", s => { s.Stil = "kagit"; s.UstBaslik = "Biz nişanlanıyoruz!"; s.Galeri = false; }),
            S(31, "Söz · Kurdele", "soz", "bordo", "Gelin adayı", "Damat adayı", s => { s.Stil = "kurdele"; s.UstBaslik = "Söz kesiyoruz"; s.Galeri = false; s.Album = false; }),
            S(32, "Söz · Çini", "soz", "altin", "Gelin adayı", "Damat adayı", s => { s.Stil = "cini"; s.UstBaslik = "Söz törenimize davetlisiniz"; s.Galeri = false; s.Album = false; }),
            S(42, "Kına · Al Duvak", "kina", "bordo", "Gelin", "Damat", s => s.Stil = "duvak"),
            S(43, "Kına · Kına Deseni", "kina", "bordo", "Gelin", "Damat", s => s.Stil = "kinadesen"),
            S(52, "Sünnet · Uzay", "sunnet", "gece", "Sünnet olacak çocuğun", "", s => { s.Stil = "uzay"; s.Galeri = false; s.Kapak = false; }),
            S(53, "Sünnet · Atlıkarınca", "sunnet", "altin", "Sünnet olacak çocuğun", "", s => { s.Stil = "karinca"; s.Galeri = false; s.Kapak = false; }),
            S(63, "Doğum günü · Neon", "dogumgunu", "gece", "Doğum günü sahibinin", "", s =>
            {
                s.Stil = "neon"; s.AileMetni = false; s.AzamiKisi = 2; s.KapanisMetni = "Görüşmek üzere!";
            }),
            S(64, "Doğum günü · Okyanus", "dogumgunu", "zeytin", "Doğum günü sahibinin", "", s =>
            {
                s.Stil = "okyanus"; s.AileMetni = false; s.Galeri = false; s.Kapak = false; s.AzamiKisi = 4;
            }),
            S(20, "Düğün · Plak", "dugun", "altin", "Gelin", "Damat", s => { s.Stil = "plak"; s.UstBaslik = "Hayatımızın şarkısı başlıyor"; s.Hediye = true; s.Album = true; }),
            S(21, "Düğün · Masal Kitabı", "dugun", "zeytin", "Gelin", "Damat", s => { s.Stil = "kitap"; s.UstBaslik = "Ve sonsuza dek mutlu yaşadılar"; s.Hediye = true; s.Album = true; }),
            S(24, "Nişan · Polaroid", "nisan", "gul", "Gelin adayı", "Damat adayı", s => { s.Stil = "polaroid"; s.UstBaslik = "Bu kareye sen de gir!"; s.Galeri = false; }),
            S(25, "Nişan · Vitray", "nisan", "altin", "Gelin adayı", "Damat adayı", s => { s.Stil = "vitray"; s.UstBaslik = "Nişanlanıyoruz"; s.Galeri = false; }),
            S(33, "Söz · Türk Kahvesi", "soz", "altin", "Gelin adayı", "Damat adayı", s => { s.Stil = "kahve"; s.UstBaslik = "Kahvemizi içmeye bekleriz"; s.Galeri = false; s.Album = false; }),
            S(34, "Söz · Ferman", "soz", "bordo", "Gelin adayı", "Damat adayı", s => { s.Stil = "ferman"; s.UstBaslik = "Söz merasimimize davetlisiniz"; s.Galeri = false; s.Album = false; }),
            S(44, "Kına · Bohça", "kina", "bordo", "Gelin", "Damat", s => s.Stil = "bohca"),
            S(45, "Kına · Kına Tepsisi", "kina", "bordo", "Gelin", "Damat", s => s.Stil = "tepsi"),
            S(54, "Sünnet · Şövalye Kalesi", "sunnet", "gece", "Sünnet olacak çocuğun", "", s => { s.Stil = "kale"; s.UstBaslik = "Cesur şövalyemizin sünnet düğünü"; s.Galeri = false; s.Kapak = false; }),
            S(55, "Sünnet · Dino", "sunnet", "zeytin", "Sünnet olacak çocuğun", "", s => { s.Stil = "dino"; s.UstBaslik = "Dino macerama davetlisin!"; s.Galeri = false; s.Kapak = false; }),
            S(65, "Doğum günü · Piksel Oyun", "dogumgunu", "gece", "Doğum günü sahibinin", "", s =>
            {
                s.Stil = "piksel"; s.AileMetni = false; s.Galeri = false; s.Kapak = false; s.AzamiKisi = 4;
            }),
            S(66, "Doğum günü · Hediye Kutusu", "dogumgunu", "gul", "Doğum günü sahibinin", "", s =>
            {
                s.Stil = "hediye"; s.AileMetni = false; s.AzamiKisi = 2; s.KapanisMetni = "Seni de aramızda görmek isteriz!";
            }),
            S(27, "Düğün · Antika Saat", "dugun", "altin", "Gelin", "Damat", s => { s.Stil = "saat"; s.UstBaslik = "Zaman bizim için duracak"; s.Hediye = true; s.Album = true; }),
            S(28, "Düğün · Dilek Feneri", "dugun", "gece", "Gelin", "Damat", s => { s.Stil = "fener"; s.UstBaslik = "Dileğimiz gerçek oluyor"; s.Hediye = true; s.Album = true; }),
            S(29, "Düğün · Tren Bileti", "dugun", "bordo", "Gelin", "Damat", s => { s.Stil = "bilet"; s.UstBaslik = "Aşk Ekspresi kalkışa hazır"; s.Hediye = true; s.Album = true; }),
            S(35, "Nişan · Origami", "nisan", "gul", "Gelin adayı", "Damat adayı", s => { s.Stil = "origami"; s.UstBaslik = "Bin turna katladık, dileğimiz kabul oldu"; s.Galeri = false; }),
            S(36, "Nişan · Kuş Kafesi", "nisan", "zeytin", "Gelin adayı", "Damat adayı", s => { s.Stil = "kafes"; s.UstBaslik = "İki muhabbet kuşu yuva kuruyor"; s.Galeri = false; }),
            S(37, "Nişan · Yıldız Haritası", "nisan", "gece", "Gelin adayı", "Damat adayı", s => { s.Stil = "yildiz"; s.UstBaslik = "Yıldızlar o gece bizim için dizildi"; s.Galeri = false; }),
            S(38, "Söz · Aşk Kilidi", "soz", "altin", "Gelin adayı", "Damat adayı", s => { s.Stil = "kilit"; s.UstBaslik = "Kalplerimizi kilitledik, anahtarı attık"; s.Galeri = false; s.Album = false; }),
            S(39, "Söz · İğne Oyası", "soz", "lavanta", "Gelin adayı", "Damat adayı", s => { s.Stil = "oya"; s.UstBaslik = "Annelerimizin oyasıyla, ilk adımımız"; s.Galeri = false; s.Album = false; }),
            S(46, "Kına · Gelin Aynası", "kina", "bordo", "Gelin", "Damat", s => { s.Stil = "ayna"; s.UstBaslik = "Aynada en güzel gelin"; }),
            S(47, "Kına · Nar", "kina", "bordo", "Gelin", "Damat", s => { s.Stil = "nar"; s.UstBaslik = "Bereketli, bol taneli bir ömre"; }),
            S(48, "Kına · Kandil", "kina", "bordo", "Gelin", "Damat", s => { s.Stil = "kandil"; s.UstBaslik = "Kandiller yandı, kına gecemiz başlıyor"; }),
            S(56, "Sünnet · Çizgi Roman", "sunnet", "gece", "Sünnet olacak çocuğun", "", s => { s.Stil = "cizgi"; s.UstBaslik = "Süper kahramanımızın büyük günü"; s.Galeri = false; s.Kapak = false; }),
            S(57, "Sünnet · Neşe Treni", "sunnet", "altin", "Sünnet olacak çocuğun", "", s => { s.Stil = "tren"; s.UstBaslik = "Neşe treni kalkıyor, sen de gel!"; s.Galeri = false; s.Kapak = false; }),
            S(67, "Doğum günü · Sihirbaz", "dogumgunu", "gece", "Doğum günü sahibinin", "", s =>
            {
                s.Stil = "sihir"; s.AileMetni = false; s.Galeri = false; s.Kapak = false; s.AzamiKisi = 4;
            }),
            S(68, "Doğum günü · Dondurma", "dogumgunu", "gul", "Doğum günü sahibinin", "", s =>
            {
                s.Stil = "dondurma"; s.AileMetni = false; s.AzamiKisi = 4; s.KapanisMetni = "Seni de aramızda görmek isteriz!";
            }),
            S(69, "Doğum günü · Gece Kahramanı", "dogumgunu", "gece", "Doğum günü sahibinin", "", s =>
            {
                s.Stil = "maske"; s.UstBaslik = "Kahraman partime davetlisin!"; s.AileMetni = false; s.Galeri = false; s.Kapak = false; s.AzamiKisi = 4;
                s.KapanisMetni = "Seni de aramızda görmek isteriz!";
            }),
            S(70, "Doğum günü · Uçan Kahraman", "dogumgunu", "gece", "Doğum günü sahibinin", "", s =>
            {
                s.Stil = "pelerin"; s.UstBaslik = "Uçan kahraman partisine davetlisin!"; s.AileMetni = false; s.Galeri = false; s.Kapak = false; s.AzamiKisi = 4;
                s.KapanisMetni = "Seni de aramızda görmek isteriz!";
            }),
            S(71, "Doğum günü · Yıldız Kızı", "dogumgunu", "gul", "Doğum günü sahibinin", "", s =>
            {
                s.Stil = "yildizkiz"; s.UstBaslik = "Yıldız Kızı partisine davetlisin!"; s.AileMetni = false; s.Galeri = false; s.Kapak = false; s.AzamiKisi = 4;
                s.KapanisMetni = "Seni de aramızda görmek isteriz!";
            }),
            S(72, "Doğum günü · Robot Kahraman", "dogumgunu", "zeytin", "Doğum günü sahibinin", "", s =>
            {
                s.Stil = "robot"; s.UstBaslik = "Robo-partime davetlisin!"; s.AileMetni = false; s.Galeri = false; s.Kapak = false; s.AzamiKisi = 4;
                s.KapanisMetni = "Seni de aramızda görmek isteriz!";
            }),
            S(58, "Sünnet · Gece Kahramanı", "sunnet", "gece", "Sünnet olacak çocuğun", "", s => { s.Stil = "maske"; s.UstBaslik = "Kahramanımızın sünnet düğünü"; s.Galeri = false; s.Kapak = false; }),
            S(59, "Sünnet · Uçan Kahraman", "sunnet", "gece", "Sünnet olacak çocuğun", "", s => { s.Stil = "pelerin"; s.UstBaslik = "Uçan kahramanımızın sünnet düğünü"; s.Galeri = false; s.Kapak = false; }),
            S(49, "Sünnet · Robot Kahraman", "sunnet", "zeytin", "Sünnet olacak çocuğun", "", s => { s.Stil = "robot"; s.UstBaslik = "Robot kahramanımızın sünnet düğünü"; s.Galeri = false; s.Kapak = false; }),
            S(80, "Bebek · Cinsiyet Partisi", "bebek", "gul", "Anne ve babanın", "", s =>
            {
                s.Stil = "cinsiyet"; s.UstBaslik = "Kız mı, erkek mi? Birlikte öğreniyoruz!"; s.Kapak = false; s.AzamiKisi = 4; s.AileMetni = false; s.KapanisMetni = "Sizi de aramızda görmek isteriz!";
            }),
            S(81, "Bebek · Leylek (Baby Shower)", "bebek", "gece", "Bebeğin", "", s =>
            {
                s.Stil = "leylek"; s.UstBaslik = "Leylek yolda, minik misafirimiz geliyor!"; s.Kapak = false; s.AzamiKisi = 3; s.Hediye = true; s.KapanisMetni = "Sizi de aramızda görmek isteriz!";
            }),
            S(82, "Bebek · Diş Buğdayı", "bebek", "altin", "Bebeğin", "", s =>
            {
                s.Stil = "dis"; s.UstBaslik = "İlk dişimi birlikte kutlayalım!"; s.Kapak = false; s.AzamiKisi = 4; s.KapanisMetni = "Sizi de aramızda görmek isteriz!";
            }),
            S(83, "Bebek · Mevlit", "bebek", "zeytin", "Bebeğin", "", s =>
            {
                s.Stil = "mevlit"; s.UstBaslik = "Bebeğimizin mevlidine davetlisiniz"; s.Kapak = false; s.AzamiKisi = 4; s.KapanisMetni = "Sizi de aramızda görmek isteriz!";
            }),
            S(84, "Bebek · Beşik (Hoş Geldin Bebek)", "bebek", "lavanta", "Bebeğin", "", s =>
            {
                s.Stil = "besik"; s.UstBaslik = "Hoş geldin minik yıldızımız"; s.Kapak = false; s.AzamiKisi = 3; s.Hediye = true; s.KapanisMetni = "Sizi de aramızda görmek isteriz!";
            }),
            S(90, "Mezuniyet · Kep Atma", "mezuniyet", "gece", "Mezunun", "", s =>
            {
                s.Stil = "kep"; s.UstBaslik = "Mezun oldum, kutlamaya davetlisin!"; s.Kapak = false; s.AzamiKisi = 3; s.AileMetni = false; s.KapanisMetni = "Seni de aramızda görmek isterim!";
            }),
            S(91, "Mezuniyet · Diploma", "mezuniyet", "bordo", "Mezunun", "", s =>
            {
                s.Stil = "diploma"; s.UstBaslik = "Diplomamı alıyorum, bu gurur hepimizin!"; s.Kapak = false; s.AzamiKisi = 3; s.KapanisMetni = "Seni de aramızda görmek isterim!";
            }),
            S(92, "Mezuniyet · Kara Tahta (Okul)", "mezuniyet", "zeytin", "Mezunun", "", s =>
            {
                s.Stil = "tahta"; s.UstBaslik = "Okulu bitirdim, kutlamaya bekliyorum!"; s.Kapak = false; s.AzamiKisi = 3; s.KapanisMetni = "Seni de aramızda görmek isterim!";
            }),
            S(93, "Mezuniyet · Okul Yıllığı (Lise)", "mezuniyet", "altin", "Mezunun", "", s =>
            {
                s.Stil = "yillik"; s.UstBaslik = "Bu sayfaya senin imzan da lazım!"; s.Kapak = false; s.AzamiKisi = 2; s.AileMetni = false; s.KapanisMetni = "Seni de aramızda görmek isterim!";
            }),
            S(94, "Mezuniyet · Altın Madalya", "mezuniyet", "bordo", "Mezunun", "", s =>
            {
                s.Stil = "madalya"; s.UstBaslik = "Dereceyle mezun oldum, gururumu paylaşın!"; s.Kapak = false; s.AzamiKisi = 3; s.KapanisMetni = "Seni de aramızda görmek isterim!";
            }),
            S(100, "Asker Uğurlama · Ay Yıldız", "asker", "bordo", "Askerin", "", s =>
            {
                s.Stil = "bayrak"; s.UstBaslik = "Askerimizi uğurluyoruz"; s.Kapak = false; s.AzamiKisi = 4; s.Galeri = false; s.KapanisMetni = "Dualarınızla yanımızda olmanızı isteriz.";
            }),
            S(101, "Asker Uğurlama · Künye", "asker", "gece", "Askerin", "", s =>
            {
                s.Stil = "kunye"; s.UstBaslik = "Vatan görevine uğurluyoruz"; s.Kapak = false; s.AzamiKisi = 4; s.Galeri = false; s.KapanisMetni = "Dualarınızla yanımızda olmanızı isteriz.";
            }),
            S(102, "Asker Uğurlama · Asker Mektubu", "asker", "altin", "Askerin", "", s =>
            {
                s.Stil = "askermektup"; s.UstBaslik = "Aslanımızı askere uğurluyoruz"; s.Kapak = false; s.AzamiKisi = 4; s.Galeri = false; s.KapanisMetni = "Dualarınızla yanımızda olmanızı isteriz.";
            }),
            S(103, "Asker Uğurlama · Kamuflaj", "asker", "zeytin", "Askerin", "", s =>
            {
                s.Stil = "kamuflaj"; s.UstBaslik = "Kahramanımızı vatan görevine uğurluyoruz"; s.Kapak = false; s.AzamiKisi = 4; s.Galeri = false; s.KapanisMetni = "Dualarınızla yanımızda olmanızı isteriz.";
            }),
            S(104, "Asker Uğurlama · Davul Zurna", "asker", "bordo", "Askerin", "", s =>
            {
                s.Stil = "davul"; s.UstBaslik = "Davul zurnayla askere uğurluyoruz"; s.Kapak = false; s.AzamiKisi = 5; s.Galeri = false; s.KapanisMetni = "Dualarınızla yanımızda olmanızı isteriz.";
            }),
            S(110, "Açılış · Kurdele Kesimi", "acilis", "altin", "İşletmenin", "", s =>
            {
                s.Stil = "makas"; s.UstBaslik = "Açılışımıza davetlisiniz"; s.Kapak = false; s.AzamiKisi = 2; s.AileMetni = false; s.Galeri = false; s.KapanisMetni = "Sizi aramızda görmekten mutluluk duyarız.";
            }),
            S(111, "Açılış · Neon Tabela", "acilis", "gece", "İşletmenin", "", s =>
            {
                s.Stil = "tabela"; s.UstBaslik = "Işıklarımızı yakıyoruz, açılışa bekleriz!"; s.Kapak = false; s.AzamiKisi = 2; s.AileMetni = false; s.Galeri = false; s.KapanisMetni = "Sizi aramızda görmekten mutluluk duyarız.";
            }),
            S(112, "Açılış · Kepenk (Dükkân)", "acilis", "altin", "İşletmenin", "", s =>
            {
                s.Stil = "kepenk"; s.UstBaslik = "Kepenklerimizi açıyoruz!"; s.Kapak = false; s.AzamiKisi = 2; s.AileMetni = false; s.Galeri = false; s.KapanisMetni = "Sizi aramızda görmekten mutluluk duyarız.";
            }),
            S(113, "Kurumsal · Gala Gecesi", "acilis", "gece", "Şirketin", "", s =>
            {
                s.Stil = "gala"; s.UstBaslik = "Gala gecemize davetlisiniz"; s.Kapak = false; s.AzamiKisi = 2; s.AileMetni = false; s.Galeri = false; s.KapanisMetni = "Sizi aramızda görmekten mutluluk duyarız.";
            }),
            S(114, "Kurumsal · Ürün Lansmanı", "acilis", "lavanta", "Şirketin", "", s =>
            {
                s.Stil = "lansman"; s.UstBaslik = "Lansmanımıza davetlisiniz"; s.Kapak = false; s.AzamiKisi = 2; s.AileMetni = false; s.Galeri = false; s.KapanisMetni = "Sizi aramızda görmekten mutluluk duyarız.";
            }),
            S(1, "Düğün · Klasik", "dugun", "altin", "Gelin", "Damat", s => s.Album = true),
            S(7, "Düğün · Kemer", "dugun", "gul", "Gelin", "Damat", s => { s.Stil = "kemer"; s.Hediye = true; s.Album = true; }),
            S(2, "Nişan", "nisan", "gul", "Gelin adayı", "Damat adayı", s => s.Galeri = false),
            S(3, "Kına gecesi", "kina", "bordo", "Gelin", "Damat", s => s.Program = false),
            S(4, "Söz", "soz", "lavanta", "Gelin adayı", "Damat adayı", s => { s.Galeri = false; s.Program = false; }),
            S(5, "Sünnet düğünü", "sunnet", "gece", "Sünnet olacak çocuğun", "", s => s.Galeri = false),
            S(6, "Doğum günü", "dogumgunu", "zeytin", "Doğum günü sahibinin", "", s =>
            {
                s.AileMetni = false; s.Program = false; s.Galeri = false; s.AzamiKisi = 3;
                s.KapanisMetni = "Seni de aramızda görmek isteriz!";
            })
        ];
    }
}

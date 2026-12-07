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
        }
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

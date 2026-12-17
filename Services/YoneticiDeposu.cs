using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace DavetiyeWeb.Services;

public enum GirisSonucu { Basarili, Hatali, Kilitli }

/// <summary>
/// Tek yönetici hesabı (App_Data/yonetici.json). Şifre PBKDF2-SHA256 ile saklanır.
/// Hesap yoksa ilk kurulum için App_Data/kurulum-kodu.txt dosyasına tek kullanımlık kod yazılır.
/// </summary>
public sealed class YoneticiDeposu
{
    private const int Yineleme = 600_000;
    private const int AzamiHata = 5;
    private static readonly TimeSpan KilitSuresi = TimeSpan.FromMinutes(15);
    public static readonly TimeSpan YenilemeSuresi = TimeSpan.FromMinutes(30);
    private static readonly TimeSpan YenilemeAraligi = TimeSpan.FromMinutes(1);

    private readonly VeriYollari _yollar;
    private readonly ILogger<YoneticiDeposu> _log;
    private readonly Lock _kilit = new();
    private readonly ConcurrentDictionary<string, HataKaydi> _hatalar = new();
    private Hesap? _hesap;
    private DateTime _sonYenilemeKodu;
    private int _yenilemeHata;

    public YoneticiDeposu(VeriYollari yollar, ILogger<YoneticiDeposu> log)
    {
        _yollar = yollar;
        _log = log;
        if (File.Exists(yollar.YoneticiDosyasi))
            _hesap = JsonSerializer.Deserialize<Hesap>(File.ReadAllText(yollar.YoneticiDosyasi), DavetiyeDeposu.JsonSecenekleri);
        if (_hesap is null) KurulumKoduHazirla();
    }

    public bool KurulduMu => _hesap is not null;
    public string KullaniciAdi => _hesap?.KullaniciAdi ?? "";
    /// <summary>Şifre değişince eski oturumları geçersiz kılmak için kullanılır.</summary>
    public string Damga => _hesap?.Damga ?? "";

    public string? KurulumYap(string kod, string kullaniciAdi, string sifre)
    {
        lock (_kilit)
        {
            if (_hesap is not null) return "Kurulum zaten yapılmış.";
            var beklenen = File.Exists(_yollar.KurulumKoduDosyasi) ? File.ReadAllText(_yollar.KurulumKoduDosyasi).Trim() : "";
            if (beklenen.Length == 0 || !EsitMi(beklenen, (kod ?? "").Trim())) return "Kurulum kodu hatalı.";
            var hata = SifreKontrol(sifre) ?? KullaniciKontrol(kullaniciAdi);
            if (hata is not null) return hata;
            Kaydet(YeniHesap(kullaniciAdi.Trim(), sifre));
            File.Delete(_yollar.KurulumKoduDosyasi);
            return null;
        }
    }

    public GirisSonucu Dogrula(string? kullaniciAdi, string? sifre, string ip)
    {
        var kayit = _hatalar.GetOrAdd(ip, _ => new HataKaydi());
        lock (kayit)
        {
            if (kayit.KilitBitis > DateTime.UtcNow) return GirisSonucu.Kilitli;
        }

        var hesap = _hesap;
        var dogru = hesap is not null
                    && string.Equals(hesap.KullaniciAdi, kullaniciAdi?.Trim(), StringComparison.OrdinalIgnoreCase)
                    && SifreDogruMu(hesap, sifre ?? "");

        lock (kayit)
        {
            if (dogru) { _hatalar.TryRemove(ip, out _); return GirisSonucu.Basarili; }
            if (DateTime.UtcNow - kayit.IlkHata > KilitSuresi) { kayit.Sayi = 0; kayit.IlkHata = DateTime.UtcNow; }
            kayit.Sayi++;
            if (kayit.Sayi >= AzamiHata)
            {
                kayit.KilitBitis = DateTime.UtcNow + KilitSuresi;
                _log.LogWarning("Yönetim paneli: {Ip} adresinden çok sayıda hatalı giriş, 15 dakika kilitlendi.", ip);
                return GirisSonucu.Kilitli;
            }
            return GirisSonucu.Hatali;
        }
    }

    public string? SifreDegistir(string mevcut, string yeni, string? yeniKullaniciAdi)
    {
        lock (_kilit)
        {
            if (_hesap is null || !SifreDogruMu(_hesap, mevcut ?? "")) return "Mevcut şifre hatalı.";
            var ad = string.IsNullOrWhiteSpace(yeniKullaniciAdi) ? _hesap.KullaniciAdi : yeniKullaniciAdi.Trim();
            var hata = SifreKontrol(yeni) ?? KullaniciKontrol(ad);
            if (hata is not null) return hata;
            Kaydet(YeniHesap(ad, yeni));
            return null;
        }
    }

    /// <summary>
    /// "Şifremi unuttum": sunucuda App_Data/sifre-yenileme-kodu.txt dosyasına tek kullanımlık, 30 dakika geçerli kod yazar.
    /// Kodu yalnızca sunucuya (Plesk / FTP) erişebilen kişi okuyabilir; ekranda veya e-postada gösterilmez.
    /// </summary>
    public void YenilemeKoduUret(string ip)
    {
        lock (_kilit)
        {
            if (_hesap is null) return;
            var yol = _yollar.SifreYenilemeDosyasi;
            // Art arda basılırsa mevcut geçerli kod bozulmasın
            if (DateTime.UtcNow - _sonYenilemeKodu < YenilemeAraligi && File.Exists(yol)) return;
            var kod = Convert.ToHexString(RandomNumberGenerator.GetBytes(6));
            var bitis = Gorunum.TurkiyeSaati() + YenilemeSuresi;
            File.WriteAllText(yol,
                $"{kod}\n\n" +
                "Yönetim paneli şifre yenileme kodu (tek kullanımlık).\n" +
                $"Kullanıcı adınız: {_hesap.KullaniciAdi}\n" +
                $"Geçerlilik: {bitis:dd.MM.yyyy HH:mm} (Türkiye saati) tarihine kadar.\n" +
                "Bu isteği siz yapmadıysanız dosyayı silmeniz yeterli; şifreniz değişmez.\n");
            _sonYenilemeKodu = DateTime.UtcNow;
            _yenilemeHata = 0;
            _log.LogWarning("Yönetim paneli: {Ip} adresinden şifre yenileme kodu istendi (App_Data/sifre-yenileme-kodu.txt).", ip);
        }
    }

    public string? SifreYenile(string? kod, string? yeniKullaniciAdi, string? sifre)
    {
        lock (_kilit)
        {
            if (_hesap is null) return "Önce kurulum yapılmalı.";
            var yol = _yollar.SifreYenilemeDosyasi;
            if (!File.Exists(yol)) return "Geçerli bir yenileme kodu yok. Önce \"Yenileme kodu oluştur\" düğmesine basın.";
            if (DateTime.UtcNow - File.GetLastWriteTimeUtc(yol) > YenilemeSuresi)
            {
                File.Delete(yol);
                return "Kodun süresi doldu. Yeni kod oluşturun.";
            }
            var beklenen = File.ReadLines(yol).FirstOrDefault()?.Trim() ?? "";
            if (beklenen.Length == 0 || !EsitMi(beklenen, (kod ?? "").Trim()))
            {
                if (++_yenilemeHata >= AzamiHata)
                {
                    File.Delete(yol);
                    _yenilemeHata = 0;
                    _log.LogWarning("Yönetim paneli: şifre yenileme kodu çok kez hatalı girildi, kod iptal edildi.");
                    return "Kod çok kez hatalı girildi ve iptal edildi. Yeni kod oluşturun.";
                }
                return "Yenileme kodu hatalı.";
            }
            var ad = string.IsNullOrWhiteSpace(yeniKullaniciAdi) ? _hesap.KullaniciAdi : yeniKullaniciAdi.Trim();
            var hata = SifreKontrol(sifre) ?? KullaniciKontrol(ad);
            if (hata is not null) return hata;
            Kaydet(YeniHesap(ad, sifre!)); // yeni damga: açık kalan tüm eski oturumlar kapanır
            File.Delete(yol);
            _yenilemeHata = 0;
            _hatalar.Clear();
            _log.LogWarning("Yönetim paneli: şifre, yenileme koduyla değiştirildi.");
            return null;
        }
    }

    public static string? SifreKontrol(string? sifre) =>
        string.IsNullOrEmpty(sifre) || sifre.Length < 10 ? "Şifre en az 10 karakter olmalı." :
        sifre.Length > 128 ? "Şifre en fazla 128 karakter olabilir." : null;

    private static string? KullaniciKontrol(string? ad) =>
        string.IsNullOrWhiteSpace(ad) || ad.Trim().Length is < 3 or > 40 ? "Kullanıcı adı 3–40 karakter olmalı." : null;

    private void KurulumKoduHazirla()
    {
        if (!File.Exists(_yollar.KurulumKoduDosyasi))
        {
            var kod = Convert.ToHexString(RandomNumberGenerator.GetBytes(8));
            File.WriteAllText(_yollar.KurulumKoduDosyasi, kod);
        }
        _log.LogWarning("Yönetici hesabı yok. /yonetim/kurulum sayfasında App_Data/kurulum-kodu.txt içindeki kodla hesap oluşturun.");
    }

    private void Kaydet(Hesap hesap)
    {
        var gecici = _yollar.YoneticiDosyasi + ".tmp";
        File.WriteAllText(gecici, JsonSerializer.Serialize(hesap, DavetiyeDeposu.JsonSecenekleri));
        File.Move(gecici, _yollar.YoneticiDosyasi, overwrite: true);
        _hesap = hesap;
    }

    private static Hesap YeniHesap(string kullaniciAdi, string sifre)
    {
        var tuz = RandomNumberGenerator.GetBytes(16);
        return new Hesap
        {
            KullaniciAdi = kullaniciAdi,
            Tuz = Convert.ToBase64String(tuz),
            Ozet = Convert.ToBase64String(Ozetle(sifre, tuz, Yineleme)),
            Yineleme = Yineleme,
            Damga = Guid.NewGuid().ToString("N")
        };
    }

    private static bool SifreDogruMu(Hesap h, string sifre)
    {
        var beklenen = Convert.FromBase64String(h.Ozet);
        var gelen = Ozetle(sifre, Convert.FromBase64String(h.Tuz), h.Yineleme);
        return CryptographicOperations.FixedTimeEquals(beklenen, gelen);
    }

    private static byte[] Ozetle(string sifre, byte[] tuz, int yineleme) =>
        Rfc2898DeriveBytes.Pbkdf2(Encoding.UTF8.GetBytes(sifre), tuz, yineleme, HashAlgorithmName.SHA256, 32);

    private static bool EsitMi(string a, string b) =>
        CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(a.ToUpperInvariant()), Encoding.UTF8.GetBytes(b.ToUpperInvariant()));

    private sealed class Hesap
    {
        public string KullaniciAdi { get; set; } = "";
        public string Tuz { get; set; } = "";
        public string Ozet { get; set; } = "";
        public int Yineleme { get; set; }
        public string Damga { get; set; } = "";
    }

    private sealed class HataKaydi
    {
        public int Sayi;
        public DateTime IlkHata = DateTime.UtcNow;
        public DateTime KilitBitis;
    }
}

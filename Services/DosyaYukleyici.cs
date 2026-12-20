using System.Text.RegularExpressions;

namespace DavetiyeWeb.Services;

/// <summary>
/// Fotoğraf ve müzik yükleme. Tür, dosya uzantısına değil içeriğin ilk baytlarına bakılarak belirlenir.
/// Görsel: PNG, JPEG, WebP (SVG kabul edilmez, içine betik gömülebilir). Müzik: MP3, M4A.
/// Dosyalar App_Data/yuklenen klasörüne rastgele adla yazılır.
/// </summary>
public sealed partial class DosyaYukleyici(VeriYollari yollar)
{
    public const long AzamiGorsel = 8 * 1024 * 1024;
    public const long AzamiMuzik = 12 * 1024 * 1024;
    public const long AzamiVideo = 40 * 1024 * 1024;
    public const string WebYolu = "/yuklenen/";

    /// <param name="musteri">Self-servis düzenleyiciden: ad "m" ile başlar; siparişe bağlanmayanlar 1 gün sonra silinir.</param>
    public Task<(string? Yol, string? Hata)> GorselKaydetAsync(IFormFile? dosya, bool musteri = false) =>
        KaydetAsync(dosya, AzamiGorsel, GorselTuru, "Fotoğraf en fazla 8 MB olabilir.", "Yalnızca JPG, PNG veya WebP fotoğraf yükleyebilirsiniz.", musteri ? MusteriOnEki : "");

    public Task<(string? Yol, string? Hata)> MuzikKaydetAsync(IFormFile? dosya) =>
        KaydetAsync(dosya, AzamiMuzik, MuzikTuru, "Müzik dosyası en fazla 12 MB olabilir.", "Yalnızca MP3 veya M4A müzik dosyası yükleyebilirsiniz.");

    public Task<(string? Yol, string? Hata)> VideoKaydetAsync(IFormFile? dosya) =>
        KaydetAsync(dosya, AzamiVideo, VideoTuru, "Video en fazla 40 MB olabilir.", "Yalnızca MP4 video yükleyebilirsiniz.");

    public const string MusteriOnEki = "m";

    private async Task<(string? Yol, string? Hata)> KaydetAsync(IFormFile? dosya, long azami, Func<byte[], string?> tur, string buyukHata, string turHata, string onEk = "")
    {
        if (dosya is null || dosya.Length == 0) return (null, "Dosya seçilmedi.");
        if (dosya.Length > azami) return (null, buyukHata);

        var bas = new byte[12];
        await using (var akis = dosya.OpenReadStream())
        {
            var okunan = await akis.ReadAtLeastAsync(bas, bas.Length, throwOnEndOfStream: false);
            if (okunan < bas.Length) return (null, "Dosya okunamadı.");
        }

        var uzanti = tur(bas);
        if (uzanti is null) return (null, turHata);

        var ad = onEk + Guid.NewGuid().ToString("N") + uzanti;
        await using (var cikis = File.Create(Path.Combine(yollar.YuklemeKlasoru, ad)))
        {
            await dosya.CopyToAsync(cikis);
        }
        return (WebYolu + ad, null);
    }

    /// <summary>Bu sınıfın yüklediği dosyanın diskteki yolu; geçersiz yolda null.</summary>
    public string? DiskYolu(string? webYolu)
    {
        if (string.IsNullOrEmpty(webYolu) || !webYolu.StartsWith(WebYolu, StringComparison.Ordinal)) return null;
        var ad = webYolu[WebYolu.Length..];
        return DosyaAdi().IsMatch(ad) ? Path.Combine(yollar.YuklemeKlasoru, ad) : null;
    }

    /// <summary>Yalnızca bu sınıfın yüklediği dosyaları siler.</summary>
    public void Sil(string? webYolu)
    {
        if (string.IsNullOrEmpty(webYolu) || !webYolu.StartsWith(WebYolu, StringComparison.Ordinal)) return;
        var ad = webYolu[WebYolu.Length..];
        if (!DosyaAdi().IsMatch(ad)) return;
        var yol = Path.Combine(yollar.YuklemeKlasoru, ad);
        if (File.Exists(yol)) File.Delete(yol);
    }

    private static string? GorselTuru(byte[] b)
    {
        if (b[0] == 0x89 && b[1] == 0x50 && b[2] == 0x4E && b[3] == 0x47) return ".png";
        if (b[0] == 0xFF && b[1] == 0xD8 && b[2] == 0xFF) return ".jpg";
        if (b[0] == 'R' && b[1] == 'I' && b[2] == 'F' && b[3] == 'F' && b[8] == 'W' && b[9] == 'E' && b[10] == 'B' && b[11] == 'P') return ".webp";
        return null;
    }

    private static string? MuzikTuru(byte[] b)
    {
        if (b[0] == 'I' && b[1] == 'D' && b[2] == '3') return ".mp3";
        if (b[0] == 0xFF && (b[1] & 0xE0) == 0xE0) return ".mp3";
        if (b[4] == 'f' && b[5] == 't' && b[6] == 'y' && b[7] == 'p') return ".m4a";
        return null;
    }

    // MP4: "ftyp" kutusu; M4A (ses) markası hariç
    private static string? VideoTuru(byte[] b)
    {
        if (b[4] != 'f' || b[5] != 't' || b[6] != 'y' || b[7] != 'p') return null;
        var marka = System.Text.Encoding.ASCII.GetString(b, 8, 4);
        return marka is "M4A " or "M4B " ? null : ".mp4";
    }

    [GeneratedRegex(@"^m?[0-9a-f]{32}\.(png|jpg|webp|mp3|m4a|mp4)$")]
    private static partial Regex DosyaAdi();
}

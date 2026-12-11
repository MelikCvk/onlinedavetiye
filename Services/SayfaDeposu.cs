using System.Text.Json;
using DavetiyeWeb.Models;

namespace DavetiyeWeb.Services;

/// <summary>Ek sayfalar (App_Data/sayfalar.json). İlk açılışta örnek Hakkımızda ve İletişim sayfaları taslak olarak gelir.</summary>
public sealed class SayfaDeposu
{
    private readonly string _dosya;
    private readonly Lock _kilit = new();
    private List<SiteSayfa> _liste;

    /// <summary>Sayfa adresi olarak kullanılamayacak kodlar.</summary>
    private static readonly HashSet<string> Ayrilmis = ["yonetim", "sayfa", "liste", "hata", "api", "demo", "muzik", "yuklenen", "kutuphane", "assets", "fonts", "img"];

    public SayfaDeposu(VeriYollari yollar, ILogger<SayfaDeposu> log)
    {
        _dosya = Path.Combine(yollar.Kok, "sayfalar.json");
        List<SiteSayfa>? okunan = null;
        if (File.Exists(_dosya))
        {
            try { okunan = JsonSerializer.Deserialize<List<SiteSayfa>>(File.ReadAllText(_dosya), DavetiyeDeposu.JsonSecenekleri); }
            catch (JsonException ex) { log.LogError(ex, "sayfalar.json okunamadı."); }
        }
        _liste = okunan ?? [.. Ornekler(), .. SeoSayfalari.Liste(), .. YasalSayfalar.Liste()];
        var surumDosyasi = Path.Combine(yollar.Kok, "sayfa-surumu.txt");
        var mevcut = File.Exists(surumDosyasi) && int.TryParse(File.ReadAllText(surumDosyasi).Trim(), out var v) ? v : 1;
        if (okunan is not null && mevcut < 2)
        {
            // Sürüm 2: Google için hazır davet türü sayfaları (kodu zaten kullanılanlar atlanır)
            var kodlar = _liste.Select(s => s.Kod).ToHashSet();
            _liste = [.. _liste, .. SeoSayfalari.Liste().Where(s => !kodlar.Contains(s.Kod))];
            okunan = null;
        }
        if (File.Exists(_dosya) && mevcut < 3)
        {
            // Sürüm 3: KVKK aydınlatma metni ve gizlilik/çerez politikası
            var kodlar = _liste.Select(s => s.Kod).ToHashSet();
            _liste = [.. _liste, .. YasalSayfalar.Liste().Where(s => !kodlar.Contains(s.Kod))];
            okunan = null;
        }
        if (File.Exists(_dosya) && mevcut < 4)
        {
            // Sürüm 4: bebek, mezuniyet, asker uğurlama ve açılış sayfaları (silinmiş eski sayfalar geri gelmez)
            var kodlar = _liste.Select(s => s.Kod).ToHashSet();
            _liste = [.. _liste, .. SeoSayfalari.Liste().Where(s => s.Sira >= 15 && !kodlar.Contains(s.Kod))];
            okunan = null;
        }
        if (okunan is null) Yaz();
        if (mevcut < Surum) File.WriteAllText(surumDosyasi, Surum.ToString());
    }

    public const int Surum = 4;

    public IReadOnlyList<SiteSayfa> Hepsi() => Volatile.Read(ref _liste).OrderBy(s => s.Sira).ThenBy(s => s.Baslik).ToList();
    public IReadOnlyList<SiteSayfa> Yayinda() => Hepsi().Where(s => s.Yayinda).ToList();
    public SiteSayfa? Bul(string? id) => Volatile.Read(ref _liste).FirstOrDefault(s => s.Id == id);
    public SiteSayfa? KodlaBul(string? kod) => Volatile.Read(ref _liste).FirstOrDefault(s => s.Kod == kod);

    /// <summary>Başlıktan benzersiz adres üretir: "Hakkımızda" → "hakkimizda", çakışırsa "-2".</summary>
    public string KodUret(string? istenen, string baslik, string? haricId)
    {
        var temel = Gorunum.KisaKod(string.IsNullOrWhiteSpace(istenen) ? baslik : istenen);
        if (string.IsNullOrEmpty(temel)) temel = "sayfa";
        if (Ayrilmis.Contains(temel)) temel += "-sayfasi";
        var kod = temel;
        for (var n = 2; Volatile.Read(ref _liste).Any(s => s.Kod == kod && s.Id != haricId); n++) kod = $"{temel}-{n}";
        return kod;
    }

    public void Kaydet(SiteSayfa s)
    {
        lock (_kilit)
        {
            s.Guncelleme = DateTime.UtcNow;
            if (s.Sira == 0) s.Sira = (_liste.Count == 0 ? 0 : _liste.Max(x => x.Sira)) + 1;
            Volatile.Write(ref _liste, _liste.Where(x => x.Id != s.Id).Append(s).ToList());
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

    public void Tasi(string id, int yon)
    {
        lock (_kilit)
        {
            var sirali = _liste.OrderBy(s => s.Sira).ThenBy(s => s.Baslik).ToList();
            var i = sirali.FindIndex(s => s.Id == id);
            var j = i + yon;
            if (i < 0 || j < 0 || j >= sirali.Count) return;
            (sirali[i], sirali[j]) = (sirali[j], sirali[i]);
            for (var k = 0; k < sirali.Count; k++) sirali[k].Sira = k + 1;
            Volatile.Write(ref _liste, sirali);
            Yaz();
        }
    }

    private void Yaz()
    {
        File.WriteAllText(_dosya + ".tmp", JsonSerializer.Serialize(_liste, DavetiyeDeposu.JsonSecenekleri));
        File.Move(_dosya + ".tmp", _dosya, overwrite: true);
    }

    private static List<SiteSayfa> Ornekler() =>
    [
        new()
        {
            Sira = 1, Baslik = "Hakkımızda", Kod = "hakkimizda", UstBaslik = "Biz kimiz", Yayinda = false, UstMenude = true,
            Ozet = "Özel günlerinizi dijitalde de unutulmaz kılan online davetiye stüdyosu.",
            Icerik = "Online Davetiye, ÇevikPos'un özel günler için hazırladığı müzikli ve animasyonlu davetiye hizmetidir.\n\n## Neden biz?\n- Her davet türü için imza tasarımlar\n- Aynı gün teslim\n- Katılım takibi ve anı albümü dahil\n\nSorularınız için bize her zaman **WhatsApp'tan** ulaşabilirsiniz."
        },
        new()
        {
            Sira = 2, Baslik = "İletişim", Kod = "iletisim", UstBaslik = "Bize ulaşın", Yayinda = false, UstMenude = true, IletisimKutusu = true,
            Ozet = "Davetiyeniz için bilgi almak ya da sipariş vermek için bize yazın.",
            Icerik = "Davetiyeniz için tasarımı seçin, bize yazın; bilgilerinizi aldıktan sonra davetiyenizi aynı gün hazırlayalım."
        }
    ];
}

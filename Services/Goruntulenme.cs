using System.Collections.Concurrent;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace DavetiyeWeb.Services;

/// <summary>
/// Davetiyelerin kaç kez açıldığını sayar (App_Data/goruntulenme.json).
/// Aynı cihazdan 12 saat içindeki tekrar açılışlar, botlar ve link önizlemeleri sayılmaz.
/// Sayılar bellekte tutulur, en geç 30 saniyede bir ve uygulama kapanırken diske yazılır.
/// </summary>
public sealed partial class GoruntulenmeSayaci : IDisposable
{
    private readonly string _dosya;
    private readonly ILogger<GoruntulenmeSayaci> _log;
    private readonly ConcurrentDictionary<string, int> _sayilar;
    private readonly Lock _yazmaKilidi = new();
    private readonly Timer _zamanlayici;
    private int _degisti;

    public GoruntulenmeSayaci(VeriYollari yollar, IHostApplicationLifetime omur, ILogger<GoruntulenmeSayaci> log)
    {
        _log = log;
        _dosya = Path.Combine(yollar.Kok, "goruntulenme.json");
        Dictionary<string, int>? okunan = null;
        if (File.Exists(_dosya))
        {
            try { okunan = JsonSerializer.Deserialize<Dictionary<string, int>>(File.ReadAllText(_dosya)); }
            catch (Exception ex) { log.LogError(ex, "goruntulenme.json okunamadı; sayım sıfırdan başlıyor."); }
        }
        _sayilar = new ConcurrentDictionary<string, int>(okunan ?? []);
        _zamanlayici = new Timer(_ => Kaydet(), null, TimeSpan.FromSeconds(30), TimeSpan.FromSeconds(30));
        omur.ApplicationStopping.Register(Kaydet);
    }

    public int Sayi(string davetiyeId) => _sayilar.TryGetValue(davetiyeId, out var s) ? s : 0;

    /// <summary>Gerçek bir ziyaretse sayar. Davetiye sayfasının GET isteğinde çağrılır.</summary>
    public void Say(HttpContext http, string davetiyeId)
    {
        var r = http.Request;
        if (!HttpMethods.IsGet(r.Method)) return;
        if (r.Headers["Sec-Purpose"].ToString().Contains("prefetch", StringComparison.OrdinalIgnoreCase)
            || r.Headers["Purpose"].ToString().Contains("prefetch", StringComparison.OrdinalIgnoreCase)) return;
        var ua = r.Headers.UserAgent.ToString();
        if (ua.Length < 10 || Bot().IsMatch(ua)) return;

        var cerez = "g_" + davetiyeId[..Math.Min(12, davetiyeId.Length)];
        if (r.Cookies.ContainsKey(cerez)) return;
        http.Response.Cookies.Append(cerez, "1", new CookieOptions
        {
            HttpOnly = true, SameSite = SameSiteMode.Lax, Secure = r.IsHttps, IsEssential = true,
            Path = "/", MaxAge = TimeSpan.FromHours(12)
        });
        _sayilar.AddOrUpdate(davetiyeId, 1, (_, v) => v + 1);
        Interlocked.Exchange(ref _degisti, 1);
    }

    private void Kaydet()
    {
        if (Interlocked.Exchange(ref _degisti, 0) == 0) return;
        lock (_yazmaKilidi)
        {
            try
            {
                var gecici = _dosya + ".tmp";
                File.WriteAllText(gecici, JsonSerializer.Serialize(new SortedDictionary<string, int>(_sayilar)));
                File.Move(gecici, _dosya, overwrite: true);
            }
            catch (Exception ex)
            {
                Interlocked.Exchange(ref _degisti, 1);
                _log.LogError(ex, "goruntulenme.json yazılamadı.");
            }
        }
    }

    public void Dispose()
    {
        _zamanlayici.Dispose();
        Kaydet();
    }

    [GeneratedRegex(@"bot|crawl|spider|slurp|facebookexternalhit|facebot|whatsapp|telegram|preview|embedly|discord|skype|vkshare|pinterest|headless|lighthouse|pagespeed|curl|wget|python|go-http|java/|okhttp|axios|node-fetch|httpclient|monitor|uptime|scan", RegexOptions.IgnoreCase)]
    private static partial Regex Bot();
}

namespace DavetiyeWeb.Services;

/// <summary>
/// IIS, bir süre istek gelmeyen uygulamayı uykuya alır; ardından gelen ilk ziyaretçi uygulamanın
/// yeniden başlamasını bekler (ölçülen: 2-4 sn). Bu servis ÇevikPos sitelerine birkaç dakikada bir
/// hafif bir istek atarak hepsini, kendisi dahil, uyanık tutar. Siteler birbirini uyandırdığı için
/// biri yeniden başlasa bile diğerleri onu kısa sürede ısıtır.
/// Yalnızca yayında (Production) çalışır; "SicakTutma:Kapali" = true ile kapatılabilir.
/// </summary>
public sealed class SicakTutma(IConfiguration ayar, IHostEnvironment ortam, ILogger<SicakTutma> log) : BackgroundService
{
    public static readonly string[] Adresler =
    [
        "https://cevikpos.com/",
        "https://onlinedavetiye.cevikpos.com/",
        "https://qrmenu.cevikpos.com/",
        "https://iadego.cevikpos.com/",
    ];

    // IIS'in varsayılan boşta bekleme süresi 20 dk, bazı Plesk kurulumlarında 5 dk; 4 dk ikisinin de altında
    private static readonly TimeSpan Aralik = TimeSpan.FromMinutes(4);

    protected override async Task ExecuteAsync(CancellationToken iptal)
    {
        if (!ortam.IsProduction() || ayar.GetValue("SicakTutma:Kapali", false)) return;

        using var istemci = new HttpClient { Timeout = TimeSpan.FromSeconds(60) };
        istemci.DefaultRequestHeaders.UserAgent.ParseAdd("CevikPos-SicakTutma/1.0");

        try
        {
            // Uygulamanın kendi açılışı bitsin
            await Task.Delay(TimeSpan.FromSeconds(30), iptal);
            using var zamanlayici = new PeriodicTimer(Aralik);
            do
            {
                foreach (var adres in Adresler)
                {
                    try
                    {
                        using var yanit = await istemci.GetAsync(adres, HttpCompletionOption.ResponseHeadersRead, iptal);
                    }
                    catch (Exception ex) when (ex is not OperationCanceledException || !iptal.IsCancellationRequested)
                    {
                        log.LogDebug(ex, "Sıcak tutma isteği başarısız: {Adres}", adres);
                    }
                }
            } while (await zamanlayici.WaitForNextTickAsync(iptal));
        }
        catch (OperationCanceledException) when (iptal.IsCancellationRequested)
        {
            // Uygulama kapanıyor
        }
    }
}

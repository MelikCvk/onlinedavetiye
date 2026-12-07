namespace DavetiyeWeb.Services;

/// <summary>
/// Saatte bir süresi dolan davetiyeleri pasife alıp verilerini siler.
/// IIS uygulamayı boşta durdurabilir; bu yüzden panel açılışında da aynı temizlik çalışır,
/// misafir sayfası da süre dolunca hemen kapanır (temizliği beklemez).
/// </summary>
public sealed class Temizlik(DavetiyeDeposu depo, ILogger<Temizlik> log) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken iptal)
    {
        using var zamanlayici = new PeriodicTimer(TimeSpan.FromHours(1));
        do
        {
            try { depo.SuresiDolanlariTemizle(); }
            catch (Exception ex) { log.LogError(ex, "Süresi dolan davetiyeler temizlenemedi."); }
        } while (await zamanlayici.WaitForNextTickAsync(iptal));
    }
}

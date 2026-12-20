using KampusKayipEsya.Web.Services;

namespace KampusKayipEsya.Web.BackgroundJobs;

// Açılışta ve sonra belirli aralıkla (varsayılan 6 saat) eski ilanları arşivler.
public class ArchiveWorker(IServiceScopeFactory scopes, ArchiveOptions options, ILogger<ArchiveWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var zamanlayici = new PeriodicTimer(TimeSpan.FromHours(options.IntervalHours));
        do
        {
            try
            {
                // DbContext scoped, işçi singleton; her turda yeni kapsam.
                using var kapsam = scopes.CreateScope();
                var arsiv = kapsam.ServiceProvider.GetRequiredService<IArchiveService>();
                var sayi = await arsiv.ArchiveOldItemsAsync(options.Days, stoppingToken);
                logger.LogInformation("{Count} ilan arşivlendi", sayi);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return; // tur sürerken uygulama kapandı
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Arşivleme hatası");
            }
        } while (await SonrakiTurAsync(zamanlayici, stoppingToken));
    }

    // Kapanışta beklemeyi bırakır; iptal hata olarak günlüğe düşmez.
    private static async Task<bool> SonrakiTurAsync(PeriodicTimer zamanlayici, CancellationToken stoppingToken)
    {
        try
        {
            return await zamanlayici.WaitForNextTickAsync(stoppingToken);
        }
        catch (OperationCanceledException)
        {
            return false;
        }
    }
}

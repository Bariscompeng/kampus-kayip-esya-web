using KampusKayipEsya.Web.Services;

namespace KampusKayipEsya.Web.BackgroundJobs;

// Kuyruktaki e-postaları sırayla gönderir. Bir e-postanın hatası diğerlerini durdurmaz.
public class EmailWorker(IEmailQueue queue, IEmailSender sender, ILogger<EmailWorker> logger) : BackgroundService
{
    private const int DenemeSayisi = 3;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var posta in queue.ReadAllAsync(stoppingToken))
            await GonderAsync(posta, stoppingToken);
    }

    private async Task GonderAsync(EmailMessage posta, CancellationToken cancellationToken)
    {
        for (var deneme = 1; deneme <= DenemeSayisi; deneme++)
        {
            try
            {
                await sender.SendAsync(posta, cancellationToken);
                logger.LogInformation("E-posta gönderildi: {Konu}", posta.Subject);
                return;
            }
            catch (Exception ex) when (!cancellationToken.IsCancellationRequested)
            {
                // Alıcı adresi kişisel veri; günlüğe yazılmaz.
                logger.LogWarning("E-posta gönderilemedi ({Deneme}/{Toplam}): {Konu} · {Hata}", deneme, DenemeSayisi, posta.Subject, ex.Message);
                if (deneme < DenemeSayisi) await Task.Delay(TimeSpan.FromSeconds(2 * deneme), cancellationToken);
            }
        }
    }
}

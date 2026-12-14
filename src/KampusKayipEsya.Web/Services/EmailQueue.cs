using System.Threading.Channels;

namespace KampusKayipEsya.Web.Services;

// E-posta istek içinde gönderilmez: kuyruğa yazılır, EmailWorker gönderir. Yavaş SMTP kullanıcıyı bekletmez.
public interface IEmailQueue
{
    bool TryEnqueue(EmailMessage message);

    IAsyncEnumerable<EmailMessage> ReadAllAsync(CancellationToken cancellationToken);
}

public class EmailQueue : IEmailQueue
{
    public const int Kapasite = 500;

    // Kuyruk doluysa TryWrite false döner; istek beklemez, bildirim site içinde zaten durur.
    private readonly Channel<EmailMessage> kanal = Channel.CreateBounded<EmailMessage>(
        new BoundedChannelOptions(Kapasite) { SingleReader = true, FullMode = BoundedChannelFullMode.Wait });

    public bool TryEnqueue(EmailMessage message) => kanal.Writer.TryWrite(message);

    public IAsyncEnumerable<EmailMessage> ReadAllAsync(CancellationToken cancellationToken) => kanal.Reader.ReadAllAsync(cancellationToken);
}

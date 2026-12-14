namespace KampusKayipEsya.Web.Services;

public record EmailMessage(string To, string ToName, string Subject, string TextBody, string HtmlBody);

public interface IEmailSender
{
    Task SendAsync(EmailMessage message, CancellationToken cancellationToken = default);
}

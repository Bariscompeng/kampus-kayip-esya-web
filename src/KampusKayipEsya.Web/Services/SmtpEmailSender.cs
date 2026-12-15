using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace KampusKayipEsya.Web.Services;

public class SmtpEmailSender(EmailOptions options) : IEmailSender
{
    public async Task SendAsync(EmailMessage message, CancellationToken cancellationToken = default)
    {
        var posta = new MimeMessage { Subject = message.Subject };
        posta.From.Add(new MailboxAddress(options.FromName, options.FromAddress));
        posta.To.Add(new MailboxAddress(message.ToName, string.IsNullOrWhiteSpace(options.RedirectAllTo) ? message.To : options.RedirectAllTo));
        posta.Body = new BodyBuilder { TextBody = message.TextBody, HtmlBody = message.HtmlBody }.ToMessageBody();

        using var istemci = new SmtpClient { Timeout = 15_000 };
        // Kullanıcı adı/şifre gidecekse TLS zorunlu; yerel test sunucusunda (smtp4dev) kimlik doğrulama yok.
        var sifreli = !string.IsNullOrEmpty(options.UserName);
        var guvenlik = options.Port == 465 ? SecureSocketOptions.SslOnConnect
            : sifreli ? SecureSocketOptions.StartTls
            : options.Host == "localhost" ? SecureSocketOptions.None
            : SecureSocketOptions.StartTlsWhenAvailable;

        await istemci.ConnectAsync(options.Host, options.Port, guvenlik, cancellationToken);
        if (sifreli) await istemci.AuthenticateAsync(options.UserName!, options.Password ?? string.Empty, cancellationToken);
        await istemci.SendAsync(posta, cancellationToken);
        await istemci.DisconnectAsync(true, cancellationToken);
    }
}

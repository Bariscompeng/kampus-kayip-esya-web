namespace KampusKayipEsya.Web.Services;

public class EmailOptions
{
    // Boşsa e-posta kapalıdır. UserName ve Password yalnızca user-secrets'ta; depoya girmez.
    public string Host { get; set; } = string.Empty;
    public int Port { get; set; } = 587;
    public string? UserName { get; set; }
    public string? Password { get; set; }

    public string FromAddress { get; set; } = string.Empty;
    public string FromName { get; set; } = "Kampüs Kayıp Eşya";

    // E-postadaki bağlantılar için sitenin adresi; arka planda istek (Request.Host) yoktur.
    public string BaseUrl { get; set; } = "http://localhost:5227";

    // Doluysa bütün e-postalar bu adrese gider: gerçek SMTP'yle denerken demo adreslerine posta çıkmaz.
    public string? RedirectAllTo { get; set; }

    public bool Enabled => Host.Length > 0;
}

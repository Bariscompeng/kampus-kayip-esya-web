using System.Net;
using KampusKayipEsya.Web.Models.Enums;

namespace KampusKayipEsya.Web.Services;

public static class EmailTemplates
{
    // Yalnızca önemli olaylar e-posta olur; diğer bildirimler site içinde kalır.
    private static readonly Dictionary<NotificationType, (string Konu, string Buton)> Turler = new()
    {
        [NotificationType.ClaimApproved] = ("Talebin onaylandı", "Taleplerime git"),
        [NotificationType.MatchFound] = ("İlanına benzeyen bir ilan var", "İlana bak"),
        [NotificationType.ItemArchived] = ("İlanın arşivlendi", "İlanı gör")
    };

    public static bool GonderilirMi(NotificationType tur) => Turler.ContainsKey(tur);

    public static EmailMessage Olustur(NotificationType tur, string adres, string ad, string icerik, string? yol, string siteAdresi)
    {
        var (konu, buton) = Turler[tur];
        var baglanti = siteAdresi.TrimEnd('/') + (yol ?? "/bildirimler");

        var metin = $"Merhaba {ad},\n\n{icerik}\n\n{buton}: {baglanti}\n\nKampüs Kayıp Eşya\nBu e-posta otomatik gönderildi; lütfen yanıtlama.";

        // Ad ve içerik (ilan başlığı) kullanıcıdan gelir; HTML olarak yorumlanmasın.
        var html = $"""
            <!DOCTYPE html>
            <html lang="tr">
            <body style="margin:0;padding:24px;background:#f4f3f1;font-family:'Segoe UI',Arial,sans-serif;color:#1c1a18">
              <div style="max-width:520px;margin:0 auto;background:#ffffff;border:1px solid #e2dfdb;border-radius:10px;padding:24px">
                <p style="margin:0 0 16px;font-weight:700;color:#b84a0c">Kampüs Kayıp Eşya</p>
                <h1 style="margin:0 0 12px;font-size:20px">{WebUtility.HtmlEncode(konu)}</h1>
                <p style="margin:0 0 8px">Merhaba {WebUtility.HtmlEncode(ad)},</p>
                <p style="margin:0 0 20px;line-height:1.5">{WebUtility.HtmlEncode(icerik)}</p>
                <a href="{WebUtility.HtmlEncode(baglanti)}" style="display:inline-block;padding:10px 18px;background:#ff7a2f;color:#141414;border-radius:6px;font-weight:600;text-decoration:none">{WebUtility.HtmlEncode(buton)}</a>
                <p style="margin:24px 0 0;font-size:12px;color:#5b5752">Bu e-posta otomatik gönderildi; lütfen yanıtlama.</p>
              </div>
            </body>
            </html>
            """;

        return new EmailMessage(adres, ad, $"{konu} · Kampüs Kayıp Eşya", metin, html);
    }
}

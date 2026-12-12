namespace KampusKayipEsya.Web.Models.Enums;

public enum ReportReason
{
    InappropriateContent = 0,
    FakeListing = 1,
    Spam = 2,
    Other = 3
}

public enum ReportStatus
{
    Pending = 0,
    Accepted = 1,   // ilan kaldırıldı
    Dismissed = 2   // şikâyet reddedildi, ilan yayında kaldı
}

public static class ReportEnumExtensions
{
    public static string ToTurkish(this ReportReason reason) => reason switch
    {
        ReportReason.InappropriateContent => "Uygunsuz içerik",
        ReportReason.FakeListing => "Sahte ilan",
        ReportReason.Spam => "Spam",
        ReportReason.Other => "Diğer",
        _ => reason.ToString()
    };

    public static string ToTurkish(this ReportStatus status) => status switch
    {
        ReportStatus.Pending => "İnceleniyor",
        ReportStatus.Accepted => "İlan kaldırıldı",
        ReportStatus.Dismissed => "Şikâyet reddedildi",
        _ => status.ToString()
    };
}

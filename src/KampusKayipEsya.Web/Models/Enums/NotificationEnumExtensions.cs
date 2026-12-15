using System.Globalization;

namespace KampusKayipEsya.Web.Models.Enums;

public static class NotificationEnumExtensions
{
    public static string Icon(this NotificationType type) => type switch
    {
        NotificationType.ItemApproved => "bi-check-circle",
        NotificationType.ItemRejected => "bi-x-circle",
        NotificationType.ClaimReceived => "bi-inbox",
        NotificationType.ClaimApproved => "bi-patch-check",
        NotificationType.ClaimRejected => "bi-x-octagon",
        NotificationType.MessageReceived => "bi-chat-dots",
        NotificationType.ItemDelivered => "bi-box-seam",
        NotificationType.ItemAtOffice => "bi-building",
        NotificationType.MatchFound => "bi-intersect",
        NotificationType.ReportReviewed => "bi-flag",
        NotificationType.ItemArchived => "bi-archive",
        _ => "bi-bell"
    };

    public static string RelativeTime(DateTime utc)
    {
        var fark = DateTime.UtcNow - DateTime.SpecifyKind(utc, DateTimeKind.Utc);
        return fark.TotalMinutes switch
        {
            < 1 => "şimdi",
            < 60 => $"{(int)fark.TotalMinutes} dk önce",
            < 60 * 24 => $"{(int)fark.TotalHours} sa önce",
            _ => DateTime.SpecifyKind(utc, DateTimeKind.Utc).ToLocalTime().ToString("d MMM HH:mm", new CultureInfo("tr-TR"))
        };
    }
}

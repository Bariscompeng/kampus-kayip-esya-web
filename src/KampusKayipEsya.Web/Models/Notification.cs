using KampusKayipEsya.Web.Models.Enums;

namespace KampusKayipEsya.Web.Models;

public class Notification
{
    public int Id { get; set; }

    public string UserId { get; set; } = string.Empty;
    public AppUser User { get; set; } = null!;

    public NotificationType Type { get; set; }
    public string Content { get; set; } = string.Empty;
    public string? LinkUrl { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ReadAt { get; set; }
}

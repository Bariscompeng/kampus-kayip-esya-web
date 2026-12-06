using System.ComponentModel.DataAnnotations;
using KampusKayipEsya.Web.Models;
using KampusKayipEsya.Web.Models.Enums;

namespace KampusKayipEsya.Web.Dtos;

public record NotificationDto(int Id, NotificationType Type, string Content, string? LinkUrl, DateTime CreatedAt, bool IsRead)
{
    public static NotificationDto From(Notification n) =>
        new(n.Id, n.Type, n.Content, n.LinkUrl, DateTime.SpecifyKind(n.CreatedAt, DateTimeKind.Utc), n.ReadAt is not null);
}

public record UnreadCountDto(int Count);

public class NotificationListRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Sayfa numarası en az 1 olmalıdır.")]
    public int Page { get; set; } = 1;

    [Range(1, 50, ErrorMessage = "Sayfa boyutu {1}–{2} arasında olmalıdır.")]
    public int PageSize { get; set; } = 20;
}

using KampusKayipEsya.Web.Dtos;
using KampusKayipEsya.Web.Models.Enums;

namespace KampusKayipEsya.Web.Services;

public interface INotificationService
{
    Task CreateAsync(string userId, NotificationType type, string content, string? linkUrl, CancellationToken cancellationToken = default);

    Task<PagedResponse<NotificationDto>> GetPageAsync(string userId, int page, int pageSize, CancellationToken cancellationToken = default);

    Task<int> CountUnreadAsync(string userId, CancellationToken cancellationToken = default);

    Task<NotificationDto?> MarkReadAsync(int id, string userId, CancellationToken cancellationToken = default);

    Task<int> MarkAllReadAsync(string userId, CancellationToken cancellationToken = default);
}

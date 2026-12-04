using KampusKayipEsya.Web.Dtos;
using KampusKayipEsya.Web.Models;
using KampusKayipEsya.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace KampusKayipEsya.Web.Controllers.Api;

[Route("api/notifications")]
[Tags("Notifications")]
public class NotificationsApiController(INotificationService notificationService) : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResponse<NotificationDto>>> List([FromQuery] NotificationListRequest request, CancellationToken cancellationToken) =>
        await notificationService.GetPageAsync(KullaniciId, request.Page, request.PageSize, cancellationToken);

    [HttpGet("unread-count")]
    public async Task<ActionResult<UnreadCountDto>> UnreadCount(CancellationToken cancellationToken) =>
        new UnreadCountDto(await notificationService.CountUnreadAsync(KullaniciId, cancellationToken));

    [HttpPost("{id:int}/read")]
    public async Task<ActionResult<NotificationDto>> MarkRead(int id, CancellationToken cancellationToken) =>
        await notificationService.MarkReadAsync(id, KullaniciId, cancellationToken) is { } bildirim
            ? bildirim
            : Problem(statusCode: StatusCodes.Status404NotFound, title: "Bildirim bulunamadı.");

    [HttpPost("read-all")]
    public async Task<IActionResult> MarkAllRead(CancellationToken cancellationToken)
    {
        await notificationService.MarkAllReadAsync(KullaniciId, cancellationToken);
        return NoContent();
    }

    private string KullaniciId => ItemViewer.From(User).UserId!;
}

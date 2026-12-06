using KampusKayipEsya.Web.Dtos;
using KampusKayipEsya.Web.Models;
using KampusKayipEsya.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace KampusKayipEsya.Web.ViewComponents;

public record NotificationBellModel(int UnreadCount, IReadOnlyList<NotificationDto> Recent);

public class NotificationBellViewComponent(INotificationService notificationService) : ViewComponent
{
    private const int ListeBoyutu = 6;

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var kullaniciId = ItemViewer.From(UserClaimsPrincipal).UserId;
        if (kullaniciId is null) return Content(string.Empty);

        var sayi = await notificationService.CountUnreadAsync(kullaniciId, HttpContext.RequestAborted);
        var son = await notificationService.GetPageAsync(kullaniciId, 1, ListeBoyutu, HttpContext.RequestAborted);
        return View(new NotificationBellModel(sayi, son.Items));
    }
}

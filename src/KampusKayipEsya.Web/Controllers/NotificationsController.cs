using KampusKayipEsya.Web.Models;
using KampusKayipEsya.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KampusKayipEsya.Web.Controllers;

[Authorize]
public class NotificationsController(INotificationService notificationService) : Controller
{
    private const int SayfaBoyutu = 20;

    [HttpGet("/bildirimler")]
    public async Task<IActionResult> Index(int page = 1) =>
        View(await notificationService.GetPageAsync(KullaniciId, Math.Max(1, page), SayfaBoyutu));

    [HttpGet("/bildirimler/{id:int}")]
    public async Task<IActionResult> Open(int id)
    {
        var bildirim = await notificationService.MarkReadAsync(id, KullaniciId);
        if (bildirim is null) return NotFound();

        return bildirim.LinkUrl is { } adres && Url.IsLocalUrl(adres)
            ? LocalRedirect(adres)
            : RedirectToAction(nameof(Index));
    }

    [HttpPost("/bildirimler/tumunu-okundu-yap")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkAllRead(string? returnUrl)
    {
        await notificationService.MarkAllReadAsync(KullaniciId);
        return returnUrl is not null && Url.IsLocalUrl(returnUrl) ? LocalRedirect(returnUrl) : RedirectToAction(nameof(Index));
    }

    private string KullaniciId => ItemViewer.From(User).UserId!;
}

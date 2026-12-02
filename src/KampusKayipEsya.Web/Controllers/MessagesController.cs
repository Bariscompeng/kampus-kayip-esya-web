using KampusKayipEsya.Web.Models;
using KampusKayipEsya.Web.Services;
using KampusKayipEsya.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KampusKayipEsya.Web.Controllers;

// Sohbet listesi (/mesajlar) ve sohbet ekranı (/claims/{id}/chat). Anlık gönderme/alma ChatHub üzerinden (6. hafta, Barış).
[Authorize]
public class MessagesController(IClaimService claimService, IMessageService messageService) : Controller
{
    private const int GecmisBoyutu = 50;

    [HttpGet("/mesajlar")]
    public Task<IActionResult> Index() => Sayfa(null);

    // Bildirimlerdeki LinkUrl biçimi (rehber 6. hafta): /claims/{id}/chat
    [HttpGet("/claims/{id:int}/chat")]
    public Task<IActionResult> Chat(int id) => Sayfa(id);

    private async Task<IActionResult> Sayfa(int? claimId)
    {
        var izleyen = ItemViewer.From(User);
        var kullaniciId = izleyen.UserId!;

        ActiveConversation? aktif = null;
        if (claimId is int id)
        {
            var talep = await claimService.GetConversationAsync(id, izleyen);
            if (talep is null) return NotFound();

            await messageService.MarkReadAsync(id, kullaniciId);
            aktif = new ActiveConversation(id, talep.ItemId, talep.Item.Title, MessagesViewModel.Counterpart(talep, kullaniciId),
                talep.Item.IsAtOffice, await messageService.GetHistoryAsync(id, null, GecmisBoyutu));
        }

        var talepler = await claimService.GetConversationsAsync(izleyen);
        var ozetler = await messageService.GetSummariesAsync(talepler.Select(c => c.Id).ToList(), kullaniciId);

        var sohbetler = talepler
            .Select(c =>
            {
                var ozet = ozetler.GetValueOrDefault(c.Id);
                return new ConversationListItem(c.Id, c.ItemId, c.Item.Title,
                    c.Item.Photos.OrderBy(p => p.Order).FirstOrDefault()?.Path, c.Item.Category.Icon,
                    MessagesViewModel.Counterpart(c, kullaniciId), ozet,
                    ozet?.LastSentAt ?? c.DecidedAt ?? c.CreatedAt);
            })
            .OrderByDescending(s => s.SortKey)
            .ToList();

        return View("Index", new MessagesViewModel(sohbetler, aktif, kullaniciId));
    }
}

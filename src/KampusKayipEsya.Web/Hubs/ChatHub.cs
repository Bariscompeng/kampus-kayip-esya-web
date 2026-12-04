using KampusKayipEsya.Web.Models;
using KampusKayipEsya.Web.Models.Enums;
using KampusKayipEsya.Web.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;

namespace KampusKayipEsya.Web.Hubs;

[Authorize(AuthenticationSchemes = "Identity.Application," + JwtBearerDefaults.AuthenticationScheme)]
public class ChatHub(IClaimService claimService, IMessageService messageService, INotificationService notificationService,
    UserManager<AppUser> userManager) : Hub
{
    public const string Adres = "/hubs/chat";
    public const string MesajOlayi = "ReceiveMessage";
    public const string BildirimOlayi = "Notify";
    private const int OnizlemeUzunlugu = 80;

    public static string Grup(int claimId) => $"talep-{claimId}";

    public async Task JoinClaim(int claimId)
    {
        await Sohbet(claimId);
        await Groups.AddToGroupAsync(Context.ConnectionId, Grup(claimId));
        await messageService.MarkReadAsync(claimId, KullaniciId);
    }

    public async Task SendMessage(int claimId, string text)
    {
        var metin = (text ?? string.Empty).Trim();
        if (metin.Length == 0) throw new HubException("Boş mesaj gönderilemez.");
        if (metin.Length > ChatMessage.MetinEnFazla) throw new HubException($"Mesaj en fazla {ChatMessage.MetinEnFazla} karakter olabilir.");

        var talep = await Sohbet(claimId);
        var mesaj = await messageService.SendAsync(claimId, KullaniciId, metin);
        await Clients.Group(Grup(claimId)).SendAsync(MesajOlayi, mesaj);

        var onizleme = metin.Length <= OnizlemeUzunlugu ? metin : metin[..OnizlemeUzunlugu] + "…";
        foreach (var alici in await Alicilar(talep))
            await notificationService.CreateAsync(alici, NotificationType.MessageReceived,
                $"{mesaj.SenderName}: {onizleme}", MessageService.SohbetAdresi(claimId));
    }

    public async Task MarkRead(int claimId)
    {
        await Sohbet(claimId);
        await messageService.MarkReadAsync(claimId, KullaniciId);
    }

    private string KullaniciId => Context.UserIdentifier!;

    private async Task<ItemClaim> Sohbet(int claimId) =>
        await claimService.GetConversationAsync(claimId, ItemViewer.From(Context.User!))
        ?? throw new HubException("Bu sohbet bulunamadı ya da sohbete erişiminiz yok.");

    private async Task<IReadOnlyList<string>> Alicilar(ItemClaim talep)
    {
        if (talep.ClaimantId != KullaniciId) return [talep.ClaimantId];
        if (!talep.Item.IsAtOffice) return [talep.Item.OwnerId];

        var gorevliler = await userManager.GetUsersInRoleAsync(Roles.Gorevli);
        return gorevliler.Select(u => u.Id).Where(id => id != KullaniciId).ToList();
    }
}

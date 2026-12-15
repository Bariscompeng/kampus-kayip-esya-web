using KampusKayipEsya.Web.Data;
using KampusKayipEsya.Web.Dtos;
using KampusKayipEsya.Web.Hubs;
using KampusKayipEsya.Web.Models;
using KampusKayipEsya.Web.Models.Enums;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace KampusKayipEsya.Web.Services;

public class NotificationService(AppDbContext context, IHubContext<ChatHub> hub, IEmailQueue emailQueue, EmailOptions emailOptions,
    ILogger<NotificationService> logger) : INotificationService
{
    public const int IcerikEnFazla = 300;

    public async Task CreateAsync(string userId, NotificationType type, string content, string? linkUrl, CancellationToken cancellationToken = default)
    {
        var icerik = content.Length <= IcerikEnFazla ? content : content[..(IcerikEnFazla - 1)] + "…";

        var bildirim = type == NotificationType.MessageReceived
            ? await context.Notifications.FirstOrDefaultAsync(n => n.UserId == userId && n.Type == type && n.LinkUrl == linkUrl && n.ReadAt == null, cancellationToken)
            : null;

        if (bildirim is null)
        {
            bildirim = new Notification { UserId = userId, Type = type, LinkUrl = linkUrl };
            context.Notifications.Add(bildirim);
        }
        bildirim.Content = icerik;
        bildirim.CreatedAt = DateTime.UtcNow;
        await context.SaveChangesAsync(cancellationToken);

        await hub.Clients.User(userId).SendAsync(ChatHub.BildirimOlayi, NotificationDto.From(bildirim), cancellationToken);
        await EpostaKuyrugaEkleAsync(bildirim, cancellationToken);
    }

    // Önemli olaylar (EmailTemplates) ayrıca e-posta olur; gönderimi EmailWorker yapar.
    private async Task EpostaKuyrugaEkleAsync(Notification bildirim, CancellationToken cancellationToken)
    {
        if (!emailOptions.Enabled || !EmailTemplates.GonderilirMi(bildirim.Type)) return;

        // Pasifleştirilen kullanıcıya (uzun süreli LockoutEnd) e-posta gitmez; kısa süreli giriş kilidi engel değil.
        var pasifSiniri = DateTimeOffset.UtcNow.AddDays(1);
        var alici = await context.Users
            .Where(u => u.Id == bildirim.UserId && u.Email != null && (u.LockoutEnd == null || u.LockoutEnd < pasifSiniri))
            .Select(u => new { u.Email, u.FullName })
            .FirstOrDefaultAsync(cancellationToken);
        if (alici is null) return;

        var posta = EmailTemplates.Olustur(bildirim.Type, alici.Email!, alici.FullName, bildirim.Content, bildirim.LinkUrl, emailOptions.BaseUrl);
        if (!emailQueue.TryEnqueue(posta))
            logger.LogWarning("E-posta kuyruğu dolu; {Tur} e-postası atlandı", bildirim.Type);
    }

    public async Task<PagedResponse<NotificationDto>> GetPageAsync(string userId, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = context.Notifications.AsNoTracking().Where(n => n.UserId == userId);
        var toplam = await query.CountAsync(cancellationToken);
        var satirlar = await query
            .OrderByDescending(n => n.CreatedAt).ThenByDescending(n => n.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResponse<NotificationDto>(satirlar.Select(NotificationDto.From).ToList(), page, pageSize, toplam);
    }

    public Task<int> CountUnreadAsync(string userId, CancellationToken cancellationToken = default) =>
        context.Notifications.CountAsync(n => n.UserId == userId && n.ReadAt == null, cancellationToken);

    public async Task<NotificationDto?> MarkReadAsync(int id, string userId, CancellationToken cancellationToken = default)
    {
        var bildirim = await context.Notifications.FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId, cancellationToken);
        if (bildirim is null) return null;

        bildirim.ReadAt ??= DateTime.UtcNow;
        await context.SaveChangesAsync(cancellationToken);
        return NotificationDto.From(bildirim);
    }

    public Task<int> MarkAllReadAsync(string userId, CancellationToken cancellationToken = default)
    {
        var simdi = DateTime.UtcNow;
        return context.Notifications
            .Where(n => n.UserId == userId && n.ReadAt == null)
            .ExecuteUpdateAsync(s => s.SetProperty(n => n.ReadAt, simdi), cancellationToken);
    }
}

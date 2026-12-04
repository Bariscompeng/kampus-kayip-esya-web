using KampusKayipEsya.Web.Data;
using KampusKayipEsya.Web.Dtos;
using KampusKayipEsya.Web.Models;
using KampusKayipEsya.Web.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace KampusKayipEsya.Web.Services;

public class MessageService(AppDbContext context) : IMessageService
{
    public const string BuroAdi = "Kayıp Eşya Bürosu";
    public const int GecmisEnFazla = 100;

    public async Task<IReadOnlyList<MessageDto>> GetHistoryAsync(int claimId, DateTime? before, int take, CancellationToken cancellationToken = default)
    {
        var query = context.Messages.AsNoTracking().Where(m => m.ClaimId == claimId);
        if (before is DateTime once) query = query.Where(m => m.SentAt < once);

        var satirlar = await query
            .OrderByDescending(m => m.SentAt).ThenByDescending(m => m.Id)
            .Take(Math.Clamp(take, 1, GecmisEnFazla))
            .Select(m => new MesajSatiri(m.Id, m.ClaimId, m.SenderId, m.Sender.FullName, m.Text, m.SentAt,
                m.Claim.Item.IsAtOffice && m.SenderId != m.Claim.ClaimantId))
            .ToListAsync(cancellationToken);

        satirlar.Reverse();
        return satirlar.Select(Dto).ToList();
    }

    public async Task<IReadOnlyDictionary<int, ConversationSummary>> GetSummariesAsync(IReadOnlyCollection<int> claimIds, string userId, CancellationToken cancellationToken = default)
    {
        if (claimIds.Count == 0) return new Dictionary<int, ConversationSummary>();

        var sonMesajlar = await context.Messages
            .AsNoTracking()
            .Where(m => claimIds.Contains(m.ClaimId))
            .GroupBy(m => m.ClaimId)
            .Select(g => g.OrderByDescending(m => m.SentAt).ThenByDescending(m => m.Id)
                .Select(m => new { m.ClaimId, m.Text, m.SentAt, m.SenderId })
                .First())
            .ToListAsync(cancellationToken);

        var okunmamis = await context.Messages
            .Where(m => claimIds.Contains(m.ClaimId) && m.SenderId != userId && m.ReadAt == null)
            .GroupBy(m => m.ClaimId)
            .Select(g => new { ClaimId = g.Key, Sayi = g.Count() })
            .ToDictionaryAsync(x => x.ClaimId, x => x.Sayi, cancellationToken);

        return sonMesajlar.ToDictionary(
            m => m.ClaimId,
            m => new ConversationSummary(m.ClaimId, m.Text, Utc(m.SentAt), m.SenderId == userId, okunmamis.GetValueOrDefault(m.ClaimId)));
    }

    public async Task MarkReadAsync(int claimId, string userId, CancellationToken cancellationToken = default)
    {
        var simdi = DateTime.UtcNow;
        await context.Messages
            .Where(m => m.ClaimId == claimId && m.SenderId != userId && m.ReadAt == null)
            .ExecuteUpdateAsync(s => s.SetProperty(m => m.ReadAt, simdi), cancellationToken);

        var baglanti = SohbetAdresi(claimId);
        await context.Notifications
            .Where(n => n.UserId == userId && n.Type == NotificationType.MessageReceived && n.LinkUrl == baglanti && n.ReadAt == null)
            .ExecuteUpdateAsync(s => s.SetProperty(n => n.ReadAt, simdi), cancellationToken);
    }

    public async Task<int> CountUnreadAsync(string userId, CancellationToken cancellationToken = default)
    {
        var personel = await context.UserRoles.AnyAsync(ur => ur.UserId == userId &&
            context.Roles.Any(r => r.Id == ur.RoleId && (r.Name == Roles.Gorevli || r.Name == Roles.Admin)), cancellationToken);

        return await context.Messages.CountAsync(m =>
            m.SenderId != userId && m.ReadAt == null && m.Claim.Status == ClaimStatus.Approved &&
            (m.Claim.ClaimantId == userId ||
             (m.Claim.Item.IsAtOffice ? personel : m.Claim.Item.OwnerId == userId)), cancellationToken);
    }

    public async Task<MessageDto> SendAsync(int claimId, string senderId, string text, CancellationToken cancellationToken = default)
    {
        var mesaj = new ChatMessage { ClaimId = claimId, SenderId = senderId, Text = text };
        context.Messages.Add(mesaj);
        await context.SaveChangesAsync(cancellationToken);

        var satir = await context.Messages
            .AsNoTracking()
            .Where(m => m.Id == mesaj.Id)
            .Select(m => new MesajSatiri(m.Id, m.ClaimId, m.SenderId, m.Sender.FullName, m.Text, m.SentAt,
                m.Claim.Item.IsAtOffice && m.SenderId != m.Claim.ClaimantId))
            .FirstAsync(cancellationToken);
        return Dto(satir);
    }

    public static string SohbetAdresi(int claimId) => $"/claims/{claimId}/chat";

    private static MessageDto Dto(MesajSatiri m) =>
        new(m.Id, m.ClaimId, m.SenderId, m.BurodanMi ? BuroAdi : AppUser.Kisalt(m.SenderFullName), m.Text, Utc(m.SentAt));

    private static DateTime Utc(DateTime zaman) => DateTime.SpecifyKind(zaman, DateTimeKind.Utc);

    private record MesajSatiri(int Id, int ClaimId, string SenderId, string SenderFullName, string Text, DateTime SentAt, bool BurodanMi);
}

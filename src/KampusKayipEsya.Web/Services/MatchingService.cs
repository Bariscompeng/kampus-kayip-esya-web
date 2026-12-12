using KampusKayipEsya.Web.Data;
using KampusKayipEsya.Web.Models;
using KampusKayipEsya.Web.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace KampusKayipEsya.Web.Services;

public class MatchingService(AppDbContext context, INotificationService notificationService) : IMatchingService
{
    public async Task<IReadOnlyList<ItemMatch>> FindMatchesAsync(int itemId, int take = 5, CancellationToken cancellationToken = default)
    {
        var ilan = await context.Items.AsNoTracking().FirstOrDefaultAsync(i => i.Id == itemId, cancellationToken);
        if (ilan is null) return [];

        var karsiTur = ilan.Type == ItemType.Lost ? ItemType.Found : ItemType.Lost;
        var en = ilan.EventDate.Date.AddDays(-MatchScorer.TarihPenceresiGun);
        var son = ilan.EventDate.Date.AddDays(MatchScorer.TarihPenceresiGun);

        var adaylar = await context.Items
            .AsNoTracking()
            .Where(i => i.Status == ItemStatus.Published
                        && i.Type == karsiTur
                        && i.CategoryId == ilan.CategoryId
                        && i.OwnerId != ilan.OwnerId
                        && i.EventDate >= en && i.EventDate <= son)
            .Include(i => i.Category)
            .Include(i => i.Location)
            .Include(i => i.Photos)
            .AsSplitQuery()
            .ToListAsync(cancellationToken);

        // Aday havuzu tek kategori ve 29 günle sınırlı; puanlama bellekte.
        return adaylar
            .Select(a => new ItemMatch(a, MatchScorer.Score(ilan, a)))
            .Where(m => m.Score >= MatchScorer.Esik)
            .OrderByDescending(m => m.Score)
            .ThenBy(m => Math.Abs((m.Item.EventDate.Date - ilan.EventDate.Date).TotalDays))
            .ThenByDescending(m => m.Item.CreatedAt)
            .Take(take)
            .ToList();
    }

    public async Task NotifyMatchesAsync(int itemId, CancellationToken cancellationToken = default)
    {
        var ilan = await context.Items.AsNoTracking().FirstOrDefaultAsync(i => i.Id == itemId, cancellationToken);
        if (ilan is null || ilan.Status != ItemStatus.Published) return;

        var guclu = (await FindMatchesAsync(itemId, int.MaxValue, cancellationToken))
            .Where(m => m.Score >= MatchScorer.BildirimEsigi);

        // Aynı kişinin birden çok ilanı eşleşirse yine tek bildirim (en yüksek puanlı ilanı için).
        foreach (var m in guclu.GroupBy(m => m.Item.OwnerId).Select(g => g.First()))
        {
            var ne = ilan.Type == ItemType.Found ? "bulunan bir eşya" : "kayıp bir eşya";
            await notificationService.CreateAsync(m.Item.OwnerId, NotificationType.MatchFound,
                $"\"{m.Item.Title}\" ilanınıza benzeyen {ne} ilanı yayına girdi: \"{ilan.Title}\"", $"/items/{ilan.Id}", cancellationToken);
        }
    }
}

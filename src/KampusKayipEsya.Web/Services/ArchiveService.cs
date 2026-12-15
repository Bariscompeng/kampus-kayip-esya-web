using System.Linq.Expressions;
using KampusKayipEsya.Web.Data;
using KampusKayipEsya.Web.Models;
using KampusKayipEsya.Web.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace KampusKayipEsya.Web.Services;

public class ArchiveService(AppDbContext context, INotificationService notificationService, ILogger<ArchiveService> logger) : IArchiveService
{
    // Yayında + yayına girişi sınırdan eski + yanıt bekleyen ya da onaylı talebi yok.
    // Bürodaki eşya arşivlenmez: hâlâ büroda duruyor, arşivlenirse envanterden kaybolurdu.
    public static Expression<Func<Item, bool>> Arsivlenebilir(DateTime sinir) => i =>
        i.Status == ItemStatus.Published
        && !i.IsAtOffice
        && (i.ApprovedAt ?? i.CreatedAt) < sinir
        && !i.Claims.Any(c => c.Status == ClaimStatus.Pending || c.Status == ClaimStatus.Approved);

    public async Task<IReadOnlyList<Item>> GetCandidatesAsync(int days, int take, CancellationToken cancellationToken = default) =>
        await context.Items
            .AsNoTracking()
            .Where(Arsivlenebilir(Sinir(days)))
            .Include(i => i.Category)
            .Include(i => i.Owner)
            .OrderBy(i => i.ApprovedAt ?? i.CreatedAt).ThenBy(i => i.Id)
            .Take(take)
            .ToListAsync(cancellationToken);

    public Task<int> CountCandidatesAsync(int days, CancellationToken cancellationToken = default) =>
        context.Items.CountAsync(Arsivlenebilir(Sinir(days)), cancellationToken);

    public async Task<int> ArchiveOldItemsAsync(int days, CancellationToken cancellationToken = default)
    {
        var sinir = Sinir(days);
        var adaylar = await context.Items
            .AsNoTracking()
            .Where(Arsivlenebilir(sinir))
            .Select(i => new { i.Id, i.Title, i.OwnerId })
            .ToListAsync(cancellationToken);

        var sayi = 0;
        foreach (var ilan in adaylar)
        {
            // Kural güncellemede yeniden denetlenir: o arada talep geldiyse ya da işçi ile "Şimdi çalıştır"
            // aynı anda çalışıyorsa satır değişmez ve ikinci bildirim gitmez.
            var degisen = await context.Items
                .Where(i => i.Id == ilan.Id)
                .Where(Arsivlenebilir(sinir))
                .ExecuteUpdateAsync(s => s.SetProperty(i => i.Status, ItemStatus.Archived), cancellationToken);
            if (degisen == 0) continue;
            sayi++;

            try
            {
                await notificationService.CreateAsync(ilan.OwnerId, NotificationType.ItemArchived,
                    $"\"{ilan.Title}\" ilanınız {days} gündür işlem görmediği için arşivlendi. Hâlâ geçerliyse yeni ilan açabilirsiniz.",
                    $"/items/{ilan.Id}", cancellationToken);
            }
            catch (Exception ex) when (!cancellationToken.IsCancellationRequested)
            {
                // Bir bildirimin hatası kalan ilanların arşivlenmesini durdurmasın.
                logger.LogError(ex, "Arşiv bildirimi oluşturulamadı (ilan {ItemId})", ilan.Id);
            }
        }

        return sayi;
    }

    private static DateTime Sinir(int days) => DateTime.UtcNow.AddDays(-days);
}

using KampusKayipEsya.Web.Data;
using KampusKayipEsya.Web.Dtos;
using KampusKayipEsya.Web.Models;
using KampusKayipEsya.Web.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace KampusKayipEsya.Web.Services;

public class OfficeService(AppDbContext context, INotificationService notificationService) : IOfficeService
{
    public const int NotEnFazla = 500;

    public async Task<OfficeSummary> GetSummaryAsync(CancellationToken cancellationToken = default)
    {
        var buroda = Buroda();
        var sinir = DateTime.UtcNow.AddDays(-30);
        return new OfficeSummary(
            await buroda.CountAsync(cancellationToken),
            await buroda.CountAsync(i => i.Claims.Any(c => c.Status == ClaimStatus.Pending), cancellationToken),
            await buroda.CountAsync(i => i.Claims.Any(c => c.Status == ClaimStatus.Approved && c.DeliveredAt == null), cancellationToken),
            await context.Claims.CountAsync(c => c.Item.IsAtOffice && c.DeliveredAt >= sinir, cancellationToken));
    }

    public async Task<PagedResponse<InventoryRow>> GetInventoryAsync(InventoryFilter filter, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = Buroda();
        if (!string.IsNullOrWhiteSpace(filter.Q))
        {
            var q = filter.Q.Trim();
            query = query.Where(i => i.Title.Contains(q) || i.Description.Contains(q));
        }
        if (filter.CategoryId is int kategori) query = query.Where(i => i.CategoryId == kategori);
        query = filter.Durum switch
        {
            InventoryFilter.TalepBekleyen => query.Where(i => i.Claims.Any(c => c.Status == ClaimStatus.Pending)),
            InventoryFilter.TeslimeHazir => query.Where(i => i.Claims.Any(c => c.Status == ClaimStatus.Approved && c.DeliveredAt == null)),
            InventoryFilter.Talepsiz => query.Where(i => !i.Claims.Any(c => c.Status == ClaimStatus.Pending || c.Status == ClaimStatus.Approved)),
            _ => query
        };

        var toplam = await query.CountAsync(cancellationToken);
        var ilanlar = await query
            .Include(i => i.Category)
            .Include(i => i.Location)
            .Include(i => i.Photos)
            .Include(i => i.Claims.Where(c => c.Status == ClaimStatus.Pending || c.Status == ClaimStatus.Approved)).ThenInclude(c => c.Claimant)
            .OrderBy(i => i.OfficeReceivedAt ?? i.CreatedAt).ThenBy(i => i.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .AsSplitQuery()
            .ToListAsync(cancellationToken);

        var satirlar = ilanlar.Select(i => new InventoryRow(
            i,
            i.Claims.Count(c => c.Status == ClaimStatus.Pending),
            i.Claims.FirstOrDefault(c => c.Status == ClaimStatus.Approved && c.DeliveredAt == null),
            i.OfficeReceivedAt ?? i.CreatedAt)).ToList();

        return new PagedResponse<InventoryRow>(satirlar, page, pageSize, toplam);
    }

    public async Task<ItemClaim?> GetDeliverableAsync(int claimId, ItemViewer viewer, CancellationToken cancellationToken = default)
    {
        var claim = await context.Claims
            .AsNoTracking()
            .Include(c => c.Claimant)
            .Include(c => c.Item).ThenInclude(i => i.Category)
            .Include(c => c.Item).ThenInclude(i => i.Location)
            .Include(c => c.Item).ThenInclude(i => i.Photos)
            .AsSplitQuery()
            .FirstOrDefaultAsync(c => c.Id == claimId && c.Status == ClaimStatus.Approved && c.DeliveredAt == null, cancellationToken);

        return claim is not null && claim.Item.Status == ItemStatus.Published && viewer.CanDecideClaimsOn(claim.Item) ? claim : null;
    }

    public async Task<DeliveryResult> DeliverAsync(int claimId, ItemViewer viewer, string? note, CancellationToken cancellationToken = default)
    {
        var claim = await context.Claims.Include(c => c.Item).FirstOrDefaultAsync(c => c.Id == claimId, cancellationToken);
        if (claim is null || !viewer.CanDecideClaimsOn(claim.Item)) return DeliveryResult.NotFound;
        if (claim.DeliveredAt is not null) return DeliveryResult.AlreadyDelivered;
        if (claim.Status != ClaimStatus.Approved) return DeliveryResult.NotApproved;
        if (claim.Item.Status != ItemStatus.Published) return DeliveryResult.ItemNotPublished;

        claim.Item.Status = ItemStatus.Resolved;
        await TeslimEtVeKapatAsync(claim.Item, claim, viewer.UserId!, string.IsNullOrWhiteSpace(note) ? null : note.Trim(), cancellationToken);
        return DeliveryResult.Success;
    }

    public async Task<PagedResponse<ItemClaim>> GetDeliveriesAsync(int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = context.Claims.AsNoTracking().Where(c => c.DeliveredAt != null && c.Item.IsAtOffice);
        var toplam = await query.CountAsync(cancellationToken);
        var kayitlar = await query
            .Include(c => c.Claimant)
            .Include(c => c.DeliveredBy)
            .Include(c => c.Item).ThenInclude(i => i.Category)
            .OrderByDescending(c => c.DeliveredAt).ThenByDescending(c => c.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .AsSplitQuery()
            .ToListAsync(cancellationToken);
        return new PagedResponse<ItemClaim>(kayitlar, page, pageSize, toplam);
    }

    public async Task CloseClaimsOfResolvedItemAsync(int itemId, string userId, CancellationToken cancellationToken = default)
    {
        var item = await context.Items.FirstAsync(i => i.Id == itemId, cancellationToken);
        var onayli = await context.Claims.FirstOrDefaultAsync(c => c.ItemId == itemId && c.Status == ClaimStatus.Approved && c.DeliveredAt == null, cancellationToken);
        await TeslimEtVeKapatAsync(item, onayli, userId, null, cancellationToken);
    }

    private async Task TeslimEtVeKapatAsync(Item item, ItemClaim? teslimAlan, string teslimEdenId, string? not, CancellationToken cancellationToken)
    {
        var simdi = DateTime.UtcNow;
        if (teslimAlan is not null)
        {
            teslimAlan.DeliveredAt = simdi;
            teslimAlan.DeliveredById = teslimEdenId;
            teslimAlan.DeliveryNote = not;
        }

        var bekleyenler = await context.Claims
            .Where(c => c.ItemId == item.Id && c.Status == ClaimStatus.Pending)
            .ToListAsync(cancellationToken);
        foreach (var talep in bekleyenler)
        {
            talep.Status = ClaimStatus.Rejected;
            talep.DecidedAt = simdi;
        }

        await context.SaveChangesAsync(cancellationToken);

        if (teslimAlan is not null)
        {
            await notificationService.CreateAsync(teslimAlan.ClaimantId, NotificationType.ItemDelivered,
                $"\"{item.Title}\" size teslim edildi; teslim kaydı oluşturuldu.", "/taleplerim", cancellationToken);
            if (item.OwnerId != teslimEdenId && item.ApprovedById != item.OwnerId)
                await notificationService.CreateAsync(item.OwnerId, NotificationType.ItemDelivered,
                    $"Bulduğunuz \"{item.Title}\" sahibine teslim edildi. Teşekkürler!", $"/items/{item.Id}", cancellationToken);
        }
        foreach (var talep in bekleyenler)
            await notificationService.CreateAsync(talep.ClaimantId, NotificationType.ClaimRejected,
                $"\"{item.Title}\" sahibine teslim edildi; talebiniz kapatıldı.", "/taleplerim", cancellationToken);
    }

    private IQueryable<Item> Buroda() =>
        context.Items.AsNoTracking().Where(i => i.IsAtOffice && i.Status == ItemStatus.Published);
}

using System.Linq.Expressions;
using KampusKayipEsya.Web.Data;
using KampusKayipEsya.Web.Models;
using KampusKayipEsya.Web.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace KampusKayipEsya.Web.Services;

public class ClaimService(AppDbContext context, INotificationService notificationService) : IClaimService
{
    public Task<Item?> GetClaimableItemAsync(int itemId, CancellationToken cancellationToken = default) =>
        context.Items
            .AsNoTracking()
            .Include(i => i.Category)
            .Include(i => i.Location)
            .Include(i => i.Photos.OrderBy(p => p.Order))
            .FirstOrDefaultAsync(i => i.Id == itemId && i.Status == ItemStatus.Published && i.Type == ItemType.Found, cancellationToken);

    public async Task<ClaimCreateOutcome> CreateAsync(int itemId, string claimantId, ClaimInput input, CancellationToken cancellationToken = default)
    {
        var item = await context.Items.AsNoTracking()
            .FirstOrDefaultAsync(i => i.Id == itemId && i.Status == ItemStatus.Published && i.Type == ItemType.Found, cancellationToken);
        if (item is null) return new(ClaimCreateResult.NotFound, null);
        if (item.OwnerId == claimantId) return new(ClaimCreateResult.OwnItem, null);
        if (await GetActiveClaimAsync(itemId, claimantId, cancellationToken) is not null)
            return new(ClaimCreateResult.AlreadyClaimed, null);

        var claim = new ItemClaim
        {
            ItemId = itemId,
            ClaimantId = claimantId,
            VerificationAnswer = input.VerificationAnswer.Trim(),
            Message = string.IsNullOrWhiteSpace(input.Message) ? null : input.Message.Trim()
        };
        context.Claims.Add(claim);

        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            return new(ClaimCreateResult.AlreadyClaimed, null);
        }

        await notificationService.CreateAsync(item.OwnerId, NotificationType.ClaimReceived,
            $"\"{item.Title}\" ilanınıza bir sahiplenme talebi geldi.", "/gelen-talepler", cancellationToken);
        return new(ClaimCreateResult.Success, claim);
    }

    public Task<ItemClaim?> GetActiveClaimAsync(int itemId, string claimantId, CancellationToken cancellationToken = default) =>
        context.Claims
            .AsNoTracking()
            .Where(c => c.ItemId == itemId && c.ClaimantId == claimantId && c.Status != ClaimStatus.Cancelled)
            .OrderByDescending(c => c.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyList<ItemClaim>> GetMineAsync(string claimantId, CancellationToken cancellationToken = default) =>
        await context.Claims
            .AsNoTracking()
            .Where(c => c.ClaimantId == claimantId)
            .Include(c => c.Claimant)
            .Include(c => c.Item).ThenInclude(i => i.Location)
            .Include(c => c.Item).ThenInclude(i => i.Category)
            .Include(c => c.Item).ThenInclude(i => i.Photos)
            .OrderByDescending(c => c.CreatedAt).ThenByDescending(c => c.Id)
            .AsSplitQuery()
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<ItemClaim>> GetIncomingAsync(ItemViewer viewer, CancellationToken cancellationToken = default) =>
        await context.Claims
            .AsNoTracking()
            .Where(KararVerebilecegi(viewer))
            .Where(c => c.Status != ClaimStatus.Cancelled)
            .Include(c => c.Claimant)
            .Include(c => c.Item).ThenInclude(i => i.Location)
            .Include(c => c.Item).ThenInclude(i => i.Category)
            .Include(c => c.Item).ThenInclude(i => i.Photos)
            .OrderBy(c => c.Status == ClaimStatus.Pending ? 0 : 1)
            .ThenByDescending(c => c.CreatedAt).ThenByDescending(c => c.Id)
            .AsSplitQuery()
            .ToListAsync(cancellationToken);

    public Task<int> CountIncomingPendingAsync(ItemViewer viewer, CancellationToken cancellationToken = default) =>
        context.Claims.Where(KararVerebilecegi(viewer)).CountAsync(c => c.Status == ClaimStatus.Pending, cancellationToken);

    public async Task<ItemClaim?> GetVisibleAsync(int claimId, ItemViewer viewer, CancellationToken cancellationToken = default)
    {
        var claim = await context.Claims
            .AsNoTracking()
            .Include(c => c.Claimant)
            .Include(c => c.Item).ThenInclude(i => i.Photos)
            .FirstOrDefaultAsync(c => c.Id == claimId, cancellationToken);

        return claim is not null && (claim.ClaimantId == viewer.UserId || viewer.CanDecideClaimsOn(claim.Item)) ? claim : null;
    }

    public async Task<IReadOnlyList<ItemClaim>> GetConversationsAsync(ItemViewer viewer, CancellationToken cancellationToken = default) =>
        await SohbetSorgusu(viewer).ToListAsync(cancellationToken);

    public Task<ItemClaim?> GetConversationAsync(int claimId, ItemViewer viewer, CancellationToken cancellationToken = default) =>
        SohbetSorgusu(viewer).FirstOrDefaultAsync(c => c.Id == claimId, cancellationToken);

    public Task<ClaimDecisionResult> ApproveAsync(int claimId, ItemViewer viewer, CancellationToken cancellationToken = default) =>
        KararVerAsync(claimId, viewer, ClaimStatus.Approved, cancellationToken);

    public Task<ClaimDecisionResult> RejectAsync(int claimId, ItemViewer viewer, CancellationToken cancellationToken = default) =>
        KararVerAsync(claimId, viewer, ClaimStatus.Rejected, cancellationToken);

    public Task<int> CountActiveForItemAsync(int itemId, CancellationToken cancellationToken = default) =>
        context.Claims.CountAsync(c => c.ItemId == itemId && c.Status != ClaimStatus.Cancelled, cancellationToken);

    public async Task<ItemChangeResult> WithdrawAsync(int claimId, string claimantId, CancellationToken cancellationToken = default)
    {
        var claim = await context.Claims.FirstOrDefaultAsync(c => c.Id == claimId && c.ClaimantId == claimantId, cancellationToken);
        if (claim is null) return ItemChangeResult.NotFound;
        if (claim.Status != ClaimStatus.Pending) return ItemChangeResult.Conflict;

        claim.Status = ClaimStatus.Cancelled;
        claim.DecidedAt = DateTime.UtcNow;
        await context.SaveChangesAsync(cancellationToken);
        return ItemChangeResult.Success;
    }

    private async Task<ClaimDecisionResult> KararVerAsync(int claimId, ItemViewer viewer, ClaimStatus karar, CancellationToken cancellationToken)
    {
        var claim = await context.Claims.Include(c => c.Item).FirstOrDefaultAsync(c => c.Id == claimId, cancellationToken);

        // Karar yetkisi olmayan için talep yokmuş gibi davranılır (talebin varlığı sızmaz).
        if (claim is null || !viewer.CanDecideClaimsOn(claim.Item)) return ClaimDecisionResult.NotFound;
        if (claim.Status != ClaimStatus.Pending) return ClaimDecisionResult.NotPending;
        if (claim.Item.Status != ItemStatus.Published) return ClaimDecisionResult.ItemNotPublished;

        // Bir ilanda aynı anda tek onaylı talep: eşya iki kişiye birden söz verilmez.
        if (karar == ClaimStatus.Approved &&
            await context.Claims.AnyAsync(c => c.ItemId == claim.ItemId && c.Id != claim.Id && c.Status == ClaimStatus.Approved, cancellationToken))
            return ClaimDecisionResult.AnotherApproved;

        claim.Status = karar;
        claim.DecidedAt = DateTime.UtcNow;
        await context.SaveChangesAsync(cancellationToken);

        var onay = karar == ClaimStatus.Approved;
        await notificationService.CreateAsync(claim.ClaimantId,
            onay ? NotificationType.ClaimApproved : NotificationType.ClaimRejected,
            onay
                ? $"\"{claim.Item.Title}\" ilanı için talebiniz onaylandı."
                : $"\"{claim.Item.Title}\" ilanı için talebiniz reddedildi.",
            "/taleplerim", cancellationToken);
        return ClaimDecisionResult.Success;
    }

    private IQueryable<ItemClaim> SohbetSorgusu(ItemViewer viewer)
    {
        var userId = viewer.UserId;
        return context.Claims
            .AsNoTracking()
            .Where(c => c.Status == ClaimStatus.Approved)
            .Where(c => c.ClaimantId == userId || context.Claims.Where(KararVerebilecegi(viewer)).Any(k => k.Id == c.Id))
            .Include(c => c.Claimant)
            .Include(c => c.Item).ThenInclude(i => i.Owner)
            .Include(c => c.Item).ThenInclude(i => i.Category)
            .Include(c => c.Item).ThenInclude(i => i.Photos)
            .AsSplitQuery();
    }

    // ItemViewer.CanDecideClaimsOn kuralının veritabanı sorgusu karşılığı.
    private static Expression<Func<ItemClaim, bool>> KararVerebilecegi(ItemViewer viewer)
    {
        var userId = viewer.UserId;
        var gorevliMi = viewer.IsStaff;
        return c => c.Item.IsAtOffice ? gorevliMi : c.Item.OwnerId == userId;
    }
}

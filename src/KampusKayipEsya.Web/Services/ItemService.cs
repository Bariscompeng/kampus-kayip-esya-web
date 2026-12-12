using KampusKayipEsya.Web.Data;
using KampusKayipEsya.Web.Dtos;
using KampusKayipEsya.Web.Models;
using KampusKayipEsya.Web.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace KampusKayipEsya.Web.Services;

public class ItemService(AppDbContext context, IPhotoService photoService, INotificationService notificationService, IOfficeService officeService) : IItemService
{
    public async Task<PagedResponse<Item>> SearchAsync(ItemSearchRequest request, CancellationToken cancellationToken = default)
    {
        var query = context.Items.AsNoTracking().Where(i => i.Status == ItemStatus.Published);

        if (!string.IsNullOrWhiteSpace(request.Q))
        {
            var q = request.Q.Trim();
            query = query.Where(i => i.Title.Contains(q) || i.Description.Contains(q));
        }
        if (request.Type is ItemType type) query = query.Where(i => i.Type == type);
        if (request.CategoryId is int categoryId) query = query.Where(i => i.CategoryId == categoryId);
        if (request.LocationId is int locationId) query = query.Where(i => i.LocationId == locationId);
        if (request.From is DateTime from) query = query.Where(i => i.EventDate >= from.Date);
        if (request.To is DateTime to) query = query.Where(i => i.EventDate <= to.Date);

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Include(i => i.Category)
            .Include(i => i.Location)
            .Include(i => i.Photos)
            .OrderByDescending(i => i.CreatedAt).ThenByDescending(i => i.Id)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .AsSplitQuery()
            .ToListAsync(cancellationToken);

        return new PagedResponse<Item>(items, request.Page, request.PageSize, totalCount);
    }

    public async Task<Item?> GetVisibleAsync(int id, ItemViewer viewer, CancellationToken cancellationToken = default)
    {
        var item = await context.Items
            .AsNoTracking()
            .Include(i => i.Category)
            .Include(i => i.Location)
            .Include(i => i.Owner)
            .Include(i => i.Photos.OrderBy(p => p.Order))
            .FirstOrDefaultAsync(i => i.Id == id, cancellationToken);

        return item is not null && CanSee(item, viewer) ? item : null;
    }

    public async Task<IReadOnlyList<Item>> GetMatchesAsync(Item item, int take = 10, CancellationToken cancellationToken = default)
    {
        var karsiTur = item.Type == ItemType.Lost ? ItemType.Found : ItemType.Lost;
        var en = item.EventDate.Date.AddDays(-30);
        var son = item.EventDate.Date.AddDays(30);

        var adaylar = await context.Items
            .AsNoTracking()
            .Where(i => i.Status == ItemStatus.Published
                        && i.Type == karsiTur
                        && i.CategoryId == item.CategoryId
                        && i.OwnerId != item.OwnerId
                        && i.EventDate >= en && i.EventDate <= son)
            .Include(i => i.Category)
            .Include(i => i.Location)
            .Include(i => i.Photos)
            .AsSplitQuery()
            .ToListAsync(cancellationToken);

        // Aday sayısı küçük (tek kategori, 60 gün); sıralama bellekte.
        return adaylar
            .OrderBy(i => Math.Abs((i.EventDate.Date - item.EventDate.Date).TotalDays))
            .ThenBy(i => i.LocationId == item.LocationId ? 0 : 1)
            .ThenByDescending(i => i.CreatedAt)
            .Take(take)
            .ToList();
    }

    public async Task<Dictionary<string, string>> ValidateReferencesAsync(int categoryId, int locationId, CancellationToken cancellationToken = default)
    {
        var errors = new Dictionary<string, string>();

        if (!await context.Categories.AnyAsync(c => c.Id == categoryId, cancellationToken))
            errors[nameof(ItemInput.CategoryId)] = "Geçerli bir kategori seçin.";
        if (!await context.Locations.AnyAsync(l => l.Id == locationId, cancellationToken))
            errors[nameof(ItemInput.LocationId)] = "Geçerli bir konum seçin.";

        return errors;
    }

    public async Task<Item> CreateAsync(ItemInput input, string ownerId, IReadOnlyCollection<IFormFile>? photos = null, CancellationToken cancellationToken = default)
    {
        var item = new Item { OwnerId = ownerId, Status = ItemStatus.Pending };
        Apply(item, input);

        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        context.Items.Add(item);
        await context.SaveChangesAsync(cancellationToken);
        if (photos is { Count: > 0 })
            await photoService.SaveAsync(item.Id, photos, cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return item;
    }

    public async Task<ItemChangeResult> UpdateAsync(int id, ItemInput input, ItemViewer viewer, CancellationToken cancellationToken = default)
    {
        var item = await context.Items.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
        if (item is null || !CanSee(item, viewer)) return ItemChangeResult.NotFound;
        if (!viewer.Owns(item) && !viewer.IsStaff) return ItemChangeResult.Forbidden;
        if (item.Status is ItemStatus.Resolved or ItemStatus.Archived) return ItemChangeResult.Conflict;

        Apply(item, input);

        // Sahibinin değişikliği yeniden onaya düşer; yoksa onaylı ilana onaysız içerik yazılabilirdi.
        if (!viewer.IsStaff) BackToPending(item);

        await context.SaveChangesAsync(cancellationToken);
        return ItemChangeResult.Success;
    }

    public async Task<ItemChangeResult> DeleteAsync(int id, ItemViewer viewer, CancellationToken cancellationToken = default)
    {
        var item = await context.Items.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
        if (item is null || !CanSee(item, viewer)) return ItemChangeResult.NotFound;
        if (!viewer.Owns(item) && !viewer.IsStaff) return ItemChangeResult.Forbidden;

        // Teslim kaydı geçmişi korunur; yalnızca görevli silebilir.
        if (!viewer.IsStaff && item.Status is ItemStatus.Resolved or ItemStatus.Archived)
            return ItemChangeResult.Conflict;

        context.Items.Remove(item);
        await context.SaveChangesAsync(cancellationToken);
        photoService.DeleteAll(id);

        return ItemChangeResult.Success;
    }

    public async Task<PagedResponse<Item>> GetOwnedAsync(string ownerId, ItemStatus? status, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = context.Items.AsNoTracking().Where(i => i.OwnerId == ownerId);
        if (status is ItemStatus durum) query = query.Where(i => i.Status == durum);

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Include(i => i.Category)
            .Include(i => i.Location)
            .Include(i => i.Photos)
            .OrderByDescending(i => i.CreatedAt).ThenByDescending(i => i.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .AsSplitQuery()
            .ToListAsync(cancellationToken);

        return new PagedResponse<Item>(items, page, pageSize, totalCount);
    }

    public async Task<ItemChangeResult> MarkResolvedAsync(int id, ItemViewer viewer, CancellationToken cancellationToken = default)
    {
        var item = await context.Items.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
        if (item is null || !CanSee(item, viewer)) return ItemChangeResult.NotFound;
        if (!viewer.Owns(item) && !viewer.IsStaff) return ItemChangeResult.Forbidden;
        if (item.Status != ItemStatus.Published) return ItemChangeResult.Conflict;

        item.Status = ItemStatus.Resolved;
        await context.SaveChangesAsync(cancellationToken);
        await officeService.CloseClaimsOfResolvedItemAsync(item.Id, viewer.UserId!, cancellationToken);
        return ItemChangeResult.Success;
    }

    public async Task<Item> CreateAtOfficeAsync(ItemInput input, string staffId, IReadOnlyCollection<IFormFile>? photos = null, CancellationToken cancellationToken = default)
    {
        var simdi = DateTime.UtcNow;
        var item = new Item
        {
            OwnerId = staffId,
            Status = ItemStatus.Published,
            IsAtOffice = true,
            OfficeReceivedAt = simdi,
            ApprovedById = staffId,
            ApprovedAt = simdi
        };
        Apply(item, input with { Type = ItemType.Found });

        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        context.Items.Add(item);
        await context.SaveChangesAsync(cancellationToken);
        if (photos is { Count: > 0 })
            await photoService.SaveAsync(item.Id, photos, cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return item;
    }

    public async Task<ItemChangeResult> ReceiveAtOfficeAsync(int id, string staffId, CancellationToken cancellationToken = default)
    {
        var item = await context.Items.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
        if (item is null) return ItemChangeResult.NotFound;
        if (item.IsAtOffice || item.Type != ItemType.Found || item.Status != ItemStatus.Published) return ItemChangeResult.Conflict;

        item.IsAtOffice = true;
        item.OfficeReceivedAt = DateTime.UtcNow;
        await context.SaveChangesAsync(cancellationToken);

        if (item.OwnerId != staffId)
            await notificationService.CreateAsync(item.OwnerId, NotificationType.ItemAtOffice,
                $"\"{item.Title}\" kayıp eşya bürosuna teslim alındı; talepleri artık büro yönetecek. Teşekkürler!", $"/items/{item.Id}", cancellationToken);
        return ItemChangeResult.Success;
    }

    public async Task<PhotoChangeResult> AddPhotosAsync(int id, IReadOnlyCollection<IFormFile> photos, ItemViewer viewer, CancellationToken cancellationToken = default)
    {
        var item = await context.Items.Include(i => i.Photos).FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
        if (item is null || !CanSee(item, viewer)) return new(ItemChangeResult.NotFound, []);
        if (!viewer.Owns(item)) return new(ItemChangeResult.Forbidden, []);
        if (item.Status is ItemStatus.Resolved or ItemStatus.Archived) return new(ItemChangeResult.Conflict, []);

        IReadOnlyList<string> errors = photos.Count == 0
            ? ["En az bir fotoğraf seçin."]
            : photoService.Validate(photos, item.Photos.Count);
        if (errors.Count > 0) return new(ItemChangeResult.Success, errors);

        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        if (item.Status == ItemStatus.Published) BackToPending(item);
        await context.SaveChangesAsync(cancellationToken);
        await photoService.SaveAsync(item.Id, photos, cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return new(ItemChangeResult.Success, []);
    }

    public async Task<PagedResponse<Item>> GetPendingAsync(int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = context.Items.AsNoTracking().Where(i => i.Status == ItemStatus.Pending);

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Include(i => i.Category)
            .Include(i => i.Location)
            .Include(i => i.Owner)
            .Include(i => i.Photos)
            .OrderBy(i => i.CreatedAt).ThenBy(i => i.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .AsSplitQuery()
            .ToListAsync(cancellationToken);

        return new PagedResponse<Item>(items, page, pageSize, totalCount);
    }

    public Task<int> CountPendingAsync(CancellationToken cancellationToken = default) =>
        context.Items.CountAsync(i => i.Status == ItemStatus.Pending, cancellationToken);

    public async Task<ItemChangeResult> ApproveAsync(int id, string staffId, CancellationToken cancellationToken = default)
    {
        var item = await context.Items.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
        if (item is null) return ItemChangeResult.NotFound;
        if (item.Status != ItemStatus.Pending) return ItemChangeResult.Conflict;

        item.Status = ItemStatus.Published;
        item.ApprovedById = staffId;
        item.ApprovedAt = DateTime.UtcNow;
        item.RejectionReason = null;
        await context.SaveChangesAsync(cancellationToken);

        await notificationService.CreateAsync(item.OwnerId, NotificationType.ItemApproved,
            $"\"{item.Title}\" ilanınız onaylandı ve yayına alındı.", $"/items/{item.Id}", cancellationToken);
        return ItemChangeResult.Success;
    }

    public async Task<ItemChangeResult> RejectAsync(int id, string staffId, string reason, CancellationToken cancellationToken = default)
    {
        var item = await context.Items.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
        if (item is null) return ItemChangeResult.NotFound;
        if (item.Status != ItemStatus.Pending) return ItemChangeResult.Conflict;

        item.Status = ItemStatus.Rejected;
        item.ApprovedById = null;
        item.ApprovedAt = null;
        item.RejectionReason = reason.Trim();
        await context.SaveChangesAsync(cancellationToken);

        await notificationService.CreateAsync(item.OwnerId, NotificationType.ItemRejected,
            $"\"{item.Title}\" ilanınız reddedildi: {item.RejectionReason}", $"/items/{item.Id}", cancellationToken);
        return ItemChangeResult.Success;
    }

    private static void BackToPending(Item item)
    {
        item.Status = ItemStatus.Pending;
        item.ApprovedById = null;
        item.ApprovedAt = null;
        item.RejectionReason = null;
    }

    private static bool CanSee(Item item, ItemViewer viewer) =>
        item.Status == ItemStatus.Published || viewer.Owns(item) || viewer.IsStaff;

    private static void Apply(Item item, ItemInput input)
    {
        item.Type = input.Type;
        item.Title = input.Title.Trim();
        item.Description = input.Description.Trim();
        item.EventDate = input.EventDate.Date;
        item.VerificationQuestion = input.Type == ItemType.Found ? input.VerificationQuestion!.Trim() : null;
        item.CategoryId = input.CategoryId;
        item.LocationId = input.LocationId;
    }
}

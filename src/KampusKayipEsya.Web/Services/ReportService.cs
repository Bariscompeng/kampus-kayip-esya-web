using KampusKayipEsya.Web.Data;
using KampusKayipEsya.Web.Dtos;
using KampusKayipEsya.Web.Models;
using KampusKayipEsya.Web.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace KampusKayipEsya.Web.Services;

public class ReportService(AppDbContext context, INotificationService notificationService) : IReportService
{
    public async Task<ReportCreateResult> CreateAsync(int itemId, string reporterId, ReportReason reason, string? description, CancellationToken cancellationToken = default)
    {
        var item = await context.Items.AsNoTracking()
            .FirstOrDefaultAsync(i => i.Id == itemId && i.Status == ItemStatus.Published, cancellationToken);
        if (item is null) return ReportCreateResult.NotFound;
        if (item.OwnerId == reporterId) return ReportCreateResult.OwnItem;
        if (await HasReportedAsync(itemId, reporterId, cancellationToken)) return ReportCreateResult.AlreadyReported;

        context.Reports.Add(new Report
        {
            ItemId = itemId,
            ReporterId = reporterId,
            Reason = reason,
            Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim()
        });

        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            // Aynı anda iki istek: benzersiz indeks ikinciyi durdurur.
            return ReportCreateResult.AlreadyReported;
        }

        return ReportCreateResult.Success;
    }

    public Task<bool> HasReportedAsync(int itemId, string userId, CancellationToken cancellationToken = default) =>
        context.Reports.AnyAsync(r => r.ItemId == itemId && r.ReporterId == userId, cancellationToken);

    public async Task<PagedResponse<Report>> GetPendingAsync(int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = context.Reports.AsNoTracking().Where(r => r.Status == ReportStatus.Pending);

        var totalCount = await query.CountAsync(cancellationToken);
        var reports = await query
            .Include(r => r.Reporter)
            .Include(r => r.Item).ThenInclude(i => i.Owner)
            .Include(r => r.Item).ThenInclude(i => i.Category)
            .Include(r => r.Item).ThenInclude(i => i.Photos)
            .OrderBy(r => r.CreatedAt).ThenBy(r => r.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .AsSplitQuery()
            .ToListAsync(cancellationToken);

        return new PagedResponse<Report>(reports, page, pageSize, totalCount);
    }

    public Task<int> CountPendingAsync(CancellationToken cancellationToken = default) =>
        context.Reports.CountAsync(r => r.Status == ReportStatus.Pending, cancellationToken);

    public async Task<ReportReviewResult> TakeDownAsync(int reportId, string staffId, CancellationToken cancellationToken = default)
    {
        var report = await context.Reports.Include(r => r.Item).FirstOrDefaultAsync(r => r.Id == reportId, cancellationToken);
        if (report is null) return ReportReviewResult.NotFound;
        if (report.Status != ReportStatus.Pending) return ReportReviewResult.NotPending;
        if (report.Item.Status != ItemStatus.Published) return ReportReviewResult.ItemNotPublished;

        var simdi = DateTime.UtcNow;
        var item = report.Item;
        item.Status = ItemStatus.Rejected;
        item.RejectionReason = $"Şikâyet üzerine kaldırıldı: {report.Reason.ToTurkish()}.";

        // Aynı ilana gelen diğer bekleyen şikâyetler de bu kararla kapanır; tek SaveChanges.
        var bekleyenler = await context.Reports
            .Where(r => r.ItemId == item.Id && r.Status == ReportStatus.Pending)
            .ToListAsync(cancellationToken);
        foreach (var r in bekleyenler)
        {
            r.Status = ReportStatus.Accepted;
            r.ReviewedById = staffId;
            r.ReviewedAt = simdi;
        }
        await context.SaveChangesAsync(cancellationToken);

        await notificationService.CreateAsync(item.OwnerId, NotificationType.ItemRejected,
            $"\"{item.Title}\" ilanınız şikâyet incelemesi sonucunda yayından kaldırıldı.", $"/items/{item.Id}", cancellationToken);
        foreach (var sikayetci in bekleyenler.Select(r => r.ReporterId).Distinct())
            await notificationService.CreateAsync(sikayetci, NotificationType.ReportReviewed,
                $"\"{item.Title}\" hakkındaki şikâyetin incelendi; ilan yayından kaldırıldı. Teşekkürler!", null, cancellationToken);

        return ReportReviewResult.Success;
    }

    public async Task<ReportReviewResult> DismissAsync(int reportId, string staffId, CancellationToken cancellationToken = default)
    {
        var report = await context.Reports.Include(r => r.Item).FirstOrDefaultAsync(r => r.Id == reportId, cancellationToken);
        if (report is null) return ReportReviewResult.NotFound;
        if (report.Status != ReportStatus.Pending) return ReportReviewResult.NotPending;

        report.Status = ReportStatus.Dismissed;
        report.ReviewedById = staffId;
        report.ReviewedAt = DateTime.UtcNow;
        await context.SaveChangesAsync(cancellationToken);

        await notificationService.CreateAsync(report.ReporterId, NotificationType.ReportReviewed,
            $"\"{report.Item.Title}\" hakkındaki şikâyetin incelendi; ilan kurallara uygun bulundu ve yayında kaldı.", $"/items/{report.ItemId}", cancellationToken);
        return ReportReviewResult.Success;
    }
}

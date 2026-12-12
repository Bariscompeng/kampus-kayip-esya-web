using KampusKayipEsya.Web.Dtos;
using KampusKayipEsya.Web.Models;
using KampusKayipEsya.Web.Models.Enums;

namespace KampusKayipEsya.Web.Services;

public enum ReportCreateResult
{
    Success,
    NotFound,
    OwnItem,
    AlreadyReported
}

public enum ReportReviewResult
{
    Success,
    NotFound,
    NotPending,
    ItemNotPublished
}

public interface IReportService
{
    // Şikâyet yalnızca yayındaki ilana, ilan sahibi dışındaki giriş yapmış kullanıcıdan; kişi başı ilan başına bir kez.
    Task<ReportCreateResult> CreateAsync(int itemId, string reporterId, ReportReason reason, string? description, CancellationToken cancellationToken = default);

    Task<bool> HasReportedAsync(int itemId, string userId, CancellationToken cancellationToken = default);

    // Görevli/admin inceleme listesi: bekleyenler, en eskisi önce.
    Task<PagedResponse<Report>> GetPendingAsync(int page, int pageSize, CancellationToken cancellationToken = default);

    Task<int> CountPendingAsync(CancellationToken cancellationToken = default);

    // İlanı kaldır: ilan Rejected olur, bu ilana gelen bütün bekleyen şikâyetler kabul edilir; ilan sahibine ve şikâyet edenlere bildirim.
    Task<ReportReviewResult> TakeDownAsync(int reportId, string staffId, CancellationToken cancellationToken = default);

    // Şikâyeti reddet: ilan yayında kalır.
    Task<ReportReviewResult> DismissAsync(int reportId, string staffId, CancellationToken cancellationToken = default);
}

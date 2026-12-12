using KampusKayipEsya.Web.Dtos;
using KampusKayipEsya.Web.Models;

namespace KampusKayipEsya.Web.Services;

public enum DeliveryResult
{
    Success,
    NotFound,
    NotApproved,
    AlreadyDelivered,
    ItemNotPublished
}

public static class DeliveryMessages
{
    public static string Hata(DeliveryResult sonuc) => sonuc switch
    {
        DeliveryResult.NotApproved => "Teslim kaydı yalnızca onaylanmış talep için yapılır.",
        DeliveryResult.AlreadyDelivered => "Bu talep için teslim kaydı zaten yapılmış.",
        DeliveryResult.ItemNotPublished => "İlan yayında olmadığı için teslim kaydı yapılamaz.",
        _ => "Talep bulunamadı."
    };
}

public record InventoryFilter(string? Q, int? CategoryId, string? Durum)
{
    public const string TalepBekleyen = "bekleyen";
    public const string TeslimeHazir = "hazir";
    public const string Talepsiz = "talepsiz";
}

public record InventoryRow(Item Item, int PendingClaims, ItemClaim? ApprovedClaim, DateTime Since);

public record OfficeSummary(int AtOffice, int WithPendingClaims, int ReadyForDelivery, int DeliveredLast30Days);

public interface IOfficeService
{
    Task<OfficeSummary> GetSummaryAsync(CancellationToken cancellationToken = default);

    Task<PagedResponse<InventoryRow>> GetInventoryAsync(InventoryFilter filter, int page, int pageSize, CancellationToken cancellationToken = default);

    Task<ItemClaim?> GetDeliverableAsync(int claimId, ItemViewer viewer, CancellationToken cancellationToken = default);

    Task<DeliveryResult> DeliverAsync(int claimId, ItemViewer viewer, string? note, CancellationToken cancellationToken = default);

    Task<PagedResponse<ItemClaim>> GetDeliveriesAsync(int page, int pageSize, CancellationToken cancellationToken = default);

    Task CloseClaimsOfResolvedItemAsync(int itemId, string userId, CancellationToken cancellationToken = default);
}

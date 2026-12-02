using KampusKayipEsya.Web.Models;

namespace KampusKayipEsya.Web.Services;

public enum ClaimCreateResult
{
    Success,
    NotFound,
    OwnItem,
    AlreadyClaimed
}

public enum ClaimDecisionResult
{
    Success,
    NotFound,
    NotPending,
    ItemNotPublished,
    AnotherApproved
}

public static class ClaimDecisionMessages
{
    public static string Hata(ClaimDecisionResult sonuc) => sonuc switch
    {
        ClaimDecisionResult.NotPending => "Bu talep artık yanıt beklemiyor.",
        ClaimDecisionResult.ItemNotPublished => "İlan yayında olmadığı için talep sonuçlandırılamaz.",
        ClaimDecisionResult.AnotherApproved => "Bu ilan için onaylanmış başka bir talep var.",
        _ => "Talep bulunamadı."
    };
}

public record ClaimInput(string VerificationAnswer, string? Message);

public record ClaimCreateOutcome(ClaimCreateResult Result, ItemClaim? ItemClaim);

public interface IClaimService
{
    Task<Item?> GetClaimableItemAsync(int itemId, CancellationToken cancellationToken = default);

    Task<ClaimCreateOutcome> CreateAsync(int itemId, string claimantId, ClaimInput input, CancellationToken cancellationToken = default);

    Task<ItemClaim?> GetActiveClaimAsync(int itemId, string claimantId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ItemClaim>> GetMineAsync(string claimantId, CancellationToken cancellationToken = default);

    // Karar verebileceği talepler: kendi ilanları (büroda olmayan) + görevliyse büro ilanları. Geri çekilenler hariç.
    Task<IReadOnlyList<ItemClaim>> GetIncomingAsync(ItemViewer viewer, CancellationToken cancellationToken = default);

    Task<int> CountIncomingPendingAsync(ItemViewer viewer, CancellationToken cancellationToken = default);

    // Talep eden ya da karar verebilecek kişi görür; diğerleri için null.
    Task<ItemClaim?> GetVisibleAsync(int claimId, ItemViewer viewer, CancellationToken cancellationToken = default);

    // Mesajlaşma: yalnızca onaylı talep; taraflar talep eden ve karar verebilecek kişi (ilan sahibi ya da büro ilanında görevli).
    Task<IReadOnlyList<ItemClaim>> GetConversationsAsync(ItemViewer viewer, CancellationToken cancellationToken = default);

    Task<ItemClaim?> GetConversationAsync(int claimId, ItemViewer viewer, CancellationToken cancellationToken = default);

    Task<ClaimDecisionResult> ApproveAsync(int claimId, ItemViewer viewer, CancellationToken cancellationToken = default);

    Task<ClaimDecisionResult> RejectAsync(int claimId, ItemViewer viewer, CancellationToken cancellationToken = default);

    Task<int> CountActiveForItemAsync(int itemId, CancellationToken cancellationToken = default);

    Task<ItemChangeResult> WithdrawAsync(int claimId, string claimantId, CancellationToken cancellationToken = default);
}

using System.ComponentModel.DataAnnotations;
using KampusKayipEsya.Web.Models;
using KampusKayipEsya.Web.Models.Enums;
using KampusKayipEsya.Web.ViewModels;

namespace KampusKayipEsya.Web.Dtos;

// Kurallar web'deki ClaimCreateViewModel ile aynı.
public class ClaimCreateRequest
{
    [Required(ErrorMessage = "Doğrulama sorusunun cevabını yazın.")]
    [StringLength(ClaimCreateViewModel.CevapEnFazla, MinimumLength = ClaimCreateViewModel.CevapEnAz, ErrorMessage = "Cevap {2}–{1} karakter olmalıdır.")]
    public string VerificationAnswer { get; set; } = string.Empty;

    [StringLength(ClaimCreateViewModel.MesajEnFazla, ErrorMessage = "Not en fazla {1} karakter olabilir.")]
    public string? Message { get; set; }
}

public class ClaimListRequest
{
    public ClaimStatus? Status { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Sayfa numarası en az 1 olmalıdır.")]
    public int Page { get; set; } = 1;

    [Range(1, 50, ErrorMessage = "Sayfa boyutu {1}–{2} arasında olmalıdır.")]
    public int PageSize { get; set; } = 20;
}

// Talep eden yalnızca kısaltılmış adıyla görünür; e-posta ve kullanıcı Id'si yok.
public record ClaimDto(
    int Id,
    ClaimStatus Status,
    int ItemId,
    string ItemTitle,
    ItemStatus ItemStatus,
    string? ItemCoverPhotoUrl,
    string? VerificationQuestion,
    string VerificationAnswer,
    string? Message,
    string ClaimantName,
    bool IsMine,
    bool CanDecide,
    DateTime CreatedAt,
    DateTime? DecidedAt,
    DateTime? DeliveredAt);

public static class ClaimDtoMapper
{
    public static ClaimDto ToDto(this ItemClaim claim, ItemViewer viewer, Func<string, string> photoUrl) => new(
        claim.Id,
        claim.Status,
        claim.ItemId,
        claim.Item.Title,
        claim.Item.Status,
        claim.Item.Photos.OrderBy(p => p.Order).Select(p => photoUrl(p.Path)).FirstOrDefault(),
        claim.Item.VerificationQuestion,
        claim.VerificationAnswer,
        claim.Message,
        claim.Claimant.ShortName,
        claim.ClaimantId == viewer.UserId,
        claim.Status == ClaimStatus.Pending && viewer.CanDecideClaimsOn(claim.Item),
        DateTime.SpecifyKind(claim.CreatedAt, DateTimeKind.Utc),
        claim.DecidedAt is DateTime karar ? DateTime.SpecifyKind(karar, DateTimeKind.Utc) : null,
        claim.DeliveredAt is DateTime teslim ? DateTime.SpecifyKind(teslim, DateTimeKind.Utc) : null);
}

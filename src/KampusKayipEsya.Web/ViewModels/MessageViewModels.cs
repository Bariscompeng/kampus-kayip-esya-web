using KampusKayipEsya.Web.Dtos;
using KampusKayipEsya.Web.Models;

namespace KampusKayipEsya.Web.ViewModels;

public record ConversationListItem(
    int ClaimId,
    int ItemId,
    string ItemTitle,
    string? CoverPath,
    string? CategoryIcon,
    string Counterpart,
    ConversationSummary? Summary,
    DateTime SortKey);

public record ActiveConversation(
    int ClaimId,
    int ItemId,
    string ItemTitle,
    string Counterpart,
    bool IsOffice,
    IReadOnlyList<MessageDto> Messages);

public record MessagesViewModel(IReadOnlyList<ConversationListItem> Conversations, ActiveConversation? Active, string UserId)
{
    // Karşı taraf: talep edene ilanı açan kişi (eşya bürodaysa büro), karar verene talep eden. Ad hep kısaltılmış.
    public static string Counterpart(ItemClaim claim, string userId) =>
        claim.ClaimantId == userId
            ? claim.Item.IsAtOffice ? "Kayıp Eşya Bürosu" : claim.Item.Owner.ShortName
            : claim.Claimant.ShortName;
}

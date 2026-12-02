using System.Security.Claims;
using KampusKayipEsya.Web.Models.Enums;

namespace KampusKayipEsya.Web.Models;

// İlana bakan kişi: anonimse UserId boştur.
public record ItemViewer(string? UserId, bool IsStaff)
{
    public static ItemViewer From(ClaimsPrincipal user) => new(
        user.FindFirstValue(ClaimTypes.NameIdentifier),
        user.IsInRole(Roles.Gorevli) || user.IsInRole(Roles.Admin));

    public bool Owns(Item item) => UserId is not null && item.OwnerId == UserId;

    // Doğrulama sorusu: sahibi ve görevli her zaman görür; giriş yapmış kullanıcı yalnızca talep
    // açabileceği ilanda (yayındaki "Buldum"). Web'deki talep sayfası da soruyu bu kişiye gösterir.
    public bool CanSeeQuestionOf(Item item) =>
        Owns(item) || IsStaff ||
        (UserId is not null && item.Type == ItemType.Found && item.Status == ItemStatus.Published);

    // Talebe kim karar verir: eşya bürodaysa görevli, değilse ilan sahibi. Kural yalnızca burada.
    public bool CanDecideClaimsOn(Item item) => item.IsAtOffice ? IsStaff : Owns(item);
}

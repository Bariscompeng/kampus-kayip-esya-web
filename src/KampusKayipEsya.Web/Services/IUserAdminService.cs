using KampusKayipEsya.Web.Dtos;

namespace KampusKayipEsya.Web.Services;

public enum UserAdminResult
{
    Success,
    NotFound,
    Self,
    LastAdmin,
    InvalidRole,
    NoChange
}

public static class UserAdminMessages
{
    public static string Hata(UserAdminResult sonuc) => sonuc switch
    {
        UserAdminResult.Self => "Kendi hesabının rolünü ya da durumunu değiştiremezsin.",
        UserAdminResult.LastAdmin => "Sistemde en az bir aktif yönetici kalmalı.",
        UserAdminResult.InvalidRole => "Geçersiz rol.",
        UserAdminResult.NoChange => "Kullanıcı zaten bu durumda.",
        _ => "Kullanıcı bulunamadı."
    };
}

public record UserFilter(string? Q, string? Role, string? Durum)
{
    public const string Aktif = "aktif";
    public const string Pasif = "pasif";
}

public record UserRow(string Id, string FullName, string Email, string? StudentNo, string Role, DateTime CreatedAt, int ItemCount, int ClaimCount, bool IsActive);

public interface IUserAdminService
{
    Task<PagedResponse<UserRow>> GetPageAsync(UserFilter filter, int page, int pageSize, CancellationToken cancellationToken = default);

    Task<UserAdminResult> ChangeRoleAsync(string userId, string role, string actorId, CancellationToken cancellationToken = default);

    Task<UserAdminResult> SetActiveAsync(string userId, bool active, string actorId, CancellationToken cancellationToken = default);
}

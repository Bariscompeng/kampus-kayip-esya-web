using KampusKayipEsya.Web.Data;
using KampusKayipEsya.Web.Dtos;
using KampusKayipEsya.Web.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace KampusKayipEsya.Web.Services;

public class UserAdminService(AppDbContext context, UserManager<AppUser> userManager) : IUserAdminService
{
    public async Task<PagedResponse<UserRow>> GetPageAsync(UserFilter filter, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var simdi = DateTimeOffset.UtcNow;
        var satirlar = context.Users.AsNoTracking().Select(u => new
        {
            u.Id,
            u.FullName,
            Email = u.Email ?? "",
            u.StudentNo,
            u.CreatedAt,
            Role = context.UserRoles.Where(ur => ur.UserId == u.Id)
                .Join(context.Roles, ur => ur.RoleId, r => r.Id, (ur, r) => r.Name)
                .OrderBy(n => n == Roles.Admin ? 0 : n == Roles.Gorevli ? 1 : 2)
                .FirstOrDefault() ?? Roles.Ogrenci,
            ItemCount = context.Items.Count(i => i.OwnerId == u.Id),
            ClaimCount = context.Claims.Count(c => c.ClaimantId == u.Id),
            IsActive = u.LockoutEnd == null || u.LockoutEnd <= simdi
        });

        if (!string.IsNullOrWhiteSpace(filter.Q))
        {
            var q = filter.Q.Trim();
            satirlar = satirlar.Where(u => u.FullName.Contains(q) || u.Email.Contains(q) || (u.StudentNo != null && u.StudentNo.Contains(q)));
        }
        if (filter.Role is not null) satirlar = satirlar.Where(u => u.Role == filter.Role);
        if (filter.Durum == UserFilter.Aktif) satirlar = satirlar.Where(u => u.IsActive);
        if (filter.Durum == UserFilter.Pasif) satirlar = satirlar.Where(u => !u.IsActive);

        var toplam = await satirlar.CountAsync(cancellationToken);
        var sayfa = await satirlar
            .OrderByDescending(u => u.CreatedAt).ThenBy(u => u.Email)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResponse<UserRow>(
            sayfa.Select(u => new UserRow(u.Id, u.FullName, u.Email, u.StudentNo, u.Role, u.CreatedAt, u.ItemCount, u.ClaimCount, u.IsActive)).ToList(),
            page, pageSize, toplam);
    }

    public async Task<UserAdminResult> ChangeRoleAsync(string userId, string role, string actorId, CancellationToken cancellationToken = default)
    {
        if (!Roles.All.Contains(role)) return UserAdminResult.InvalidRole;
        if (userId == actorId) return UserAdminResult.Self;

        var kullanici = await userManager.FindByIdAsync(userId);
        if (kullanici is null) return UserAdminResult.NotFound;

        var mevcut = await userManager.GetRolesAsync(kullanici);
        if (mevcut.Count == 1 && mevcut[0] == role) return UserAdminResult.NoChange;
        if (mevcut.Contains(Roles.Admin) && role != Roles.Admin && await AktifAdminSayisiAsync(cancellationToken) <= 1)
            return UserAdminResult.LastAdmin;

        await userManager.RemoveFromRolesAsync(kullanici, mevcut);
        await userManager.AddToRoleAsync(kullanici, role);
        await userManager.UpdateSecurityStampAsync(kullanici);
        return UserAdminResult.Success;
    }

    public async Task<UserAdminResult> SetActiveAsync(string userId, bool active, string actorId, CancellationToken cancellationToken = default)
    {
        if (userId == actorId) return UserAdminResult.Self;

        var kullanici = await userManager.FindByIdAsync(userId);
        if (kullanici is null) return UserAdminResult.NotFound;

        var aktifMi = kullanici.LockoutEnd is null || kullanici.LockoutEnd <= DateTimeOffset.UtcNow;
        if (aktifMi == active) return UserAdminResult.NoChange;
        if (!active && await userManager.IsInRoleAsync(kullanici, Roles.Admin) && await AktifAdminSayisiAsync(cancellationToken) <= 1)
            return UserAdminResult.LastAdmin;

        await userManager.SetLockoutEnabledAsync(kullanici, true);
        await userManager.SetLockoutEndDateAsync(kullanici, active ? null : DateTimeOffset.MaxValue);
        if (active) await userManager.ResetAccessFailedCountAsync(kullanici);
        await userManager.UpdateSecurityStampAsync(kullanici);
        return UserAdminResult.Success;
    }

    private async Task<int> AktifAdminSayisiAsync(CancellationToken cancellationToken)
    {
        var simdi = DateTimeOffset.UtcNow;
        return await context.UserRoles
            .Where(ur => context.Roles.Any(r => r.Id == ur.RoleId && r.Name == Roles.Admin))
            .Join(context.Users, ur => ur.UserId, u => u.Id, (ur, u) => u)
            .CountAsync(u => u.LockoutEnd == null || u.LockoutEnd <= simdi, cancellationToken);
    }
}

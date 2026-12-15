using KampusKayipEsya.Web.Models;
using KampusKayipEsya.Web.Services;
using KampusKayipEsya.Web.ViewModels.Admin;
using Microsoft.AspNetCore.Mvc;

namespace KampusKayipEsya.Web.Areas.Admin.Controllers;

public class UsersController(IUserAdminService userAdminService) : AdminControllerBase
{
    private const int SayfaBoyutu = 20;

    public async Task<IActionResult> Index(string? q, string? rol, string? durum, int page = 1)
    {
        var filtre = new UserFilter(q,
            Roles.All.Contains(rol) ? rol : null,
            durum is UserFilter.Aktif or UserFilter.Pasif ? durum : null);
        return View(new UsersViewModel(filtre, await userAdminService.GetPageAsync(filtre, Math.Max(1, page), SayfaBoyutu), KullaniciId));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeRole(string id, string rol, string? returnUrl)
    {
        var sonuc = await userAdminService.ChangeRoleAsync(id, rol, KullaniciId);
        Mesaj(sonuc, $"Rol güncellendi: {UsersViewModel.RolAdi(rol)}. Kullanıcının açık oturumu bir dakika içinde yenilenir.");
        return Geri(returnUrl);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Deactivate(string id, string? returnUrl)
    {
        var sonuc = await userAdminService.SetActiveAsync(id, false, KullaniciId);
        Mesaj(sonuc, "Kullanıcı pasifleştirildi; giriş yapamaz, API ve bildirim erişimi kapandı. Verileri silinmedi.");
        return Geri(returnUrl);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Activate(string id, string? returnUrl)
    {
        var sonuc = await userAdminService.SetActiveAsync(id, true, KullaniciId);
        Mesaj(sonuc, "Kullanıcı yeniden aktif.");
        return Geri(returnUrl);
    }

    private string KullaniciId => ItemViewer.From(User).UserId!;

    private void Mesaj(UserAdminResult sonuc, string basari) =>
        TempData[sonuc == UserAdminResult.Success ? "Basari" : "Hata"] = sonuc == UserAdminResult.Success ? basari : UserAdminMessages.Hata(sonuc);

    private IActionResult Geri(string? returnUrl) =>
        returnUrl is not null && Url.IsLocalUrl(returnUrl) ? LocalRedirect(returnUrl) : RedirectToAction(nameof(Index));
}

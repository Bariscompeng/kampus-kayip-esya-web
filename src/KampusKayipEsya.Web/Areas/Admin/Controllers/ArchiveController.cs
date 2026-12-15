using KampusKayipEsya.Web.Services;
using KampusKayipEsya.Web.ViewModels.Admin;
using Microsoft.AspNetCore.Mvc;

namespace KampusKayipEsya.Web.Areas.Admin.Controllers;

// Otomatik arşivlemenin önizlemesi ve "Şimdi çalıştır". Düzenli çalışma ArchiveWorker'da.
public class ArchiveController(IArchiveService archiveService, ArchiveOptions options) : AdminControllerBase
{
    private const int OnizlemeSayisi = 50;

    public async Task<IActionResult> Index(int? gun)
    {
        var sure = Sinirla(gun);
        return View(new ArchiveViewModel(sure, options.Days, options.IntervalHours,
            await archiveService.CountCandidatesAsync(sure),
            await archiveService.GetCandidatesAsync(sure, OnizlemeSayisi)));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Run(int? gun)
    {
        var sayi = await archiveService.ArchiveOldItemsAsync(Sinirla(gun));
        TempData["Basari"] = sayi == 0
            ? "Arşivlenecek ilan yoktu."
            : $"{sayi} ilan arşivlendi; sahiplerine bildirildi.";
        return RedirectToAction(nameof(Index));
    }

    private int Sinirla(int? gun) =>
        Math.Clamp(gun ?? options.Days, ArchiveViewModel.GunEnAz, ArchiveViewModel.GunEnFazla);
}

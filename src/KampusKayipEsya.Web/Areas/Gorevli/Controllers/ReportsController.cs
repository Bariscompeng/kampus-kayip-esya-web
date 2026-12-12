using KampusKayipEsya.Web.Models;
using KampusKayipEsya.Web.Services;
using KampusKayipEsya.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace KampusKayipEsya.Web.Areas.Gorevli.Controllers;

// Şikâyet inceleme: bekleyen şikâyetler en eskisi önce; ilanı kaldır ya da şikâyeti reddet.
public class ReportsController(IReportService reportService) : GorevliControllerBase
{
    private const int SayfaBoyutu = 10;

    public async Task<IActionResult> Index(int page = 1) =>
        View(new ReportQueueViewModel(await reportService.GetPendingAsync(Math.Max(1, page), SayfaBoyutu)));

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TakeDown(int id, int page = 1)
    {
        Mesaj(await reportService.TakeDownAsync(id, ItemViewer.From(User).UserId!),
            "İlan yayından kaldırıldı; ilan sahibine ve şikâyet edenlere bildirildi.");
        return RedirectToAction(nameof(Index), new { page });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Dismiss(int id, int page = 1)
    {
        Mesaj(await reportService.DismissAsync(id, ItemViewer.From(User).UserId!),
            "Şikâyet reddedildi; ilan yayında kaldı.");
        return RedirectToAction(nameof(Index), new { page });
    }

    private void Mesaj(ReportReviewResult sonuc, string basari)
    {
        if (sonuc == ReportReviewResult.Success) TempData["Basari"] = basari;
        else TempData["Hata"] = sonuc switch
        {
            ReportReviewResult.NotPending => "Bu şikâyet zaten incelenmiş.",
            ReportReviewResult.ItemNotPublished => "İlan artık yayında değil; kaldırılamaz. Şikâyeti reddedebilirsin.",
            _ => "Şikâyet bulunamadı."
        };
    }
}

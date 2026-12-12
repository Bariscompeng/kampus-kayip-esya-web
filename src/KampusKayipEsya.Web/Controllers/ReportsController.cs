using KampusKayipEsya.Web.Models;
using KampusKayipEsya.Web.Models.Enums;
using KampusKayipEsya.Web.Services;
using KampusKayipEsya.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KampusKayipEsya.Web.Controllers;

// Kullanıcı tarafı: ilan detayındaki "Şikâyet et". İnceleme Gorevli alanında (Areas/Gorevli/ReportsController).
[Authorize]
public class ReportsController(IItemService itemService, IReportService reportService) : Controller
{
    [HttpGet("/items/{id:int}/sikayet")]
    public async Task<IActionResult> Create(int id)
    {
        var (ilan, engel) = await IlanVeEngel(id);
        if (engel is not null) return engel;
        return View(new ReportCreateViewModel { Item = ilan! });
    }

    [HttpPost("/items/{id:int}/sikayet")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(int id, ReportCreateViewModel model)
    {
        var (ilan, engel) = await IlanVeEngel(id);
        if (engel is not null) return engel;

        if (model.Reason == ReportReason.Other && string.IsNullOrWhiteSpace(model.Description))
            ModelState.AddModelError(nameof(model.Description), "\"Diğer\" seçtiysen ne olduğunu kısaca yaz.");
        if (!ModelState.IsValid)
        {
            model.Item = ilan!;
            return View(model);
        }

        var sonuc = await reportService.CreateAsync(id, ItemViewer.From(User).UserId!, model.Reason!.Value, model.Description);
        TempData[sonuc == ReportCreateResult.Success ? "Basari" : "Hata"] = sonuc switch
        {
            ReportCreateResult.Success => "Şikâyetin görevlilere iletildi. İncelendiğinde sana bildirim gelecek.",
            ReportCreateResult.AlreadyReported => "Bu ilanı daha önce şikâyet ettin; şikâyetin inceleniyor.",
            ReportCreateResult.OwnItem => "Kendi ilanını şikâyet edemezsin.",
            _ => "İlan bulunamadı."
        };
        return Redirect($"/items/{id}");
    }

    // Yalnızca yayındaki, başkasına ait ve daha önce şikâyet edilmemiş ilan.
    private async Task<(Item? Ilan, IActionResult? Engel)> IlanVeEngel(int id)
    {
        var izleyen = ItemViewer.From(User);
        var ilan = await itemService.GetVisibleAsync(id, izleyen);
        if (ilan is null || ilan.Status != ItemStatus.Published) return (null, NotFound());

        if (izleyen.Owns(ilan))
        {
            TempData["Hata"] = "Kendi ilanını şikâyet edemezsin.";
            return (null, Redirect($"/items/{id}"));
        }
        if (await reportService.HasReportedAsync(id, izleyen.UserId!))
        {
            TempData["Hata"] = "Bu ilanı daha önce şikâyet ettin; şikâyetin inceleniyor.";
            return (null, Redirect($"/items/{id}"));
        }
        return (ilan, null);
    }
}

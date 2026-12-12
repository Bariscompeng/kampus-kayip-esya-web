using KampusKayipEsya.Web.Models;
using KampusKayipEsya.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace KampusKayipEsya.Web.ViewComponents;

// Yan menüdeki bekleyen şikâyet rozeti; yalnızca görevli ve admin görür.
public class PendingReportCountViewComponent(IReportService reportService) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        if (!UserClaimsPrincipal.IsInRole(Roles.Gorevli) && !UserClaimsPrincipal.IsInRole(Roles.Admin))
            return Content(string.Empty);

        var sayi = await reportService.CountPendingAsync(HttpContext.RequestAborted);
        return sayi == 0 ? Content(string.Empty) : View(sayi);
    }
}

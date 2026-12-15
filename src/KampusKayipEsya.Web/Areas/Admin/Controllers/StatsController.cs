using KampusKayipEsya.Web.Services;
using KampusKayipEsya.Web.ViewModels.Admin;
using Microsoft.AspNetCore.Mvc;

namespace KampusKayipEsya.Web.Areas.Admin.Controllers;

public class StatsController(IStatsService statsService) : AdminControllerBase
{
    public async Task<IActionResult> Index() =>
        View(new StatsViewModel(await statsService.GetAsync()));
}

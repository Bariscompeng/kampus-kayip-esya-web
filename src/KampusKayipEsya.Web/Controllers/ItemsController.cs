using KampusKayipEsya.Web.Data;
using KampusKayipEsya.Web.Dtos;
using KampusKayipEsya.Web.Models;
using KampusKayipEsya.Web.Models.Enums;
using KampusKayipEsya.Web.Services;
using KampusKayipEsya.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace KampusKayipEsya.Web.Controllers;

[Authorize]
public class ItemsController(AppDbContext context, IItemService itemService, IPhotoService photoService, IClaimService claimService,
    IMatchingService matchingService, IReportService reportService, UserManager<AppUser> userManager) : Controller
{
    private const int ListeSayfaBoyutu = 12;

    // Web liste sayfası; API'deki GET /api/items ile aynı servis metodu (yalnızca yayındaki ilanlar).
    [AllowAnonymous]
    [HttpGet("/items")]
    public async Task<IActionResult> Index(ItemSearchRequest filtre)
    {
        // Adres çubuğuna elle yazılmış hatalı değerler hata yerine varsayılana döner.
        filtre.Page = Math.Max(1, filtre.Page);
        filtre.PageSize = ListeSayfaBoyutu;
        if (filtre.From > filtre.To) (filtre.From, filtre.To) = (filtre.To, filtre.From);

        var sonuc = await itemService.SearchAsync(filtre);

        // asp-for olmadan asp-items seçili değeri işaretlemez; filtre formu seçimi korusun.
        var kategoriler = await KategoriListesi();
        var konumlar = await KonumListesi();
        kategoriler.ForEach(k => k.Selected = k.Value == filtre.CategoryId?.ToString());
        konumlar.ForEach(k => k.Selected = k.Value == filtre.LocationId?.ToString());

        return View(new ItemListViewModel(filtre, sonuc, kategoriler, konumlar));
    }

    public async Task<IActionResult> Create()
    {
        var model = new ItemCreateViewModel { EventDate = DateTime.Today };
        await ListeleriDoldur(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(30_000_000)]
    public async Task<IActionResult> Create(ItemCreateViewModel model)
    {
        foreach (var hata in photoService.Validate(model.Photos))
            ModelState.AddModelError(nameof(model.Photos), hata);

        await ReferanslariKontrolEt(model);

        if (!ModelState.IsValid)
        {
            await ListeleriDoldur(model);
            return View(model);
        }

        var ilan = await itemService.CreateAsync(GirdiOlustur(model), userManager.GetUserId(User)!, model.Photos);

        TempData["Basari"] = "İlanınız alındı. Görevli onayladıktan sonra herkes görebilecek.";
        return RedirectToAction(nameof(Details), new { id = ilan.Id });
    }

    [AllowAnonymous]
    [HttpGet("/items/{id:int}")]
    public async Task<IActionResult> Details(int id)
    {
        var izleyen = ItemViewer.From(User);
        var ilan = await itemService.GetVisibleAsync(id, izleyen);
        if (ilan is null) return NotFound();

        var sahibiMi = izleyen.Owns(ilan);
        ItemClaim? talebim = null;
        var talepSayisi = 0;
        if (ilan.Type == ItemType.Found)
        {
            if (sahibiMi)
                talepSayisi = await claimService.CountActiveForItemAsync(id);
            else if (izleyen.UserId is string kullaniciId)
                talebim = await claimService.GetActiveClaimAsync(id, kullaniciId);
        }

        // Benzer ilanlar yalnızca yayındaki ilanda; kapalı ya da onay bekleyen ilan için öneri anlamsız.
        var eslesmeler = ilan.Status == ItemStatus.Published ? await matchingService.FindMatchesAsync(id) : [];
        var sikayetEtti = izleyen.UserId is string uid && !sahibiMi && await reportService.HasReportedAsync(id, uid);

        return View(new ItemDetailsViewModel(ilan, sahibiMi, sahibiMi || izleyen.IsStaff, ilan.Owner.ShortName, talebim, talepSayisi,
            eslesmeler, sikayetEtti));
    }

    [HttpGet("/profilim")]
    public async Task<IActionResult> Mine(string? sekme)
    {
        var ilanlar = await itemService.GetOwnedAsync(userManager.GetUserId(User)!, null, 1, 1000);
        return View(new MyItemsViewModel(ilanlar.Items, sekme));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var ilan = await SahibiOlunanIlan(id);
        if (ilan is null) return NotFound();
        if (DegistirilemezMi(ilan)) return KapanmisIlanaDon();

        var model = new ItemEditViewModel
        {
            Id = ilan.Id,
            Status = ilan.Status,
            Type = ilan.Type,
            Title = ilan.Title,
            CategoryId = ilan.CategoryId,
            LocationId = ilan.LocationId,
            EventDate = ilan.EventDate,
            Description = ilan.Description,
            VerificationQuestion = ilan.VerificationQuestion,
            ExistingPhotos = ilan.Photos.OrderBy(p => p.Order).ToList()
        };
        await ListeleriDoldur(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(30_000_000)]
    public async Task<IActionResult> Edit(int id, ItemEditViewModel model)
    {
        if (id != model.Id) return BadRequest();

        var ilan = await SahibiOlunanIlan(id);
        if (ilan is null) return NotFound();
        if (DegistirilemezMi(ilan)) return KapanmisIlanaDon();

        var kalanFotoSayisi = ilan.Photos.Count(p => !model.RemovePhotoIds.Contains(p.Id));
        foreach (var hata in photoService.Validate(model.Photos, kalanFotoSayisi))
            ModelState.AddModelError(nameof(model.Photos), hata);

        await ReferanslariKontrolEt(model);

        if (!ModelState.IsValid)
        {
            model.Status = ilan.Status;
            model.ExistingPhotos = ilan.Photos.OrderBy(p => p.Order).ToList();
            await ListeleriDoldur(model);
            return View(model);
        }

        await using (var islem = await context.Database.BeginTransactionAsync())
        {
            var sonuc = await itemService.UpdateAsync(id, GirdiOlustur(model), ItemViewer.From(User));
            if (sonuc != ItemChangeResult.Success) return KapanmisIlanaDon();

            await photoService.DeleteAsync(id, model.RemovePhotoIds);
            if (model.Photos.Count > 0)
                await photoService.SaveAsync(id, model.Photos);
            await islem.CommitAsync();
        }

        TempData["Basari"] = ilan.Status is ItemStatus.Published or ItemStatus.Rejected
            ? "İlanınız güncellendi ve yeniden görevli onayına gönderildi."
            : "İlanınız güncellendi.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Resolve(int id)
    {
        var sonuc = await itemService.MarkResolvedAsync(id, ItemViewer.From(User));
        TempData[sonuc == ItemChangeResult.Success ? "Basari" : "Hata"] = sonuc switch
        {
            ItemChangeResult.Success => "İlan \"Teslim edildi\" olarak kapatıldı.",
            ItemChangeResult.Conflict => "Yalnızca yayındaki bir ilan \"Teslim edildi\" olarak kapatılabilir.",
            _ => "İlan bulunamadı."
        };
        return RedirectToAction(nameof(Mine), new { sekme = sonuc == ItemChangeResult.Success ? MyItemsViewModel.Kapanmis : null });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, string? sekme)
    {
        var sonuc = await itemService.DeleteAsync(id, ItemViewer.From(User));
        TempData[sonuc == ItemChangeResult.Success ? "Basari" : "Hata"] = sonuc switch
        {
            ItemChangeResult.Success => "İlan ve fotoğrafları silindi.",
            ItemChangeResult.Conflict => "Teslim edilmiş ya da arşivlenmiş ilan silinemez.",
            _ => "İlan bulunamadı."
        };
        return RedirectToAction(nameof(Mine), new { sekme });
    }

    private async Task<Item?> SahibiOlunanIlan(int id)
    {
        var izleyen = ItemViewer.From(User);
        var ilan = await itemService.GetVisibleAsync(id, izleyen);
        return ilan is not null && izleyen.Owns(ilan) ? ilan : null;
    }

    private static bool DegistirilemezMi(Item ilan) =>
        ilan.Status is ItemStatus.Resolved or ItemStatus.Archived;

    private IActionResult KapanmisIlanaDon()
    {
        TempData["Hata"] = "Teslim edilmiş ya da arşivlenmiş ilan değiştirilemez.";
        return RedirectToAction(nameof(Mine), new { sekme = MyItemsViewModel.Kapanmis });
    }

    private async Task ReferanslariKontrolEt(ItemCreateViewModel model)
    {
        if (model.CategoryId is int kategoriId && model.LocationId is int konumId)
        {
            foreach (var (alan, hata) in await itemService.ValidateReferencesAsync(kategoriId, konumId))
                ModelState.AddModelError(alan, hata);
        }
    }

    private static ItemInput GirdiOlustur(ItemCreateViewModel model) => new(
        model.Type!.Value,
        model.Title,
        model.Description,
        model.EventDate!.Value,
        model.CategoryId!.Value,
        model.LocationId!.Value,
        model.VerificationQuestion);

    private async Task ListeleriDoldur(ItemCreateViewModel model)
    {
        model.Categories = await KategoriListesi();
        model.Locations = await KonumListesi();
    }

    private async Task<List<SelectListItem>> KategoriListesi() =>
        await context.Categories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new SelectListItem(c.Name, c.Id.ToString()))
            .ToListAsync();

    private async Task<List<SelectListItem>> KonumListesi() =>
        await context.Locations
            .AsNoTracking()
            .OrderBy(l => l.Building).ThenBy(l => l.FloorOrRoom)
            .Select(l => new SelectListItem(l.FloorOrRoom == null ? l.Building : l.Building + ", " + l.FloorOrRoom, l.Id.ToString()))
            .ToListAsync();
}

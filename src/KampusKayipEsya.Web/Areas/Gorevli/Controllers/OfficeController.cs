using KampusKayipEsya.Web.Data;
using KampusKayipEsya.Web.Dtos;
using KampusKayipEsya.Web.Models;
using KampusKayipEsya.Web.Models.Enums;
using KampusKayipEsya.Web.Services;
using KampusKayipEsya.Web.ViewModels;
using KampusKayipEsya.Web.ViewModels.Gorevli;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace KampusKayipEsya.Web.Areas.Gorevli.Controllers;

public class OfficeController(AppDbContext context, IItemService itemService, IOfficeService officeService, IPhotoService photoService) : GorevliControllerBase
{
    private const int SayfaBoyutu = 12;

    public async Task<IActionResult> Index(string? q, int? categoryId, string? durum, int page = 1)
    {
        var filtre = new InventoryFilter(q, categoryId, durum is InventoryFilter.TalepBekleyen or InventoryFilter.TeslimeHazir or InventoryFilter.Talepsiz ? durum : null);
        var kategoriler = await KategoriListesi();
        kategoriler.ForEach(k => k.Selected = k.Value == categoryId?.ToString());

        return View(new InventoryViewModel(filtre,
            await officeService.GetInventoryAsync(filtre, Math.Max(1, page), SayfaBoyutu),
            await officeService.GetSummaryAsync(),
            kategoriler));
    }

    public async Task<IActionResult> Register()
    {
        var model = new ItemCreateViewModel { Type = ItemType.Found, EventDate = DateTime.Today };
        await ListeleriDoldur(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(30_000_000)]
    public async Task<IActionResult> Register(ItemCreateViewModel model)
    {
        model.Type = ItemType.Found;
        ModelState.Clear();
        TryValidateModel(model);

        foreach (var hata in photoService.Validate(model.Photos))
            ModelState.AddModelError(nameof(model.Photos), hata);
        if (model.CategoryId is int kategoriId && model.LocationId is int konumId)
            foreach (var (alan, hata) in await itemService.ValidateReferencesAsync(kategoriId, konumId))
                ModelState.AddModelError(alan, hata);

        if (!ModelState.IsValid)
        {
            await ListeleriDoldur(model);
            return View(model);
        }

        var ilan = await itemService.CreateAtOfficeAsync(
            new ItemInput(ItemType.Found, model.Title, model.Description, model.EventDate!.Value, model.CategoryId!.Value, model.LocationId!.Value, model.VerificationQuestion),
            ItemViewer.From(User).UserId!, model.Photos);

        TempData["Basari"] = $"\"{ilan.Title}\" büro envanterine kaydedildi ve yayına alındı.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Receive(int id)
    {
        var sonuc = await itemService.ReceiveAtOfficeAsync(id, ItemViewer.From(User).UserId!);
        TempData[sonuc == ItemChangeResult.Success ? "Basari" : "Hata"] = sonuc switch
        {
            ItemChangeResult.Success => "Eşya büroya teslim alındı; talepleri artık büro yönetecek.",
            ItemChangeResult.Conflict => "Yalnızca yayındaki ve henüz büroda olmayan bir \"Buldum\" ilanı büroya alınabilir.",
            _ => "İlan bulunamadı."
        };
        return Redirect($"/items/{id}");
    }

    public async Task<IActionResult> Deliver(int id)
    {
        var talep = await officeService.GetDeliverableAsync(id, ItemViewer.From(User));
        if (talep is null) return NotFound();
        return View(new DeliveryFormViewModel { ClaimId = id, Claim = talep });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Deliver(int id, DeliveryFormViewModel model)
    {
        var izleyen = ItemViewer.From(User);
        if (!ModelState.IsValid)
        {
            var talep = await officeService.GetDeliverableAsync(id, izleyen);
            if (talep is null) return NotFound();
            model.Claim = talep;
            return View(model);
        }

        var sonuc = await officeService.DeliverAsync(id, izleyen, model.Note);
        if (sonuc == DeliveryResult.NotFound) return NotFound();
        if (sonuc != DeliveryResult.Success)
        {
            TempData["Hata"] = DeliveryMessages.Hata(sonuc);
            return RedirectToAction(nameof(Index));
        }

        TempData["Basari"] = "Teslim kaydı oluşturuldu; ilan \"Teslim edildi\" olarak kapandı.";
        return RedirectToAction(nameof(Deliveries));
    }

    public async Task<IActionResult> Deliveries(int page = 1) =>
        View(new DeliveriesViewModel(await officeService.GetDeliveriesAsync(Math.Max(1, page), 20)));

    private async Task ListeleriDoldur(ItemCreateViewModel model)
    {
        model.Categories = await KategoriListesi();
        model.Locations = await context.Locations
            .AsNoTracking()
            .OrderBy(l => l.Building).ThenBy(l => l.FloorOrRoom)
            .Select(l => new SelectListItem(l.FloorOrRoom == null ? l.Building : l.Building + ", " + l.FloorOrRoom, l.Id.ToString()))
            .ToListAsync();
    }

    private Task<List<SelectListItem>> KategoriListesi() =>
        context.Categories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new SelectListItem(c.Name, c.Id.ToString()))
            .ToListAsync();
}

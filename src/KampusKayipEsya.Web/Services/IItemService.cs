using KampusKayipEsya.Web.Dtos;
using KampusKayipEsya.Web.Models;
using KampusKayipEsya.Web.Models.Enums;

namespace KampusKayipEsya.Web.Services;

public enum ItemChangeResult
{
    Success,
    NotFound,
    Forbidden,
    Conflict
}

// İlan iş kuralları tek yerde: MVC formu ve /api/items aynı servisi kullanır.
public interface IItemService
{
    Task<PagedResponse<Item>> SearchAsync(ItemSearchRequest request, CancellationToken cancellationToken = default);

    // Görme yetkisi yoksa ilan hiç yokmuş gibi null döner.
    Task<Item?> GetVisibleAsync(int id, ItemViewer viewer, CancellationToken cancellationToken = default);

    // Alan adı → hata mesajı; boşsa kategori ve konum geçerlidir.
    Task<Dictionary<string, string>> ValidateReferencesAsync(int categoryId, int locationId, CancellationToken cancellationToken = default);

    Task<Item> CreateAsync(ItemInput input, string ownerId, IReadOnlyCollection<IFormFile>? photos = null, CancellationToken cancellationToken = default);

    Task<ItemChangeResult> UpdateAsync(int id, ItemInput input, ItemViewer viewer, CancellationToken cancellationToken = default);

    Task<ItemChangeResult> DeleteAsync(int id, ItemViewer viewer, CancellationToken cancellationToken = default);

    Task<PagedResponse<Item>> GetOwnedAsync(string ownerId, ItemStatus? status, int page, int pageSize, CancellationToken cancellationToken = default);

    Task<ItemChangeResult> MarkResolvedAsync(int id, ItemViewer viewer, CancellationToken cancellationToken = default);

    Task<Item> CreateAtOfficeAsync(ItemInput input, string staffId, IReadOnlyCollection<IFormFile>? photos = null, CancellationToken cancellationToken = default);

    Task<ItemChangeResult> ReceiveAtOfficeAsync(int id, string staffId, CancellationToken cancellationToken = default);

    // Görevli onay kuyruğu: en eski bekleyen ilan önce.
    Task<PagedResponse<Item>> GetPendingAsync(int page, int pageSize, CancellationToken cancellationToken = default);

    Task<int> CountPendingAsync(CancellationToken cancellationToken = default);

    // Yalnızca Pending ilan onaylanır/reddedilir; değilse Conflict.
    Task<ItemChangeResult> ApproveAsync(int id, string staffId, CancellationToken cancellationToken = default);

    Task<ItemChangeResult> RejectAsync(int id, string staffId, string reason, CancellationToken cancellationToken = default);

    // Benzer ilanlar (iskelet): aynı kategoride, karşı türde (Kayıp ↔ Buldum), yayındaki ilanlar;
    // olay tarihi ±30 gün, en yakın tarih önce. 7. haftada metin benzerliği ve bina eklenecek.
    Task<IReadOnlyList<Item>> GetMatchesAsync(Item item, int take = 10, CancellationToken cancellationToken = default);

    Task<PhotoChangeResult> AddPhotosAsync(int id, IReadOnlyCollection<IFormFile> photos, ItemViewer viewer, CancellationToken cancellationToken = default);
}

public record PhotoChangeResult(ItemChangeResult Result, IReadOnlyList<string> Errors);

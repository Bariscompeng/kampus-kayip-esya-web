using KampusKayipEsya.Web.Models;

namespace KampusKayipEsya.Web.Services;

public record ItemMatch(Item Item, int Score);

// Benzer ilan önerileri: detay sayfası, GET /api/items/{id}/matches ve yayına girişteki bildirim aynı servisi kullanır.
public interface IMatchingService
{
    // Aday: karşı tür, yayında, aynı kategori, olay tarihi ±14 gün, başka kişinin ilanı. Puanı eşiğin altındakiler dönmez; en yüksek puan önce.
    Task<IReadOnlyList<ItemMatch>> FindMatchesAsync(int itemId, int take = 5, CancellationToken cancellationToken = default);

    // İlan yayına girince çağrılır: puanı bildirim eşiğinin üstündeki eşleşmelerin sahiplerine haber verir.
    Task NotifyMatchesAsync(int itemId, CancellationToken cancellationToken = default);
}

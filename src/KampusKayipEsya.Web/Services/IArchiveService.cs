using KampusKayipEsya.Web.Models;

namespace KampusKayipEsya.Web.Services;

public interface IArchiveService
{
    // Kurala uyan ilanlar, en eskisi önce (admin sayfasındaki önizleme).
    Task<IReadOnlyList<Item>> GetCandidatesAsync(int days, int take, CancellationToken cancellationToken = default);

    Task<int> CountCandidatesAsync(int days, CancellationToken cancellationToken = default);

    // Kurala uyan ilanları arşivler, sahiplerine bildirir; arşivlenen ilan sayısını döner.
    Task<int> ArchiveOldItemsAsync(int days, CancellationToken cancellationToken = default);
}

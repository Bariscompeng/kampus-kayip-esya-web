using KampusKayipEsya.Web.Dtos;

namespace KampusKayipEsya.Web.Services;

// Geçici uygulama: Messages tablosu gelene kadar geçmiş boş, okunmamış sayısı sıfır.
public class NullMessageService : IMessageService
{
    public Task<IReadOnlyList<MessageDto>> GetHistoryAsync(int claimId, DateTime? before, int take, CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<MessageDto>>([]);

    public Task<IReadOnlyDictionary<int, ConversationSummary>> GetSummariesAsync(IReadOnlyCollection<int> claimIds, string userId, CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyDictionary<int, ConversationSummary>>(new Dictionary<int, ConversationSummary>());

    public Task MarkReadAsync(int claimId, string userId, CancellationToken cancellationToken = default) => Task.CompletedTask;

    public Task<int> CountUnreadAsync(string userId, CancellationToken cancellationToken = default) => Task.FromResult(0);
}

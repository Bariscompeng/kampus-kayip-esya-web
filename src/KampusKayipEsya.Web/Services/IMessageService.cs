using KampusKayipEsya.Web.Dtos;

namespace KampusKayipEsya.Web.Services;

// Mesaj kayıtları 6. haftada Barış'ın Messages tablosuyla gerçek uygulamaya kavuşacak.
// Mesajlar sayfası şimdiden bu arayüzü kullanır; o güne kadar NullMessageService boş döner.
// Erişim kontrolü (talep onaylı mı, kullanıcı tarafı mı) çağıran tarafta: IClaimService.GetConversationAsync.
public interface IMessageService
{
    // En yeniden eskiye değil, eskiden yeniye sıralı; before verilirse o andan önceki en fazla take mesaj.
    Task<IReadOnlyList<MessageDto>> GetHistoryAsync(int claimId, DateTime? before, int take, CancellationToken cancellationToken = default);

    Task<IReadOnlyDictionary<int, ConversationSummary>> GetSummariesAsync(IReadOnlyCollection<int> claimIds, string userId, CancellationToken cancellationToken = default);

    // Karşı tarafın bu sohbetteki mesajlarını okundu işaretler.
    Task MarkReadAsync(int claimId, string userId, CancellationToken cancellationToken = default);

    Task<int> CountUnreadAsync(string userId, CancellationToken cancellationToken = default);

    Task<MessageDto> SendAsync(int claimId, string senderId, string text, CancellationToken cancellationToken = default);
}

using System.ComponentModel.DataAnnotations;

namespace KampusKayipEsya.Web.Dtos;

// Biçim docs/API.md → SignalR hub → ReceiveMessage ile aynı; geçmiş ve anlık mesaj aynı nesneyle çizilir.
public record MessageDto(int Id, int ClaimId, string SenderId, string SenderName, string Text, DateTime SentAt);

// Sohbet listesindeki satır için son mesaj önizlemesi ve okunmamış sayısı.
public record ConversationSummary(int ClaimId, string? LastText, DateTime? LastSentAt, bool LastIsMine, int UnreadCount);

public class MessageHistoryRequest
{
    public DateTime? Before { get; set; }

    [Range(1, 100, ErrorMessage = "take {1}–{2} arasında olmalıdır.")]
    public int Take { get; set; } = 50;
}

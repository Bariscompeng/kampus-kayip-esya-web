namespace KampusKayipEsya.Web.Models;

public class ChatMessage
{
    public const int MetinEnFazla = 1000;

    public int Id { get; set; }

    public int ClaimId { get; set; }
    public ItemClaim Claim { get; set; } = null!;

    public string SenderId { get; set; } = string.Empty;
    public AppUser Sender { get; set; } = null!;

    public string Text { get; set; } = string.Empty;
    public DateTime SentAt { get; set; } = DateTime.UtcNow;
    public DateTime? ReadAt { get; set; }
}

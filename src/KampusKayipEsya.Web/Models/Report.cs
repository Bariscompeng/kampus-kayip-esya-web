using KampusKayipEsya.Web.Models.Enums;

namespace KampusKayipEsya.Web.Models;

// Bir ilan hakkında kötüye kullanım şikâyeti. Kişi başı ilan başına bir şikâyet (benzersiz indeks).
public class Report
{
    public const int AciklamaEnFazla = 500;

    public int Id { get; set; }

    public int ItemId { get; set; }
    public Item Item { get; set; } = null!;

    public string ReporterId { get; set; } = string.Empty;
    public AppUser Reporter { get; set; } = null!;

    public ReportReason Reason { get; set; }
    public string? Description { get; set; }

    public ReportStatus Status { get; set; } = ReportStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public string? ReviewedById { get; set; }
    public AppUser? ReviewedBy { get; set; }
    public DateTime? ReviewedAt { get; set; }
}

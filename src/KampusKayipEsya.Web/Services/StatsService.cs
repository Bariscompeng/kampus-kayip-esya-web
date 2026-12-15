using KampusKayipEsya.Web.Data;
using KampusKayipEsya.Web.Models;
using KampusKayipEsya.Web.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace KampusKayipEsya.Web.Services;

public record StatPoint(string Label, int Value);

public record WeekPoint(DateTime WeekStart, int Lost, int Found);

public record StatsSummary(
    int ActiveUsers,
    int PublishedItems,
    int DeliveredLast30Days,
    double? AvgDaysToDelivery,
    IReadOnlyList<WeekPoint> Weekly,
    IReadOnlyList<StatPoint> ByStatus,
    IReadOnlyList<StatPoint> ByCategory,
    IReadOnlyList<StatPoint> TopLocations,
    IReadOnlyList<StatPoint> ClaimOutcomes);

public interface IStatsService
{
    Task<StatsSummary> GetAsync(CancellationToken cancellationToken = default);
}

public class StatsService(AppDbContext context) : IStatsService
{
    public const int HaftaSayisi = 12;

    public async Task<StatsSummary> GetAsync(CancellationToken cancellationToken = default)
    {
        var simdi = DateTimeOffset.UtcNow;
        var aktifKullanici = await context.Users.CountAsync(u => u.LockoutEnd == null || u.LockoutEnd <= simdi, cancellationToken);
        var yayinda = await context.Items.CountAsync(i => i.Status == ItemStatus.Published, cancellationToken);
        var otuzGun = DateTime.UtcNow.AddDays(-30);
        var teslim30 = await context.Claims.CountAsync(c => c.DeliveredAt >= otuzGun, cancellationToken);

        var teslimSureleri = await context.Claims
            .Where(c => c.DeliveredAt != null)
            .Select(c => new { c.DeliveredAt, c.Item.CreatedAt })
            .ToListAsync(cancellationToken);
        double? ortalamaGun = teslimSureleri.Count == 0
            ? null
            : Math.Round(teslimSureleri.Average(t => (t.DeliveredAt!.Value - t.CreatedAt).TotalDays), 1);

        var buHafta = HaftaBasi(DateTime.Today);
        var ilkHafta = buHafta.AddDays(-7 * (HaftaSayisi - 1));
        var ilkHaftaUtc = DateTime.SpecifyKind(ilkHafta, DateTimeKind.Local).ToUniversalTime();
        var yeniIlanlar = await context.Items
            .Where(i => i.CreatedAt >= ilkHaftaUtc)
            .Select(i => new { i.CreatedAt, i.Type })
            .ToListAsync(cancellationToken);
        var haftalik = Enumerable.Range(0, HaftaSayisi)
            .Select(n => ilkHafta.AddDays(7 * n))
            .Select(h => new WeekPoint(h,
                yeniIlanlar.Count(i => i.Type == ItemType.Lost && HaftaBasi(Yerel(i.CreatedAt)) == h),
                yeniIlanlar.Count(i => i.Type == ItemType.Found && HaftaBasi(Yerel(i.CreatedAt)) == h)))
            .ToList();

        var durumlar = await context.Items.GroupBy(i => i.Status).Select(g => new { g.Key, Sayi = g.Count() }).ToListAsync(cancellationToken);
        var durumSirasi = new[] { ItemStatus.Published, ItemStatus.Pending, ItemStatus.Resolved, ItemStatus.Rejected, ItemStatus.Archived };
        var byStatus = durumSirasi
            .Select(d => new StatPoint(d.ToTurkish(), durumlar.FirstOrDefault(x => x.Key == d)?.Sayi ?? 0))
            .ToList();

        var byCategory = await context.Categories
            .Select(c => new { c.Name, Sayi = c.Items.Count() })
            .OrderByDescending(x => x.Sayi).ThenBy(x => x.Name)
            .ToListAsync(cancellationToken);

        var topLocations = await context.Locations
            .Select(l => new { Ad = l.FloorOrRoom == null ? l.Building : l.Building + ", " + l.FloorOrRoom, Sayi = l.Items.Count() })
            .Where(x => x.Sayi > 0)
            .OrderByDescending(x => x.Sayi).ThenBy(x => x.Ad)
            .Take(5)
            .ToListAsync(cancellationToken);

        var talepler = await context.Claims
            .GroupBy(c => new { c.Status, Teslim = c.DeliveredAt != null })
            .Select(g => new { g.Key.Status, g.Key.Teslim, Sayi = g.Count() })
            .ToListAsync(cancellationToken);
        int Say(ClaimStatus durum, bool? teslim = null) =>
            talepler.Where(t => t.Status == durum && (teslim is null || t.Teslim == teslim)).Sum(t => t.Sayi);
        var claimOutcomes = new List<StatPoint>
        {
            new("Yanıt bekliyor", Say(ClaimStatus.Pending)),
            new("Onaylandı, teslim bekliyor", Say(ClaimStatus.Approved, false)),
            new("Teslim edildi", Say(ClaimStatus.Approved, true)),
            new("Reddedildi", Say(ClaimStatus.Rejected)),
            new("Geri çekildi", Say(ClaimStatus.Cancelled))
        };

        return new StatsSummary(aktifKullanici, yayinda, teslim30, ortalamaGun, haftalik, byStatus,
            byCategory.Select(c => new StatPoint(c.Name, c.Sayi)).ToList(),
            topLocations.Select(l => new StatPoint(l.Ad, l.Sayi)).ToList(),
            claimOutcomes);
    }

    private static DateTime Yerel(DateTime utc) => DateTime.SpecifyKind(utc, DateTimeKind.Utc).ToLocalTime();

    private static DateTime HaftaBasi(DateTime gun)
    {
        var fark = ((int)gun.DayOfWeek + 6) % 7;
        return gun.Date.AddDays(-fark);
    }
}

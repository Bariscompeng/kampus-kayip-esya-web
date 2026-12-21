using KampusKayipEsya.Web.Data;
using KampusKayipEsya.Web.Dtos;
using KampusKayipEsya.Web.Models;
using KampusKayipEsya.Web.Models.Enums;
using KampusKayipEsya.Web.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace KampusKayipEsya.Tests;

public sealed class TestVeritabani : IDisposable
{
    private readonly SqliteConnection baglanti;

    public TestVeritabani()
    {
        baglanti = new SqliteConnection("DataSource=:memory:");
        baglanti.Open();
        using var context = Yeni();
        context.Database.EnsureCreated();
        context.Users.AddRange(Kullanici(Sahip), Kullanici(TalepEden), Kullanici(Baskasi), Kullanici(Gorevli));
        context.SaveChanges();
    }

    public const string Sahip = "sahip";
    public const string TalepEden = "talep-eden";
    public const string Baskasi = "baskasi";
    public const string Gorevli = "gorevli";

    public static readonly ItemViewer SahipGozu = new(Sahip, false);
    public static readonly ItemViewer BaskasiGozu = new(Baskasi, false);
    public static readonly ItemViewer GorevliGozu = new(Gorevli, true);

    public SahteBildirim Bildirimler { get; } = new();

    public AppDbContext Yeni() => new(new DbContextOptionsBuilder<AppDbContext>().UseSqlite(baglanti).Options);

    public ClaimService TalepServisi(AppDbContext context) => new(context, Bildirimler);

    public OfficeService BuroServisi(AppDbContext context) => new(context, Bildirimler);

    public int Ilan(ItemType tur = ItemType.Found, ItemStatus durum = ItemStatus.Published, bool buroda = false, string? sahip = null)
    {
        using var context = Yeni();
        var ilan = new Item
        {
            Type = tur,
            Title = "Siyah cüzdan",
            Description = "Kütüphanede bulundu.",
            EventDate = DateTime.Today,
            Status = durum,
            VerificationQuestion = tur == ItemType.Found ? "Rengi ne?" : null,
            IsAtOffice = buroda,
            CategoryId = 1,
            LocationId = 1,
            OwnerId = sahip ?? (buroda ? Gorevli : Sahip),
            ApprovedById = durum == ItemStatus.Pending ? null : Gorevli,
            ApprovedAt = durum == ItemStatus.Pending ? null : DateTime.UtcNow
        };
        context.Items.Add(ilan);
        context.SaveChanges();
        return ilan.Id;
    }

    public int Talep(int ilanId, string talepEden, ClaimStatus durum = ClaimStatus.Pending)
    {
        using var context = Yeni();
        var talep = new ItemClaim { ItemId = ilanId, ClaimantId = talepEden, VerificationAnswer = "Siyah", Status = durum };
        context.Claims.Add(talep);
        context.SaveChanges();
        return talep.Id;
    }

    private static AppUser Kullanici(string id) => new()
    {
        Id = id,
        UserName = id + "@ankara.edu.tr",
        NormalizedUserName = (id + "@ankara.edu.tr").ToUpperInvariant(),
        Email = id + "@ankara.edu.tr",
        NormalizedEmail = (id + "@ankara.edu.tr").ToUpperInvariant(),
        FullName = id,
        StudentNo = "2329" + id.Length.ToString("0000"),
        SecurityStamp = Guid.NewGuid().ToString()
    };

    public void Dispose() => baglanti.Dispose();
}

public sealed class SahteBildirim : INotificationService
{
    public List<(string UserId, NotificationType Type)> Gonderilenler { get; } = [];

    public Task CreateAsync(string userId, NotificationType type, string content, string? linkUrl, CancellationToken cancellationToken = default)
    {
        Gonderilenler.Add((userId, type));
        return Task.CompletedTask;
    }

    public Task<PagedResponse<NotificationDto>> GetPageAsync(string userId, int page, int pageSize, CancellationToken cancellationToken = default) =>
        throw new NotSupportedException();

    public Task<int> CountUnreadAsync(string userId, CancellationToken cancellationToken = default) => throw new NotSupportedException();

    public Task<NotificationDto?> MarkReadAsync(int id, string userId, CancellationToken cancellationToken = default) => throw new NotSupportedException();

    public Task<int> MarkAllReadAsync(string userId, CancellationToken cancellationToken = default) => throw new NotSupportedException();
}

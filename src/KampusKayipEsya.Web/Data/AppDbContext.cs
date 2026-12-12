using KampusKayipEsya.Web.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace KampusKayipEsya.Web.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<AppUser>(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Location> Locations => Set<Location>();
    public DbSet<Item> Items => Set<Item>();
    public DbSet<ItemPhoto> ItemPhotos => Set<ItemPhoto>();
    public DbSet<ItemClaim> Claims => Set<ItemClaim>();
    public DbSet<ChatMessage> Messages => Set<ChatMessage>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<Report> Reports => Set<Report>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<AppUser>(e =>
        {
            e.Property(u => u.FullName).HasMaxLength(100).IsRequired();
            e.Property(u => u.StudentNo).HasMaxLength(20);
            e.Property(u => u.ProfilePhotoUrl).HasMaxLength(300);
        });

        builder.Entity<Category>(e =>
        {
            e.Property(c => c.Name).HasMaxLength(50).IsRequired();
            e.Property(c => c.Icon).HasMaxLength(50);
            e.HasIndex(c => c.Name).IsUnique();
        });

        builder.Entity<Location>(e =>
        {
            e.Property(l => l.Building).HasMaxLength(100).IsRequired();
            e.Property(l => l.FloorOrRoom).HasMaxLength(100);
        });

        builder.Entity<Item>(e =>
        {
            e.Property(i => i.Title).HasMaxLength(100).IsRequired();
            e.Property(i => i.Description).HasMaxLength(2000).IsRequired();
            e.Property(i => i.VerificationQuestion).HasMaxLength(300);
            e.Property(i => i.RejectionReason).HasMaxLength(500);
            e.Property(i => i.Type).HasConversion<string>().HasMaxLength(20);
            e.Property(i => i.Status).HasConversion<string>().HasMaxLength(20);

            e.HasOne(i => i.Category).WithMany(c => c.Items)
                .HasForeignKey(i => i.CategoryId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(i => i.Location).WithMany(l => l.Items)
                .HasForeignKey(i => i.LocationId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(i => i.Owner).WithMany(u => u.Items)
                .HasForeignKey(i => i.OwnerId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(i => i.ApprovedBy).WithMany()
                .HasForeignKey(i => i.ApprovedById).OnDelete(DeleteBehavior.Restrict);

            e.HasIndex(i => new { i.Status, i.Type, i.EventDate });
            e.HasIndex(i => new { i.IsAtOffice, i.Status });
        });

        builder.Entity<ItemPhoto>(e =>
        {
            e.Property(p => p.Path).HasMaxLength(300).IsRequired();
            e.HasOne(p => p.Item).WithMany(i => i.Photos)
                .HasForeignKey(p => p.ItemId).OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(p => new { p.ItemId, p.Order });
        });

        builder.Entity<ItemClaim>(e =>
        {
            e.Property(c => c.VerificationAnswer).HasMaxLength(300).IsRequired();
            e.Property(c => c.Message).HasMaxLength(500);
            e.Property(c => c.Status).HasConversion<string>().HasMaxLength(20);

            e.HasOne(c => c.Item).WithMany(i => i.Claims)
                .HasForeignKey(c => c.ItemId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(c => c.Claimant).WithMany()
                .HasForeignKey(c => c.ClaimantId).OnDelete(DeleteBehavior.Restrict);

            e.HasIndex(c => new { c.ItemId, c.ClaimantId })
                .IsUnique()
                .HasFilter("[Status] <> 'Cancelled'");
            e.HasIndex(c => new { c.ClaimantId, c.CreatedAt });

            e.Property(c => c.DeliveryNote).HasMaxLength(500);
            e.HasOne(c => c.DeliveredBy).WithMany()
                .HasForeignKey(c => c.DeliveredById).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(c => c.DeliveredAt);
        });

        builder.Entity<ChatMessage>(e =>
        {
            e.Property(m => m.Text).HasMaxLength(ChatMessage.MetinEnFazla).IsRequired();

            e.HasOne(m => m.Claim).WithMany()
                .HasForeignKey(m => m.ClaimId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(m => m.Sender).WithMany()
                .HasForeignKey(m => m.SenderId).OnDelete(DeleteBehavior.Restrict);

            e.HasIndex(m => new { m.ClaimId, m.SentAt });
        });

        builder.Entity<Notification>(e =>
        {
            e.Property(n => n.Type).HasConversion<string>().HasMaxLength(30);
            e.Property(n => n.Content).HasMaxLength(300).IsRequired();
            e.Property(n => n.LinkUrl).HasMaxLength(300);

            e.HasOne(n => n.User).WithMany()
                .HasForeignKey(n => n.UserId).OnDelete(DeleteBehavior.Cascade);

            e.HasIndex(n => new { n.UserId, n.CreatedAt });
        });

        builder.Entity<Report>(e =>
        {
            e.Property(r => r.Description).HasMaxLength(Report.AciklamaEnFazla);
            e.Property(r => r.Reason).HasConversion<string>().HasMaxLength(30);
            e.Property(r => r.Status).HasConversion<string>().HasMaxLength(20);

            e.HasOne(r => r.Item).WithMany()
                .HasForeignKey(r => r.ItemId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(r => r.Reporter).WithMany()
                .HasForeignKey(r => r.ReporterId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(r => r.ReviewedBy).WithMany()
                .HasForeignKey(r => r.ReviewedById).OnDelete(DeleteBehavior.Restrict);

            e.HasIndex(r => new { r.ItemId, r.ReporterId }).IsUnique();
            e.HasIndex(r => new { r.Status, r.CreatedAt });
        });

        SeedData.Apply(builder);
    }
}

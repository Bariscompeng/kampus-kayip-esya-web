using KampusKayipEsya.Web.Models;
using KampusKayipEsya.Web.Models.Enums;
using KampusKayipEsya.Web.Services;

namespace KampusKayipEsya.Tests;

// Arşiv kuralı: yayında, sınırdan eski, büroda değil, yanıt bekleyen ya da onaylı talebi yok.
public class ArchiveRuleTests
{
    private static readonly DateTime Sinir = new(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc);
    private static readonly Func<Item, bool> Kural = ArchiveService.Arsivlenebilir(Sinir).Compile();

    private static Item Ilan(ItemStatus durum = ItemStatus.Published, int gun = -1, bool buroda = false, params ClaimStatus[] talepler) => new()
    {
        Status = durum,
        IsAtOffice = buroda,
        CreatedAt = Sinir.AddDays(-60),
        ApprovedAt = Sinir.AddDays(gun),
        Claims = talepler.Select(t => new ItemClaim { Status = t }).ToList()
    };

    [Fact]
    public void EskiVeTalepsizYayindakiIlan_Arsivlenir() => Assert.True(Kural(Ilan()));

    [Fact]
    public void SureYayinaGiristenSayilir_OlusturmadanDegil() => Assert.False(Kural(Ilan(gun: 1)));

    [Theory]
    [InlineData(ItemStatus.Pending)]
    [InlineData(ItemStatus.Rejected)]
    [InlineData(ItemStatus.Resolved)]
    [InlineData(ItemStatus.Archived)]
    public void YayindaOlmayan_Arsivlenmez(ItemStatus durum) => Assert.False(Kural(Ilan(durum)));

    [Fact]
    public void BurodakiEsya_Arsivlenmez() => Assert.False(Kural(Ilan(buroda: true)));

    [Theory]
    [InlineData(ClaimStatus.Pending, false)]
    [InlineData(ClaimStatus.Approved, false)]
    [InlineData(ClaimStatus.Rejected, true)]
    [InlineData(ClaimStatus.Cancelled, true)]
    public void AktifTalepArsivlemeyiEngeller(ClaimStatus talep, bool beklenen) => Assert.Equal(beklenen, Kural(Ilan(talepler: talep)));
}

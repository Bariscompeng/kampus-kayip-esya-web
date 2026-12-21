using KampusKayipEsya.Web.Models;
using KampusKayipEsya.Web.Models.Enums;
using KampusKayipEsya.Web.Services;
using Microsoft.EntityFrameworkCore;

namespace KampusKayipEsya.Tests;

public sealed class DeliveryTests : IDisposable
{
    private readonly TestVeritabani db = new();

    public void Dispose() => db.Dispose();

    private async Task<DeliveryResult> TeslimEt(int talepId, ItemViewer kim, string? not = null)
    {
        using var context = db.Yeni();
        return await db.BuroServisi(context).DeliverAsync(talepId, kim, not);
    }

    [Fact]
    public async Task GorevliOnayliTalebiTeslimEder_KayitTamOlusur()
    {
        var ilan = db.Ilan(buroda: true);
        var talep = db.Talep(ilan, TestVeritabani.TalepEden, ClaimStatus.Approved);
        var bekleyen = db.Talep(ilan, TestVeritabani.Baskasi);
        var once = DateTime.UtcNow.AddSeconds(-1);

        Assert.Equal(DeliveryResult.Success, await TeslimEt(talep, TestVeritabani.GorevliGozu, "  Kimlik görüldü.  "));

        using var context = db.Yeni();
        var kayit = await context.Claims.Include(c => c.Item).AsNoTracking().SingleAsync(c => c.Id == talep);
        Assert.Equal(ItemStatus.Resolved, kayit.Item.Status);
        Assert.NotNull(kayit.DeliveredAt);
        Assert.True(kayit.DeliveredAt >= once);
        Assert.Equal(TestVeritabani.Gorevli, kayit.DeliveredById);
        Assert.Equal("Kimlik görüldü.", kayit.DeliveryNote);
        Assert.Equal(ClaimStatus.Rejected, (await context.Claims.AsNoTracking().SingleAsync(c => c.Id == bekleyen)).Status);
        Assert.Contains((TestVeritabani.TalepEden, NotificationType.ItemDelivered), db.Bildirimler.Gonderilenler);
        Assert.Contains((TestVeritabani.Baskasi, NotificationType.ClaimRejected), db.Bildirimler.Gonderilenler);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("   ")]
    public async Task BosNot_KaydedilmezNullOlur(string? not)
    {
        var talep = db.Talep(db.Ilan(buroda: true), TestVeritabani.TalepEden, ClaimStatus.Approved);

        await TeslimEt(talep, TestVeritabani.GorevliGozu, not);

        using var context = db.Yeni();
        Assert.Null((await context.Claims.AsNoTracking().SingleAsync(c => c.Id == talep)).DeliveryNote);
    }

    [Fact]
    public async Task AyniTalepIkinciKezTeslimEdilemez()
    {
        var talep = db.Talep(db.Ilan(buroda: true), TestVeritabani.TalepEden, ClaimStatus.Approved);
        await TeslimEt(talep, TestVeritabani.GorevliGozu);

        Assert.Equal(DeliveryResult.AlreadyDelivered, await TeslimEt(talep, TestVeritabani.GorevliGozu));
    }

    [Theory]
    [InlineData(ClaimStatus.Pending)]
    [InlineData(ClaimStatus.Rejected)]
    [InlineData(ClaimStatus.Cancelled)]
    public async Task OnaylanmamisTalepTeslimEdilemez(ClaimStatus durum)
    {
        var talep = db.Talep(db.Ilan(buroda: true), TestVeritabani.TalepEden, durum);

        Assert.Equal(DeliveryResult.NotApproved, await TeslimEt(talep, TestVeritabani.GorevliGozu));
        using var context = db.Yeni();
        Assert.Equal(ItemStatus.Published, (await context.Items.AsNoTracking().SingleAsync()).Status);
    }

    [Fact]
    public async Task OgrenciBuroEsyasiniTeslimEdemez()
    {
        var talep = db.Talep(db.Ilan(buroda: true), TestVeritabani.TalepEden, ClaimStatus.Approved);

        Assert.Equal(DeliveryResult.NotFound, await TeslimEt(talep, TestVeritabani.BaskasiGozu));
        Assert.Equal(DeliveryResult.NotFound, await TeslimEt(talep, new ItemViewer(TestVeritabani.TalepEden, false)));
        Assert.Empty(db.Bildirimler.Gonderilenler);
    }

    [Fact]
    public async Task YayindanKalkmisIlandaTeslimYapilmaz()
    {
        var ilan = db.Ilan(buroda: true);
        var talep = db.Talep(ilan, TestVeritabani.TalepEden, ClaimStatus.Approved);
        using (var context = db.Yeni())
            await context.Items.Where(i => i.Id == ilan).ExecuteUpdateAsync(s => s.SetProperty(i => i.Status, ItemStatus.Rejected));

        Assert.Equal(DeliveryResult.ItemNotPublished, await TeslimEt(talep, TestVeritabani.GorevliGozu));
    }

    [Fact]
    public async Task OlmayanTalep_Bulunamaz() =>
        Assert.Equal(DeliveryResult.NotFound, await TeslimEt(9999, TestVeritabani.GorevliGozu));

    [Fact]
    public async Task TeslimKayitlarindaYalnizcaBuroEsyalariGorunur()
    {
        var buro = db.Talep(db.Ilan(buroda: true), TestVeritabani.TalepEden, ClaimStatus.Approved);
        await TeslimEt(buro, TestVeritabani.GorevliGozu);
        var elden = db.Talep(db.Ilan(), TestVeritabani.TalepEden, ClaimStatus.Approved);
        using (var context = db.Yeni())
            await context.Claims.Where(c => c.Id == elden).ExecuteUpdateAsync(s => s.SetProperty(c => c.DeliveredAt, DateTime.UtcNow));

        using var okuma = db.Yeni();
        var sayfa = await db.BuroServisi(okuma).GetDeliveriesAsync(1, 20);
        Assert.Equal(1, sayfa.TotalCount);
        Assert.Equal(buro, sayfa.Items[0].Id);
    }
}

using KampusKayipEsya.Web.Models;
using KampusKayipEsya.Web.Models.Enums;
using KampusKayipEsya.Web.Services;
using Microsoft.EntityFrameworkCore;

namespace KampusKayipEsya.Tests;

public sealed class ClaimRuleTests : IDisposable
{
    private readonly TestVeritabani db = new();
    private static readonly ClaimInput Cevap = new("Siyah", null);

    public void Dispose() => db.Dispose();

    private async Task<ClaimCreateResult> TalepAc(int ilanId, string kim)
    {
        using var context = db.Yeni();
        return (await db.TalepServisi(context).CreateAsync(ilanId, kim, Cevap)).Result;
    }

    private ClaimStatus Durum(int talepId)
    {
        using var context = db.Yeni();
        return context.Claims.AsNoTracking().Single(c => c.Id == talepId).Status;
    }

    [Fact]
    public async Task YayindakiBulunduIlanina_TalepAcilir_VeSahibineBildirimGider()
    {
        var ilan = db.Ilan();

        Assert.Equal(ClaimCreateResult.Success, await TalepAc(ilan, TestVeritabani.TalepEden));
        Assert.Contains((TestVeritabani.Sahip, NotificationType.ClaimReceived), db.Bildirimler.Gonderilenler);
    }

    [Fact]
    public async Task KendiIlaninaTalepAcilamaz()
    {
        var ilan = db.Ilan();

        Assert.Equal(ClaimCreateResult.OwnItem, await TalepAc(ilan, TestVeritabani.Sahip));
        Assert.Empty(db.Bildirimler.Gonderilenler);
    }

    [Fact]
    public async Task AyniIlanaIkinciTalepAcilamaz()
    {
        var ilan = db.Ilan();
        await TalepAc(ilan, TestVeritabani.TalepEden);

        Assert.Equal(ClaimCreateResult.AlreadyClaimed, await TalepAc(ilan, TestVeritabani.TalepEden));
        using var context = db.Yeni();
        Assert.Equal(1, await context.Claims.CountAsync());
    }

    [Theory]
    [InlineData(ClaimStatus.Approved)]
    [InlineData(ClaimStatus.Rejected)]
    public async Task SonuclananTalepVarken_YenisiAcilamaz(ClaimStatus durum)
    {
        var ilan = db.Ilan();
        db.Talep(ilan, TestVeritabani.TalepEden, durum);

        Assert.Equal(ClaimCreateResult.AlreadyClaimed, await TalepAc(ilan, TestVeritabani.TalepEden));
    }

    [Fact]
    public async Task GeriCekilenTalepten_SonraYenidenTalepAcilir()
    {
        var ilan = db.Ilan();
        db.Talep(ilan, TestVeritabani.TalepEden, ClaimStatus.Cancelled);

        Assert.Equal(ClaimCreateResult.Success, await TalepAc(ilan, TestVeritabani.TalepEden));
    }

    [Fact]
    public void VeritabaniIndeksi_AyniKisininIkinciAcikTalebiniEngeller()
    {
        var ilan = db.Ilan();
        db.Talep(ilan, TestVeritabani.TalepEden);

        Assert.Throws<DbUpdateException>(() => db.Talep(ilan, TestVeritabani.TalepEden));
    }

    [Fact]
    public async Task KayipIlanina_TalepAcilamaz() =>
        Assert.Equal(ClaimCreateResult.NotFound, await TalepAc(db.Ilan(ItemType.Lost), TestVeritabani.TalepEden));

    [Theory]
    [InlineData(ItemStatus.Pending)]
    [InlineData(ItemStatus.Rejected)]
    [InlineData(ItemStatus.Resolved)]
    [InlineData(ItemStatus.Archived)]
    public async Task YayindaOlmayanIlana_TalepAcilamaz(ItemStatus durum) =>
        Assert.Equal(ClaimCreateResult.NotFound, await TalepAc(db.Ilan(durum: durum), TestVeritabani.TalepEden));

    [Fact]
    public async Task IlanSahibi_TalebiOnaylar_VeTalepEdeneBildirimGider()
    {
        var talep = db.Talep(db.Ilan(), TestVeritabani.TalepEden);

        using var context = db.Yeni();
        Assert.Equal(ClaimDecisionResult.Success, await db.TalepServisi(context).ApproveAsync(talep, TestVeritabani.SahipGozu));
        Assert.Equal(ClaimStatus.Approved, Durum(talep));
        Assert.Contains((TestVeritabani.TalepEden, NotificationType.ClaimApproved), db.Bildirimler.Gonderilenler);
    }

    [Fact]
    public async Task BaskasininIlanindakiTalebi_OnaylayamazVeReddedemez()
    {
        var talep = db.Talep(db.Ilan(), TestVeritabani.TalepEden);

        using var context = db.Yeni();
        var servis = db.TalepServisi(context);
        Assert.Equal(ClaimDecisionResult.NotFound, await servis.ApproveAsync(talep, TestVeritabani.BaskasiGozu));
        Assert.Equal(ClaimDecisionResult.NotFound, await servis.RejectAsync(talep, TestVeritabani.BaskasiGozu));
        Assert.Equal(ClaimStatus.Pending, Durum(talep));
        Assert.Empty(db.Bildirimler.Gonderilenler);
    }

    [Fact]
    public async Task TalepEdenKisi_KendiTalebiniOnaylayamaz()
    {
        var talep = db.Talep(db.Ilan(), TestVeritabani.TalepEden);

        using var context = db.Yeni();
        Assert.Equal(ClaimDecisionResult.NotFound,
            await db.TalepServisi(context).ApproveAsync(talep, new ItemViewer(TestVeritabani.TalepEden, false)));
        Assert.Equal(ClaimStatus.Pending, Durum(talep));
    }

    [Fact]
    public async Task GorevliBuroDisindakiIlandaKararVeremez_IlanSahibininIsidir()
    {
        var talep = db.Talep(db.Ilan(), TestVeritabani.TalepEden);

        using var context = db.Yeni();
        Assert.Equal(ClaimDecisionResult.NotFound, await db.TalepServisi(context).ApproveAsync(talep, TestVeritabani.GorevliGozu));
    }

    [Fact]
    public async Task BurodakiEsyada_KararGorevlinindir()
    {
        var talep = db.Talep(db.Ilan(buroda: true), TestVeritabani.TalepEden);

        using var context = db.Yeni();
        var servis = db.TalepServisi(context);
        Assert.Equal(ClaimDecisionResult.NotFound, await servis.ApproveAsync(talep, new ItemViewer(TestVeritabani.Sahip, false)));
        Assert.Equal(ClaimDecisionResult.Success, await servis.ApproveAsync(talep, TestVeritabani.GorevliGozu));
    }

    [Fact]
    public async Task BirIlandaIkinciTalepOnaylanamaz()
    {
        var ilan = db.Ilan();
        db.Talep(ilan, TestVeritabani.TalepEden, ClaimStatus.Approved);
        var ikinci = db.Talep(ilan, TestVeritabani.Baskasi);

        using var context = db.Yeni();
        Assert.Equal(ClaimDecisionResult.AnotherApproved, await db.TalepServisi(context).ApproveAsync(ikinci, TestVeritabani.SahipGozu));
        Assert.Equal(ClaimStatus.Pending, Durum(ikinci));
    }

    [Theory]
    [InlineData(ClaimStatus.Approved)]
    [InlineData(ClaimStatus.Rejected)]
    [InlineData(ClaimStatus.Cancelled)]
    public async Task YanitBeklemeyenTalepteKararVerilemez(ClaimStatus durum)
    {
        var talep = db.Talep(db.Ilan(), TestVeritabani.TalepEden, durum);

        using var context = db.Yeni();
        Assert.Equal(ClaimDecisionResult.NotPending, await db.TalepServisi(context).RejectAsync(talep, TestVeritabani.SahipGozu));
    }

    [Fact]
    public async Task YalnizcaYanitBekleyenTalepGeriCekilir()
    {
        var ilan = db.Ilan();
        var bekleyen = db.Talep(ilan, TestVeritabani.TalepEden);
        var onayli = db.Talep(db.Ilan(), TestVeritabani.TalepEden, ClaimStatus.Approved);

        using var context = db.Yeni();
        var servis = db.TalepServisi(context);
        Assert.Equal(ItemChangeResult.NotFound, await servis.WithdrawAsync(bekleyen, TestVeritabani.Baskasi));
        Assert.Equal(ItemChangeResult.Conflict, await servis.WithdrawAsync(onayli, TestVeritabani.TalepEden));
        Assert.Equal(ItemChangeResult.Success, await servis.WithdrawAsync(bekleyen, TestVeritabani.TalepEden));
        Assert.Equal(ClaimStatus.Cancelled, Durum(bekleyen));
    }
}

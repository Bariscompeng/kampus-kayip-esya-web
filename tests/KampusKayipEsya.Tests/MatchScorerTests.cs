using KampusKayipEsya.Web.Models;
using KampusKayipEsya.Web.Models.Enums;
using KampusKayipEsya.Web.Services;

namespace KampusKayipEsya.Tests;

// Eşleşme puanı (rehber Bölüm 8.4): aynı bina +35, tarih yakınlığı en çok +25, kelime örtüşmesi en çok +40.
public class MatchScorerTests
{
    private static readonly DateTime Gun = new(2026, 12, 1);

    private static Item Ilan(ItemType tur, string baslik, string aciklama = "", int kategori = 1, int konum = 1, DateTime? tarih = null) => new()
    {
        Type = tur,
        Title = baslik,
        Description = aciklama,
        CategoryId = kategori,
        LocationId = konum,
        EventDate = tarih ?? Gun
    };

    [Fact]
    public void FarkliKategori_PuanSifir()
    {
        var kayip = Ilan(ItemType.Lost, "Siyah deri cüzdan", kategori: 1);
        var bulunan = Ilan(ItemType.Found, "Siyah deri cüzdan", kategori: 2);

        Assert.Equal(0, MatchScorer.Score(kayip, bulunan));
    }

    [Fact]
    public void AyniTur_PuanSifir()
    {
        var a = Ilan(ItemType.Lost, "Siyah deri cüzdan");
        var b = Ilan(ItemType.Lost, "Siyah deri cüzdan");

        Assert.Equal(0, MatchScorer.Score(a, b));
    }

    [Fact]
    public void AyniKategoriAyniBinaAyniGunAyniMetin_TamPuan()
    {
        var kayip = Ilan(ItemType.Lost, "Siyah deri cüzdan", "Amfide kaybettim");
        var bulunan = Ilan(ItemType.Found, "Siyah deri cüzdan", "Amfide kaybettim");

        Assert.Equal(MatchScorer.AyniBina + MatchScorer.TarihEnFazla + MatchScorer.KelimeEnFazla, MatchScorer.Score(kayip, bulunan));
    }

    [Theory]
    [InlineData(0, 25)]
    [InlineData(7, 12)]   // 25 × (1 − 7/14) = 12,5 → 12 (Math.Round varsayılanı: en yakın çift sayıya)
    [InlineData(14, 0)]
    [InlineData(30, 0)]
    public void TarihYakinligi_UzaklastikcaAzalir(int gunFarki, int beklenenTarihPuani)
    {
        // Farklı bina ve ortak kelime yok: puanın tamamı tarihten gelir.
        var kayip = Ilan(ItemType.Lost, "Mavi şemsiye", konum: 1);
        var bulunan = Ilan(ItemType.Found, "Kırmızı termos", konum: 2, tarih: Gun.AddDays(gunFarki));

        Assert.Equal(beklenenTarihPuani, MatchScorer.Score(kayip, bulunan));
    }

    [Fact]
    public void KelimeOrtusmesi_PuaniArtirir_TurkceBuyukKucukHarfeDuyarsiz()
    {
        var kayip = Ilan(ItemType.Lost, "SİYAH DERİ CÜZDAN", konum: 1);
        var ortak = Ilan(ItemType.Found, "siyah deri cüzdan", konum: 2);
        var farkli = Ilan(ItemType.Found, "gri kumaş çanta", konum: 2);

        var ortakPuan = MatchScorer.Score(kayip, ortak);
        var farkliPuan = MatchScorer.Score(kayip, farkli);

        Assert.Equal(MatchScorer.TarihEnFazla + MatchScorer.KelimeEnFazla, ortakPuan);
        Assert.Equal(MatchScorer.TarihEnFazla, farkliPuan);
    }

    [Fact]
    public void Kelimeler_KisaVeDurakKelimeleriAtar()
    {
        var kelimeler = MatchScorer.Kelimeler("Bir cüzdan ve iki kart, çok eski!");

        Assert.Equal(new HashSet<string> { "cüzdan", "iki", "kart", "eski" }, kelimeler);
    }
}

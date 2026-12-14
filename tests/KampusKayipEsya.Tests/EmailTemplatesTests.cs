using KampusKayipEsya.Web.Models.Enums;
using KampusKayipEsya.Web.Services;

namespace KampusKayipEsya.Tests;

public class EmailTemplatesTests
{
    [Fact]
    public void YalnizcaOnemliOlaylarEpostaOlur()
    {
        var gonderilen = Enum.GetValues<NotificationType>().Where(EmailTemplates.GonderilirMi);

        Assert.Equal([NotificationType.ClaimApproved, NotificationType.MatchFound, NotificationType.ItemArchived], gonderilen);
    }

    [Fact]
    public void KullanicidanGelenMetin_HtmlOlarakYorumlanmaz()
    {
        var posta = EmailTemplates.Olustur(NotificationType.MatchFound, "a@ankara.edu.tr", "<b>Ayşe</b>",
            "\"<script>alert(1)</script>\" ilanınıza benzeyen bir ilan var", "/items/5", "http://localhost:5227");

        Assert.DoesNotContain("<script>", posta.HtmlBody);
        Assert.DoesNotContain("<b>Ayşe</b>", posta.HtmlBody);
        Assert.Contains("&lt;script&gt;", posta.HtmlBody);
    }

    [Theory]
    [InlineData("http://site.test", "/items/5", "http://site.test/items/5")]
    [InlineData("http://site.test/", "/taleplerim", "http://site.test/taleplerim")]
    [InlineData("http://site.test", null, "http://site.test/bildirimler")]
    public void Baglanti_MutlakAdres(string site, string? yol, string beklenen)
    {
        var posta = EmailTemplates.Olustur(NotificationType.ClaimApproved, "a@ankara.edu.tr", "Ayşe", "içerik", yol, site);

        Assert.Contains(beklenen + "\n", posta.TextBody);
        Assert.Contains($"href=\"{beklenen}\"", posta.HtmlBody);
    }
}

using KampusKayipEsya.Web.Models;

namespace KampusKayipEsya.Web.ViewModels.Admin;

public record ArchiveViewModel(int Gun, int VarsayilanGun, int AralikSaat, int Toplam, IReadOnlyList<Item> Adaylar)
{
    public const int GunEnAz = 1;
    public const int GunEnFazla = 365;

    public static DateTime YayinTarihi(Item ilan) => ilan.ApprovedAt ?? ilan.CreatedAt;
}

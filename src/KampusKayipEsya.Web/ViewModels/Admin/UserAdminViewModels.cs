using KampusKayipEsya.Web.Dtos;
using KampusKayipEsya.Web.Models;
using KampusKayipEsya.Web.Services;

namespace KampusKayipEsya.Web.ViewModels.Admin;

public record UsersViewModel(UserFilter Filtre, PagedResponse<UserRow> Sonuc, string CurrentUserId)
{
    public int SayfaSayisi => Math.Max(1, (int)Math.Ceiling(Sonuc.TotalCount / (double)Sonuc.PageSize));

    public bool FiltreVarMi => !string.IsNullOrWhiteSpace(Filtre.Q) || Filtre.Role is not null || Filtre.Durum is not null;

    public Dictionary<string, string> SayfaAdresi(int sayfa)
    {
        var degerler = new Dictionary<string, string>();
        if (!string.IsNullOrWhiteSpace(Filtre.Q)) degerler["q"] = Filtre.Q.Trim();
        if (Filtre.Role is not null) degerler["rol"] = Filtre.Role;
        if (Filtre.Durum is not null) degerler["durum"] = Filtre.Durum;
        if (sayfa > 1) degerler["page"] = sayfa.ToString();
        return degerler;
    }

    public static string RolAdi(string rol) => rol switch
    {
        Roles.Admin => "Yönetici",
        Roles.Gorevli => "Görevli",
        _ => "Öğrenci"
    };
}

public record StatsViewModel(StatsSummary Ozet)
{
    public static int GuzelUst(int enBuyuk)
    {
        if (enBuyuk <= 4) return 4;
        var us = Math.Pow(10, Math.Floor(Math.Log10(enBuyuk)));
        foreach (var adim in new[] { 1, 2, 2.5, 5, 10 })
            if (adim * us >= enBuyuk) return (int)Math.Ceiling(adim * us);
        return (int)(10 * us);
    }

    public static double Yuzde(int deger, int ust) => ust == 0 ? 0 : Math.Round(100.0 * deger / ust, 2);
}

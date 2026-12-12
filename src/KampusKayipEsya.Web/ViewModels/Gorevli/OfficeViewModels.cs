using System.ComponentModel.DataAnnotations;
using KampusKayipEsya.Web.Dtos;
using KampusKayipEsya.Web.Models;
using KampusKayipEsya.Web.Services;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace KampusKayipEsya.Web.ViewModels.Gorevli;

public record InventoryViewModel(InventoryFilter Filtre, PagedResponse<InventoryRow> Sonuc, OfficeSummary Ozet, IReadOnlyList<SelectListItem> Kategoriler)
{
    public int SayfaSayisi => Math.Max(1, (int)Math.Ceiling(Sonuc.TotalCount / (double)Sonuc.PageSize));

    public bool FiltreVarMi => !string.IsNullOrWhiteSpace(Filtre.Q) || Filtre.CategoryId is not null || !string.IsNullOrEmpty(Filtre.Durum);

    public Dictionary<string, string> SayfaAdresi(int sayfa)
    {
        var degerler = new Dictionary<string, string>();
        if (!string.IsNullOrWhiteSpace(Filtre.Q)) degerler["q"] = Filtre.Q.Trim();
        if (Filtre.CategoryId is int kategori) degerler["categoryId"] = kategori.ToString();
        if (!string.IsNullOrEmpty(Filtre.Durum)) degerler["durum"] = Filtre.Durum;
        if (sayfa > 1) degerler["page"] = sayfa.ToString();
        return degerler;
    }

    public static string BurodaSuresi(DateTime since)
    {
        var gun = (int)(DateTime.UtcNow - DateTime.SpecifyKind(since, DateTimeKind.Utc)).TotalDays;
        return gun switch
        {
            < 1 => "Bugün geldi",
            1 => "1 gündür büroda",
            _ => $"{gun} gündür büroda"
        };
    }
}

public class DeliveryFormViewModel
{
    public int ClaimId { get; set; }

    [Range(typeof(bool), "true", "true", ErrorMessage = "Teslim etmeden önce teslim alan kişinin kimliğini kontrol edin.")]
    [Display(Name = "Teslim alan kişinin kimliğini (öğrenci kartı / kimlik) kontrol ettim")]
    public bool IdentityChecked { get; set; }

    [StringLength(OfficeService.NotEnFazla, ErrorMessage = "Not en fazla {1} karakter olabilir.")]
    [Display(Name = "Teslim notu (isteğe bağlı)")]
    public string? Note { get; set; }

    [ValidateNever]
    public ItemClaim Claim { get; set; } = null!;
}

public record DeliveriesViewModel(PagedResponse<ItemClaim> Kayitlar)
{
    public int SayfaSayisi => Math.Max(1, (int)Math.Ceiling(Kayitlar.TotalCount / (double)Kayitlar.PageSize));
}

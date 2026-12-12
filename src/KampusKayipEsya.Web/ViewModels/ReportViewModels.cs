using System.ComponentModel.DataAnnotations;
using KampusKayipEsya.Web.Dtos;
using KampusKayipEsya.Web.Models;
using KampusKayipEsya.Web.Models.Enums;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace KampusKayipEsya.Web.ViewModels;

public class ReportCreateViewModel
{
    [Required(ErrorMessage = "Şikâyet sebebini seçin.")]
    [Display(Name = "Şikâyet sebebi")]
    public ReportReason? Reason { get; set; }

    [StringLength(Report.AciklamaEnFazla, ErrorMessage = "Açıklama en fazla {1} karakter olabilir.")]
    [Display(Name = "Açıklama")]
    public string? Description { get; set; }

    [ValidateNever]
    public Item Item { get; set; } = null!;
}

public record ReportQueueViewModel(PagedResponse<Report> Bekleyenler)
{
    public int SayfaSayisi => Math.Max(1, (int)Math.Ceiling(Bekleyenler.TotalCount / (double)Bekleyenler.PageSize));
}

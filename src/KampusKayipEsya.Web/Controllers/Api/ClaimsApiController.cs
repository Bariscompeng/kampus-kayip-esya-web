using KampusKayipEsya.Web.Dtos;
using KampusKayipEsya.Web.Models;
using KampusKayipEsya.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace KampusKayipEsya.Web.Controllers.Api;

// Web'deki ClaimsController ile ad çakışmasın diye "Api" sonekli (3. hafta, PR #9).
[Route("api")]
public class ClaimsApiController(IClaimService claimService) : ApiControllerBase
{
    [HttpPost("items/{id:int}/claims")]
    public async Task<ActionResult<ClaimDto>> Create(int id, ClaimCreateRequest request, CancellationToken cancellationToken)
    {
        var viewer = ItemViewer.From(User);
        var sonuc = await claimService.CreateAsync(id, viewer.UserId!, new ClaimInput(request.VerificationAnswer, request.Message), cancellationToken);

        switch (sonuc.Result)
        {
            case ClaimCreateResult.Success:
                var talep = await claimService.GetVisibleAsync(sonuc.ItemClaim!.Id, viewer, cancellationToken);
                return StatusCode(StatusCodes.Status201Created, talep!.ToDto(viewer, PhotoUrl));
            case ClaimCreateResult.OwnItem:
                return Problem(statusCode: StatusCodes.Status400BadRequest, title: "Kendi ilanınız için talep gönderemezsiniz.");
            case ClaimCreateResult.AlreadyClaimed:
                return Problem(statusCode: StatusCodes.Status409Conflict, title: "Bu ilan için zaten bir talebiniz var.");
            default:
                return Problem(statusCode: StatusCodes.Status404NotFound, title: "İlan bulunamadı. Talep yalnızca yayındaki \"Buldum\" ilanlarına açılır.");
        }
    }

    [HttpGet("claims/mine")]
    public async Task<ActionResult<PagedResponse<ClaimDto>>> Mine([FromQuery] ClaimListRequest request, CancellationToken cancellationToken)
    {
        var viewer = ItemViewer.From(User);
        return Sayfala(await claimService.GetMineAsync(viewer.UserId!, cancellationToken), request, viewer);
    }

    // Görevli için büro ilanlarının talepleri de dahil.
    [HttpGet("claims/incoming")]
    public async Task<ActionResult<PagedResponse<ClaimDto>>> Incoming([FromQuery] ClaimListRequest request, CancellationToken cancellationToken)
    {
        var viewer = ItemViewer.From(User);
        return Sayfala(await claimService.GetIncomingAsync(viewer, cancellationToken), request, viewer);
    }

    [HttpPost("claims/{id:int}/approve")]
    public Task<ActionResult<ClaimDto>> Approve(int id, CancellationToken cancellationToken) =>
        Karar(id, onay: true, cancellationToken);

    [HttpPost("claims/{id:int}/reject")]
    public Task<ActionResult<ClaimDto>> Reject(int id, CancellationToken cancellationToken) =>
        Karar(id, onay: false, cancellationToken);

    private async Task<ActionResult<ClaimDto>> Karar(int id, bool onay, CancellationToken cancellationToken)
    {
        var viewer = ItemViewer.From(User);
        var sonuc = onay
            ? await claimService.ApproveAsync(id, viewer, cancellationToken)
            : await claimService.RejectAsync(id, viewer, cancellationToken);

        if (sonuc == ClaimDecisionResult.NotFound)
            return Problem(statusCode: StatusCodes.Status404NotFound, title: "Talep bulunamadı.");
        if (sonuc != ClaimDecisionResult.Success)
            return Problem(statusCode: StatusCodes.Status409Conflict, title: ClaimDecisionMessages.Hata(sonuc));

        var talep = await claimService.GetVisibleAsync(id, viewer, cancellationToken);
        return talep!.ToDto(viewer, PhotoUrl);
    }

    // Talep listeleri kısa olduğu için sayfalama bellekte yapılır; yanıt biçimi diğer listelerle aynı.
    private PagedResponse<ClaimDto> Sayfala(IReadOnlyList<ItemClaim> talepler, ClaimListRequest request, ItemViewer viewer)
    {
        var filtreli = request.Status is { } durum ? talepler.Where(c => c.Status == durum).ToList() : talepler;
        var sayfa = filtreli
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(c => c.ToDto(viewer, PhotoUrl))
            .ToList();
        return new PagedResponse<ClaimDto>(sayfa, request.Page, request.PageSize, filtreli.Count);
    }
}

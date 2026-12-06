using KampusKayipEsya.Web.Dtos;
using KampusKayipEsya.Web.Models;
using KampusKayipEsya.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace KampusKayipEsya.Web.Controllers.Api;

[Route("api/claims/{id:int}/messages")]
[Tags("Messages")]
public class MessagesApiController(IClaimService claimService, IMessageService messageService) : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<MessageDto>>> History(int id, [FromQuery] MessageHistoryRequest request, CancellationToken cancellationToken)
    {
        if (await claimService.GetConversationAsync(id, ItemViewer.From(User), cancellationToken) is null)
            return Problem(statusCode: StatusCodes.Status404NotFound, title: "Sohbet bulunamadı.");

        var once = request.Before is DateTime b ? b.ToUniversalTime() : (DateTime?)null;
        return Ok(await messageService.GetHistoryAsync(id, once, request.Take, cancellationToken));
    }

    [HttpPost("read")]
    public async Task<IActionResult> MarkRead(int id, CancellationToken cancellationToken)
    {
        var izleyen = ItemViewer.From(User);
        if (await claimService.GetConversationAsync(id, izleyen, cancellationToken) is null)
            return Problem(statusCode: StatusCodes.Status404NotFound, title: "Sohbet bulunamadı.");

        await messageService.MarkReadAsync(id, izleyen.UserId!, cancellationToken);
        return NoContent();
    }
}

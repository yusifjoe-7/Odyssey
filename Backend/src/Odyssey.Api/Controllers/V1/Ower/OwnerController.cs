using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Odyssey.Application.Users.Owners.AddHostRequest;

namespace Odyssey.Api.Controllers.V1.Ower;

[ApiController]
[Authorize(Policy = "OwnerOnly")]
public class OwnerController : OwnerBaseController
{
    private readonly ISender _sender;

    public OwnerController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost("host-requests")]
    public async Task<IActionResult> AddHostRequest(
        [FromForm] Odyssey.Application.DOTs.Host.AddHostRequest request,
        CancellationToken cancellationToken)
    {
        var command = new AddHostRequestCommand(
            request.OwnerUserName,
            request.Description,
            request.PricePerNight,
            request.PropertyArea,
            request.PropertyLocation,
            request.MainImage,
            request.HostImages ?? new List<IFormFile>());

        await _sender.Send(command, cancellationToken);
        return Ok();
    }
}

using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Odyssey.Application.Users.Admins.AcceptHost;
using Odyssey.Application.Users.Admins.AddHostRequest;
using Odyssey.Application.Users.Admins.RejectHost;

namespace Odyssey.Api.Controllers.V1.Admin;

[ApiController]
[Authorize(Policy = "AdminOnly")]
public class AdminController : AdminBaseController
{
    private readonly ISender _sender;

    public AdminController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet("host-requests")]
    public async Task<ActionResult<IReadOnlyList<Odyssey.Domain.Hosts.AddHostRequest>>> HostRequests(
        [FromQuery] int numberOfPages,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new AddHostRequestQuery(numberOfPages), cancellationToken);
        return Ok(result);
    }

    [HttpPost("host-requests/{id}/accept")]
    public async Task<IActionResult> AcceptHost(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        await _sender.Send(new AcceptHostCommand(id), cancellationToken);
        return Ok();
    }

    [HttpPost("host-requests/{id}/reject")]
    public async Task<IActionResult> RejectHost(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        await _sender.Send(new RejectHostCommand(id), cancellationToken);
        return Ok();
    }
}

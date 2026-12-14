using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Odyssey.Application.Users.SuperUser.AcceptAdmin;
using Odyssey.Application.Users.SuperUser.CreateAdminRequestQuery;
using Odyssey.Application.Users.SuperUser.RejectAdmin;

namespace Odyssey.Api.Controllers.V1.SuperAdmin;

[ApiController]
[Authorize(Roles = "SuperUser")]
public class SuperUserController : SuperUserBaseController
{
    private readonly ISender _sender;

    public SuperUserController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet("admin-requests")]
    public async Task<ActionResult<IReadOnlyList<Odyssey.Domain.Users.Admins.CreateAdminRequest>>> AdminRequests(
        [FromQuery] int numberOfPages,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new CreateAdminRequestQuery(numberOfPages),
            cancellationToken);
        return Ok(result);
    }

    [HttpPost("admin-requests/{id}/accept")]
    public async Task<IActionResult> AcceptAdmin(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        await _sender.Send(new AcceptAdminCommand(id), cancellationToken);
        return Ok();
    }

    [HttpPost("admin-requests/{id}/reject")]
    public async Task<IActionResult> RejectAdmin(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        await _sender.Send(new RejectAdminCommand(id), cancellationToken);
        return Ok();
    }
}

using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Odyssey.Application.Host.GlobalQuery;

namespace Odyssey.Api.Controllers.V1;

[ApiController]
public class HostController : V1BaseController
{
    private readonly ISender _sender;

    public HostController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet("hosts")]
    public async Task<ActionResult<Odyssey.Application.DOTs.Host.HostGlobalQueryResponse>> Hosts(
        [FromQuery] Guid? lastElement = null,
        [FromQuery] int numberOfPages = 5,
        CancellationToken cancellationToken = default)
    {
        var result = await _sender.Send(
            new HostsQlobalQuery(lastElement, numberOfPages),
            cancellationToken);
        return Ok(result);
    }
}

using MediatR;
using Microsoft.AspNetCore.Mvc;
using Odyssey.Application.Search.NormalSearch;

namespace Odyssey.Api.Controllers.V1;

[ApiController]
public class SearchController : V1BaseController
{
    private readonly ISender _sender;

    public SearchController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet("search")]
    public async Task<ActionResult<Odyssey.Domain.Hosts.Host[]>> Search(
        [FromQuery] string q,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new SearchQuery(q), cancellationToken);
        return Ok(result);
    }
}

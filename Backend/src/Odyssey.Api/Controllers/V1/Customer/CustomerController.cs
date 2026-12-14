using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Odyssey.Application.Host.GlobalQuery;
using Odyssey.Application.Search.NormalSearch;
using Odyssey.Application.Users.Customers.CreateReservation;
using Odyssey.Application.DOTs.Customer;
using Odyssey.Application.Users.Customers.GetHostBusyDays;

namespace Odyssey.Api.Controllers.V1.Customer;

[ApiController]
[Authorize(Policy = "CustomerOnly")]
public class CustomerController : CustomerBaseController
{
    private readonly ISender _sender;

    public CustomerController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet("busy-days")]
    public async Task<ActionResult<BusyDates[]>> BusyDays(
        [FromQuery] Guid hostId,
        [FromQuery] DateOnly from,
        [FromQuery] DateOnly to,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetHostBusyDaysCommand(hostId, from, to), cancellationToken);
        return Ok(result);
    }

    [HttpPost("reservations")]
    public async Task<ActionResult<Guid>> CreateReservation(
        [FromBody] Odyssey.Application.DOTs.CreateReservationRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateReservationCommand(request.HostId, request.From, request.To);
        var reservationId = await _sender.Send(command, cancellationToken);
        return Ok(reservationId);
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

    [HttpGet("search")]
    public async Task<ActionResult<Odyssey.Domain.Hosts.Host[]>> Search(
        [FromQuery] string q,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new SearchQuery(q), cancellationToken);
        return Ok(result);
    }
}

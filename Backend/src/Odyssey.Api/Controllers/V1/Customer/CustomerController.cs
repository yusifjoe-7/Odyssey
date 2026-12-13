using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Odyssey.Application.Users.Customers.CreateReservation;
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
    public async Task<ActionResult<Odyssey.Domain.Reservations.Reservation[]>> BusyDays(
        [FromQuery] DateOnly from,
        [FromQuery] DateOnly to,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetHostBusyDaysCommand(from, to), cancellationToken);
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
}

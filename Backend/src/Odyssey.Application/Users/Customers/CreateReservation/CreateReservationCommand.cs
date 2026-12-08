using MediatR;

namespace Odyssey.Application.Users.Customers.CreateReservation;

public record CreateReservationCommand(Guid HostId, DateOnly From, DateOnly To) : IRequest<Guid>;

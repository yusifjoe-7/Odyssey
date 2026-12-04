using MediatR;
using Odyssey.Domain.Reservations;

namespace Odyssey.Application.Users.Customers.GetHostBusyDays;

public record GetHostBusyDaysCommand(DateOnly from, DateOnly to) : IRequest<Reservation[]>;
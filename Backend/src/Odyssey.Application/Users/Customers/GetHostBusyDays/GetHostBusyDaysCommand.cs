using MediatR;
using Odyssey.Application.DOTs.Customer;

namespace Odyssey.Application.Users.Customers.GetHostBusyDays;

public record GetHostBusyDaysCommand(Guid HostId, DateOnly from, DateOnly to) : IRequest<BusyDates[]>;

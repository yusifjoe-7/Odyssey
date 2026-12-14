using MediatR;
using Microsoft.EntityFrameworkCore;
using Odyssey.Application.Common.Persistence.Interfaces;
using Odyssey.Application.DOTs.Customer;
using Odyssey.Domain.Reservations;

namespace Odyssey.Application.Users.Customers.GetHostBusyDays;

public class GetHostBusyDaysCommandHandler(IReservationDb DB) : IRequestHandler<GetHostBusyDaysCommand, BusyDates[]>
{
    public async Task<BusyDates[]> Handle(GetHostBusyDaysCommand command, CancellationToken cancellationToken)
    {
        var days = await DB.Reservations
            .Where(r => r.HostId == command.HostId
                     && r.From <= command.to
                     && r.To >= command.from)
            .OrderBy(r => r.From)
            .Select(r => new BusyDates(r.From, r.To))
            .ToArrayAsync(cancellationToken);

        return days;
    }
}

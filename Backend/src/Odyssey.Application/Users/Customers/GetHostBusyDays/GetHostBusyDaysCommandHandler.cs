using MediatR;
using Microsoft.EntityFrameworkCore;
using Odyssey.Application.Common.Persistence.Interfaces;
using Odyssey.Domain.Reservations;

namespace Odyssey.Application.Users.Customers.GetHostBusyDays;

public class GetHostBusyDaysCommandHandler(IReservationDb DB) : IRequestHandler<GetHostBusyDaysCommand, Reservation[]>
{
    public Task<Odyssey.Domain.Reservations.Reservation[]> Handle(GetHostBusyDaysCommand command, CancellationToken cancellationToken)
    {
        var Reservations = DB.Reservations
                                                    .Where(r => r.From >= command.from || r.To <= command.to)
                                                    .OrderBy(r => r.From)
                                                    .ToArrayAsync(cancellationToken);

            return Reservations;
        
    }
}

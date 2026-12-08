using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Odyssey.Application.Common.Persistence.Interfaces;
using Odyssey.Domain.Exceptions;
using Odyssey.Domain.Reservations;

namespace Odyssey.Application.Users.Customers.CreateReservation;

public class CreateReservationCommandHandler(
    IHostDb HostDb,
    IReservationDb ReservationDb,
    IHttpContextAccessor HttpContextAccessor) : IRequestHandler<CreateReservationCommand, Guid>
{
    public async Task<Guid> Handle(CreateReservationCommand request, CancellationToken cancellationToken)
    {
        // 1) Find the Host.
        var Host = await HostDb.Hosts
                            .Include(h => h.Owner)
                            .SingleOrDefaultAsync(h => h.Id == request.HostId, cancellationToken);

        if (Host is null) throw new NoHostFound();

        // 2) Check no Reservation already covers that time.
        var TimeAlreadyTaken = await ReservationDb.Reservations
                                .Where(r => request.From >= r.From && request.From <= r.To ||
                                            request.To >= r.From && request.To <= r.To)
                                .AnyAsync(cancellationToken);

        if (TimeAlreadyTaken) throw new TimeAlreadyTaken();

        // 3) Commit a new Reservation.
        var CustomerUserName = HttpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.Name);

        if (string.IsNullOrWhiteSpace(CustomerUserName))
            throw new UnauthorizedAccessException("No user name in claims.");

        // Both From and To days are included.
        int DaysCount = request.To.DayNumber - request.From.DayNumber + 1;

        var Reservation = new Reservation(
            Host.Owner.UserName,   // Owner from Host.Owner
            request.HostId,
            Host.PricePerNight * DaysCount,   // TotalPrice
            request.From,
            request.To,
            CustomerUserName       // customerUserName from claims
        );

        ReservationDb.Reservations.Add(Reservation);
        await ReservationDb.SaveChangesAsync(cancellationToken);

        return Reservation.Id;
    }
}

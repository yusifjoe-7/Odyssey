using System;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Odyssey.Application.Common.Persistence.Interfaces;
using Odyssey.Domain.Common;

namespace Odyssey.Application.Users.Admins.AddHostRequest;

/// <summary>
/// Global query: pending host requests, earliest requested first.
/// </summary>
public record AddHostRequestQuery(int NumberOfPages) : IRequest<IReadOnlyList<Odyssey.Domain.Hosts.AddHostRequest>>;

public class AddHostRequestQueryHandler : IRequestHandler<AddHostRequestQuery, IReadOnlyList<Odyssey.Domain.Hosts.AddHostRequest>>
{
    // Cached last element placeholder; no cache is wired up yet.
    public static readonly Guid LastElment = Guid.NewGuid();

    private readonly IAddHostRequestDb _db;

    public AddHostRequestQueryHandler(IAddHostRequestDb db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<Odyssey.Domain.Hosts.AddHostRequest>> Handle(AddHostRequestQuery request, CancellationToken cancellationToken)
    {
        return await _db.AddHostRequests
            .AsNoTracking()
            .Include(a => a.HostImages)
            .Where(a => a.Situation == AddRequestState.WAITING)
            .OrderBy(a => a.RequestedDate)
            .Take(request.NumberOfPages * 5)
            .ToListAsync(cancellationToken);
    }
}

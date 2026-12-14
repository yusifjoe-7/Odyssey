using MediatR;
using Microsoft.EntityFrameworkCore;
using Odyssey.Application.Common.Persistence.Interfaces;
using Odyssey.Domain.Common;
using Odyssey.Domain.Users.Admins;
using Odyssey.Application.Users.SuperUser.CreateAdminRequestQuery;

namespace Odyssey.Application.Users.SuperUser.CreateAdminRequestQuery;

public class CreateAdminRequestQueryHandler : IRequestHandler<CreateAdminRequestQuery, IReadOnlyList<CreateAdminRequest>>
{
    private readonly ICreateAdminRequestDb _db;

    public CreateAdminRequestQueryHandler(ICreateAdminRequestDb db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<CreateAdminRequest>> Handle(CreateAdminRequestQuery request, CancellationToken cancellationToken)
    {
        return await _db.CreateAdminRequests
            .AsNoTracking()
            .Where(a => a.Situation == AddRequestState.WAITING)
            .OrderBy(a => a.RequestedDate)
            .Take(request.NumberOfPages * 5)
            .ToListAsync(cancellationToken);
    }
}

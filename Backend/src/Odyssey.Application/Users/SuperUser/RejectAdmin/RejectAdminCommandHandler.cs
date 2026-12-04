using MediatR;
using Odyssey.Application.Common.Persistence.Interfaces;
using Odyssey.Domain.Exceptions;

namespace Odyssey.Application.Users.SuperUser.RejectAdmin;

public class RejectAdminCommandHandler(ICreateAdminRequestDb DB) : IRequestHandler<RejectAdminCommand>
{
    public Task Handle(RejectAdminCommand request,
        CancellationToken cancellationToken)
    {

        var AdminRequest = DB.CreateAdminRequests
                    .SingleOrDefault(a => a.Id == request.Id);

        if (AdminRequest is null) throw new NotFoundException($"No CreateAdminRequest With Id {request.Id}");
        
        AdminRequest.Reject(request.DecideWithUser);

        DB.SaveChangesAsync(cancellationToken);

        return Task.CompletedTask;
    }
}

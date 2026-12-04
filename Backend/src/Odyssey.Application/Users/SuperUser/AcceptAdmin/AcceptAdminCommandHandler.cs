using MediatR;
using Odyssey.Application.Common.Persistence.Interfaces;
using Odyssey.Domain.Exceptions;

namespace Odyssey.Application.Users.SuperUser.AcceptAdmin;

public class AcceptAdminCommandHandler(ICreateAdminRequestDb DB) : IRequestHandler<AcceptAdminCommand>
{
    public Task Handle(AcceptAdminCommand request,
        CancellationToken cancellationToken)
    {

        var AdminRequest = DB.CreateAdminRequests
                    .SingleOrDefault(a => a.Id == request.Id);

        if (AdminRequest is null) throw new NotFoundException($"No CreateAdminRequest With Id {request.Id}");
        
        AdminRequest.Accept(request.DecideWithUser);

        DB.SaveChangesAsync(cancellationToken);

        return Task.CompletedTask;
    }
}

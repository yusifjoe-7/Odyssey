using MediatR;
using Odyssey.Application.Common.Persistence.Interfaces;
using Odyssey.Domain.Exceptions;

namespace Odyssey.Application.Users.Admins.RejectHost;

public class RejectHostCommandHandler(IAddHostRequestDb DB) : IRequestHandler<RejectHostCommand>
{
    public Task Handle(RejectHostCommand request,
        CancellationToken cancellationToken)
    {

        var HostRequest = DB.AddHostRequests
                    .SingleOrDefault(h => h.Id == request.Id);

        if (HostRequest is null) throw new NotFoundException($"No HostRequest With Id {request.Id}");
        
        HostRequest.Reject();

        DB.SaveChangesAsync(cancellationToken);

        return Task.CompletedTask;
    }
}

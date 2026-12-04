using MediatR;
using Odyssey.Application.Common.Persistence.Interfaces;
using Odyssey.Domain.Exceptions;
namespace Odyssey.Application.Users.Admins.AcceptHost;

public class AcceptHostCommandHandler(IAddHostRequestDb DB) : IRequestHandler<AcceptHostCommand>
{
    public Task Handle(AcceptHostCommand request,
        CancellationToken cancellationToken)
    {

        var HostRequest = DB.AddHostRequests
                    .SingleOrDefault(h => h.Id == request.Id);

        if (HostRequest is null) throw new NotFoundException($"No HostRequest With Id {request.Id}");
        
        HostRequest.Accept();

        DB.SaveChangesAsync(cancellationToken);

        return Task.CompletedTask;
    }
}


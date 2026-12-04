using MediatR;
using Odyssey.Domain.Hosts.Event;

namespace Odyssey.Application.Host.EventHandler;

public class HostSituationUpdatedEventHandler : INotificationHandler<HostSituationUpdatedEvent>
{
    public Task Handle(HostSituationUpdatedEvent Event, CancellationToken token)
    {
        return Task.CompletedTask;
    }
}

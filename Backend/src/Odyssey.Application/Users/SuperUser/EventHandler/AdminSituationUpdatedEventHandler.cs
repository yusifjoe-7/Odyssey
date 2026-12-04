using MediatR;
using Odyssey.Domain.Users.Admins.Event;

namespace Odyssey.Application.Users.SuperUser.EventHandler;

public class AdminSituationUpdatedEventHandler : INotificationHandler<AdminSituationUpdatedEvent>
{
    public Task Handle(AdminSituationUpdatedEvent Event, CancellationToken token)
    {
        return Task.CompletedTask;
    }
}

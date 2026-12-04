using Odyssey.Domain.Common;
using Odyssey.Domain.Common.Interfaces;

namespace Odyssey.Domain.Users.Admins.Event;

public record AdminSituationUpdatedEvent(Guid Id, AddRequestState Situation) : IDomainEvent;

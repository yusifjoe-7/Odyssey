using Odyssey.Domain.Common;
using Odyssey.Domain.Common.Interfaces;

namespace Odyssey.Domain.Hosts.Event;

public record HostSituationUpdatedEvent(Guid Id, AddRequestState Situation) : IDomainEvent;

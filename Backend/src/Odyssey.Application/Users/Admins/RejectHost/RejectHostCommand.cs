using MediatR;

namespace Odyssey.Application.Users.Admins.RejectHost;

public record RejectHostCommand(Guid Id) : IRequest;

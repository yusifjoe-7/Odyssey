using MediatR;

namespace Odyssey.Application.Users.Admins.AcceptHost;

public record AcceptHostCommand(Guid Id) : IRequest;

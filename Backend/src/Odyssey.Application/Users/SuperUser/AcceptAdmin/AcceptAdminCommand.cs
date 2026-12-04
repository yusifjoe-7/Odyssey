using MediatR;

namespace Odyssey.Application.Users.SuperUser.AcceptAdmin;

public record AcceptAdminCommand(Guid Id, string DecideWithUser) : IRequest;

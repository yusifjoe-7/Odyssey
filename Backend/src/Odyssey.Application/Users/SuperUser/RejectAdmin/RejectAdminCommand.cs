using MediatR;

namespace Odyssey.Application.Users.SuperUser.RejectAdmin;

public record RejectAdminCommand(Guid Id) : IRequest;

using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Http;
using Odyssey.Application.Common.Persistence.Interfaces;
using Odyssey.Domain.Exceptions;
using Odyssey.Domain.Users;

namespace Odyssey.Application.Users.SuperUser.AcceptAdmin;

public class AcceptAdminCommandHandler(ICreateAdminRequestDb DB, IHttpContextAccessor accessor) : IRequestHandler<AcceptAdminCommand>
{
    public Task Handle(AcceptAdminCommand request,
        CancellationToken cancellationToken)
    {

        var AdminRequest = DB.CreateAdminRequests
                    .SingleOrDefault(a => a.Id == request.Id);

        if (AdminRequest is null) throw new NotFoundException($"No CreateAdminRequest With Id {request.Id}");

        var AdminUserName = accessor.HttpContext?.User.FindFirstValue(
        ClaimTypes.NameIdentifier
        );

        var UserRole = accessor.HttpContext?.User.FindFirstValue(
        ClaimTypes.Role
        );

        if (AdminUserName is null || UserRole != Role.SuperUser.ToString()) throw new UnauthorizedAccessException();

        AdminRequest.Accept(AdminUserName);

        DB.SaveChangesAsync(cancellationToken);

        return Task.CompletedTask;
    }
}

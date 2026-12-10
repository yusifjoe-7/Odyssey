using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Http;
using Odyssey.Application.Common.Persistence.Interfaces;
using Odyssey.Domain.Exceptions;
using Odyssey.Domain.Users;

namespace Odyssey.Application.Users.SuperUser.RejectAdmin;

public class RejectAdminCommandHandler(ICreateAdminRequestDb DB, IHttpContextAccessor accessor) : IRequestHandler<RejectAdminCommand>
{
    public Task Handle(RejectAdminCommand request,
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

        
        AdminRequest.Reject(AdminUserName);

        DB.SaveChangesAsync(cancellationToken);

        return Task.CompletedTask;
    }
}

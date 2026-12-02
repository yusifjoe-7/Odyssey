using System;
using Odyssey.Application.Common.Persistence.Interfaces;
using Odyssey.Application.Users.Registering;
using Odyssey.Domain.Users.Admins;
using Odyssey.Application.Users.Admins.Registering;
using User = Odyssey.Domain.Users.User;
using Odyssey.Domain.Users;

namespace Odyssey.Application.Users.Admins.Registering;

public class AdminDbRegisteringCommit(ICreateAdminRequestDb context, CheckNameAndEmailAdmin Checker1, CheckNameAndEmailAdminRequested Checker2) : IDbRegisteringCommit
{
    public async Task<Guid> Commit(User user, CancellationToken cancellationToken)
    {
        await Checker1.Check(user);
        await Checker2.Check(user);

        var request = new CreateAdminRequest(user);
        

        context.CreateAdminRequests.Add(request);

        await context.SaveChangesAsync(cancellationToken);
        return user.Id;
    }
}

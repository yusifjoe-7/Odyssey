using System;
using Odyssey.Application.Common.Persistence.Interfaces;
using Odyssey.Application.Users.Registering;
using Odyssey.Domain.Users.Owners;
using User = Odyssey.Domain.Users.User;
using Odyssey.Domain.Users;

namespace Odyssey.Application.Users.Owners.Registering;

public class OwnerDbRegisteringCommit(IOwnerDb context, CheckNameAndEmailOwner Checker) : IDbRegisteringCommit
{
    public async Task<Guid> Commit(User user, CancellationToken cancellationToken)
    {
        await Checker.Check(user);

        var owner = new Owner(user);

        context.Owners.Add(owner);

        await context.SaveChangesAsync(cancellationToken);
        return user.Id;
    }
}

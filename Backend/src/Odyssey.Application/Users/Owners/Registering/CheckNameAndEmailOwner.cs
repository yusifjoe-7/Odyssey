using Odyssey.Application.Common.Persistence.Interfaces;
using Odyssey.Application.Users.Registering;

namespace Odyssey.Application.Users.Owners.Registering;

using User = Odyssey.Domain.Users.User;

public class CheckNameAndEmailOwner(IOwnerDb context, ExistChecks EX)
{
    public async Task Check(User user)
    {

        // get bouth in one query for butter performance
        var results = context.Owners.Where(a => a.Email == user.Email || a.UserName == user.UserName );
        EX.Check(results, user);
    }
}

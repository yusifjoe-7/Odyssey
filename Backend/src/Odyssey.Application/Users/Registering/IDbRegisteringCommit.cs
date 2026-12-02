using System;
using User = Odyssey.Domain.Users.User;

namespace Odyssey.Application.Users.Registering;

public interface IDbRegisteringCommit
{
    public Task<Guid> Commit (User user, CancellationToken cancellationToken);
}

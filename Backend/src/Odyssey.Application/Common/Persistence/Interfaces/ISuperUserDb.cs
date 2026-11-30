using Microsoft.EntityFrameworkCore;
using Odyssey.Domain.Users.SuperUsers;

namespace Odyssey.Application.Common.Persistence.Interfaces;

public interface ISuperUserDb : IUserDb
{
    DbSet<SuperUser> Admins { get; }
    //Task<int> SaveChangesAsync(CancellationToken ct = default);
}

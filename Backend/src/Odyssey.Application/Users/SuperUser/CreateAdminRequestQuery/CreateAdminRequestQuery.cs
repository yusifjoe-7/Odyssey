using MediatR;
using Odyssey.Domain.Common;
using Odyssey.Domain.Users.Admins;

namespace Odyssey.Application.Users.SuperUser.CreateAdminRequestQuery;

/// <summary>
/// Global query: pending admin-creation requests, earliest requested first.
/// </summary>
public record CreateAdminRequestQuery(int NumberOfPages) : IRequest<IReadOnlyList<CreateAdminRequest>>;

using Odyssey.Domain.Common;
using Odyssey.Domain.Users;

namespace Odyssey.Domain.Users.Admins;

public class CreateAdminRequest : User
{
    public AddRequestState Situation { get; set; } = AddRequestState.WAITING;

    public string? ApprovedWithCode {get; set;}

}

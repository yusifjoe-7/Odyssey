using System;
using Odyssey.Domain.Common;
using Odyssey.Domain.Users;

namespace Odyssey.Domain.Users.Admins;

public class CreateAdminRequest : User
{
    public AddRequestState Situation { get; set; } = AddRequestState.WAITING;

    public DateTime RequestedDate { get; set; } = DateTime.Now;

    public DateTime? ResponsedDate { get; set; }

    public string? ApprovedWithCode {get; set;}

}

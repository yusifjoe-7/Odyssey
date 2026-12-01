using System;
using Odyssey.Domain.Users.Owners;
using Odyssey.Domain.Common;

namespace Odyssey.Domain.Hosts;

public class AddHostRequest : Host
{
    public AddRequestState Situation { get; set; } = AddRequestState.WAITING;

    public DateTime RequestedDate { get; set; } = DateTime.Now;

    public DateTime? ResponsedDate { get; set; }

}

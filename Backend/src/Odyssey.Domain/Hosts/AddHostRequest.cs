using System;
using Odyssey.Domain.Common;

namespace Odyssey.Domain.Hosts;

public class AddHostRequest : Host
{
    public AddRequestState Situation { get; set; } = AddRequestState.WAITING;

    public DateTime? RequestedDate { get; set; }

    public DateTime? ResponsedDate { get; set; }
}

using System;
using Odyssey.Domain.Hosts;

namespace Odyssey.Domain.Reviews.Hosts;

public class HostReview : Review
{
    public Guid ToId { get; private set; }
    public Host ToHost { get; private set; } = null!;

    // Required by EF Core for materialization
    private HostReview() { }

    public HostReview(string userName, byte rate, string description, Guid toId)
    {
        Id = Guid.NewGuid();
        UserName = userName;
        Rate = rate;
        Description = description;
        ToId = toId;
    }
}

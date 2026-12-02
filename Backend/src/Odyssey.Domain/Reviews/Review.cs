

namespace Odyssey.Domain.Reviews;

public abstract class Review
{
    public Guid Id { get; protected set; }

    public string UserName { get; protected set; } = null!;

    public byte Rate { get; protected set; }
    public string Description { get; protected set; } = null!;

    // Required by EF Core for materialization
    protected Review() { }
}

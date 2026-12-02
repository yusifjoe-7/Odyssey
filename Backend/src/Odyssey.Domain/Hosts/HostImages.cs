using System;
namespace Odyssey.Domain.Hosts;


public class HostImages
{
    public Guid Id { get; private set; }

    public string? ImageKey { get; private set; }

    public Guid HostId { get; private set; }
    public Host Host { get; private set; } = null!;

    // Required by EF Core for materialization
    private HostImages() { }

    public HostImages(Guid hostId, string? imageKey = null)
    {
        Id = Guid.NewGuid();
        HostId = hostId;
        ImageKey = imageKey;
    }
}

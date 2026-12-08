namespace Odyssey.Application.DOTs;

public class CreateReservationRequest
{
    public Guid HostId { get; set; }

    // Start date
    public DateOnly From { get; set; }

    // End date
    public DateOnly To { get; set; }
}

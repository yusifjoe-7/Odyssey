using System;
using Odyssey.Domain.Users.Customers;
using Odyssey.Domain.Users.Owners;
using Odyssey.Domain.Hosts;

namespace Odyssey.Domain.Reservations;

public class Reservation
{

    /// <summary>
    /// 
    ///  it should impl from Entity but for now there is no reason for that.
    ///  the DomainEvents doing nothing for now,
    ///  and untill now all the ideas that cames to me to put on the domatin events is noting practical
    /// 
    /// </summary>
    /// 

    // This Guid is exposed to the user so they can use it to file a report if something goes wrong
    public Guid Id { get; private set; }

    public string OwnerUserName { get; private set; } = null!;
    public Owner Owner { get; private set; } = null!;

    public string? CustomerUserName { get; private set; }
    public Customer? Customer { get; private set; }

    public Guid HostId { get; private set; }
    public Host Host { get; private set; } = null!;

    public decimal TotalPrice { get; private set; }

    public BusyTypes BusyWith => string.IsNullOrEmpty(CustomerUserName)
        ? BusyTypes.Reservations
        : BusyTypes.OwnerPersonalReasons;

    public DateOnly From { get; private set; }
    public DateOnly To { get; private set; }

    // Required by EF Core for materialization
    private Reservation() { }

    public Reservation(
        string ownerUserName,
        Guid hostId,
        decimal totalPrice,
        DateOnly from,
        DateOnly to,
        string? customerUserName = null)
    {
        Id = Guid.NewGuid();
        OwnerUserName = ownerUserName;
        HostId = hostId;
        TotalPrice = totalPrice;
        From = from;
        To = to;
        CustomerUserName = customerUserName;
    }
}

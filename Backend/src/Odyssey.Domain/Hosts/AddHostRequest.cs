using System;
using Odyssey.Domain.Common;
using Odyssey.Domain.Exceptions;
using Odyssey.Domain.Hosts.Event;
using Odyssey.Domain.Users.Owners;

namespace Odyssey.Domain.Hosts;

public class AddHostRequest : Host
{
    public AddRequestState Situation { get; private set; }= AddRequestState.WAITING;

    public DateTime RequestedDate { get; } = DateTime.Now;

    public DateTime? ResponsedDate { get; private set; }

    public void Accept()
    {
        if(ResponsedDate != null || Situation != AddRequestState.WAITING) throw new DecisionAlreadyMade("Decision has already been made.");
        Situation = AddRequestState.APPROVED;
        ResponsedDate = DateTime.Now;
        AddDomainEvent(new HostSituationUpdatedEvent(Id, Situation));
    }

    public void Reject()
    {
        if(ResponsedDate != null || Situation != AddRequestState.WAITING) throw new DecisionAlreadyMade("Decision has already been made.");
        Situation = AddRequestState.REJECTED;
        ResponsedDate = DateTime.Now;
        AddDomainEvent(new HostSituationUpdatedEvent(Id, Situation));
    }

    public AddHostRequest(string ownerUserName, Owner owner, string description, decimal pricePerNight,
                int propertyAreaSize, string propertyLocation, string mainImage)
    {
        Id = Guid.NewGuid();
        OwnerUserName = ownerUserName;
        Owner = owner;
        Description = description;
        PricePerNight = pricePerNight;
        PropertyAreaSize = propertyAreaSize;
        PropertyLocation = propertyLocation;
        MainImage = mainImage;
    }

    protected AddHostRequest() { }

}

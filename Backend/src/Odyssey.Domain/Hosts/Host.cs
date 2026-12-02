using System;
using Odyssey.Domain.Users.Owners;
using NpgsqlTypes;
using Odyssey.Domain.Common;
namespace Odyssey.Domain.Hosts;

public class Host : Entity
{
    public Guid Id { get; protected set; }

    public string OwnerUserName { get; protected set; }
    public Owner Owner { get; protected set; }

    public string Description { get; protected set; }

    public decimal PricePerNight { get; protected set; }

    public int PropertyAreaSize { get; protected set; }
    public string PropertyLocation { get; protected set; }

    public string MainImage { get; protected set; }

    public ICollection<HostImages> HostImages { get; protected set; } = new List<HostImages>();

    private NpgsqlTsVector SearchVector { get;  set; }

    protected Host() { }


    public Host(string ownerUserName, Owner owner, string description, decimal pricePerNight,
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

    public void PushImage(HostImages Image)
    {
        HostImages.Add(Image);
    }

    public void UpdateDetails(string description, decimal pricePerNight)
    {
        Description = description;
        PricePerNight = pricePerNight;
    }

}

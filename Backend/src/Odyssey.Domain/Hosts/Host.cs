using System;
using Odyssey.Domain.Users.Owners;
using NpgsqlTypes;
namespace Odyssey.Domain.Hosts;

public class Host
{
    public Guid Id { get; set; }

    public string OwnerUserName { get; set; }
    public Owner Owner { get; set; }

    public string Description { get; set; }

    public decimal PricePerNight { get; set; }

    public int PropertyAreaSize { get; set; }
    public string PropertyLocation { get; set; }

    public string MainImage { get; set; }

    public ICollection<HostImages> HostImages { get; set; } = new List<HostImages>();


    public NpgsqlTsVector SearchVector { get; set; }

}

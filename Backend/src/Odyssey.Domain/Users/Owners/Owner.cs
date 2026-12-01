namespace Odyssey.Domain.Users.Owners;

public class Owner : Client
{
    // Number of host requests made so far; blocked once it reaches 5.
    public byte RequestLimet { get; set; }
}

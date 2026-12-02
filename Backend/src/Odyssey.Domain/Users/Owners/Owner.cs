using Odyssey.Domain.Exceptions;

namespace Odyssey.Domain.Users.Owners;

public class Owner : Client
{
    // Number of host requests made so far; blocked once it reaches 5.
    public byte RequestLimet { get; private set; }
    public void AddAnotherRequest()
    {
        if (RequestLimet >= 5)
            throw new OutOfHostRequestLimet($"Owner {UserName} has reached the host request limit ({5}).");
        RequestLimet++;
    } 


    private Owner() { }

    public Owner(string name, string userName, string email, string hashedPassword)
    {
        Id = Guid.NewGuid();
        Name = name;
        UserName = userName;
        Email = email;
        HashedPassword = hashedPassword;
        this.role = Role.Owner;
        RequestLimet = 0;
    }
    public Owner(User user)
    {
        Id = user.Id;
        Name = user.Name;
        UserName = user.UserName;
        Email = user.Email;
        HashedPassword = user.HashedPassword;
        this.role = Role.Owner;
        RequestLimet = 0;
    }
}

using Odyssey.Domain.Users;
namespace Odyssey.Domain.Users.Admins;

public class Admin : User
{
    private Admin() : base("", "", "", ""){ }

    public Admin(string name, string userName, string email, string hashedPassword) : base(name, userName, email, hashedPassword)
    {
        Id = Guid.NewGuid();
        Name = name;
        UserName = userName;
        Email = email;
        HashedPassword = hashedPassword;
        this.role = Role.Admin;
    }
    public Admin(User user) : base(user.Name, user.UserName, user.Email, user.HashedPassword)
    {
        Id = user.Id;
        Name = user.Name;
        UserName = user.UserName;
        Email = user.Email;
        HashedPassword = user.HashedPassword;
        this.role = Role.Owner;

    }

    public Admin(CreateAdminRequest request) : base(request.Name, request.UserName, request.Email, request.HashedPassword)
    {
    }
}

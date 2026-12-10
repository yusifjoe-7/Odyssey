
namespace Odyssey.Domain.Users.SuperUsers;

public class SuperUser : User
{
    public SuperUser(string name, string userName, string email, string hashedPassword) 
    : base(name, userName, email, hashedPassword) { }
}

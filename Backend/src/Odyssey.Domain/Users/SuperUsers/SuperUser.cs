
namespace Odyssey.Domain.Users.SuperUsers;

public class SuperUser 
{
    public int Id {get; set;}
    public string UserName {get; set;} // unique 
    public string HashedPassword { get; set; }
}

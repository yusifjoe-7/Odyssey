using System;
namespace Odyssey.Domain.Users;

 public class User
{
    public Guid Id { get; protected set; }
    public string Name { get; protected set; }
    public string UserName { get; protected set; } // unique 
    public string Email { get; protected set; }
    public string HashedPassword { get; protected set; }
    public Role role { get; protected set; }
    public DateTime CreatedAt { get; } = DateTime.UtcNow;

    protected User() { }

    public User(string name, string userName, string email, string hashedPassword)
    {
        Id = Guid.NewGuid();
        Name = name;
        UserName = userName;
        Email = email;
        HashedPassword = hashedPassword;

    }

    
}
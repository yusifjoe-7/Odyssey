namespace Odyssey.Domain.Users.Customers;

public class Customer : Client
{
    private Customer() { }

    public Customer(string name, string userName, string email, string hashedPassword)
    {
        Id = Guid.NewGuid();
        Name = name;
        UserName = userName;
        Email = email;
        HashedPassword = hashedPassword;
        this.role = Role.Customer;
    }

    public Customer(User user)
    {
        Id = user.Id;
        Name = user.Name;
        UserName = user.UserName;
        Email = user.Email;
        HashedPassword = user.HashedPassword;
        this.role = Role.Owner;
    }
}

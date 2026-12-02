using Odyssey.Domain.Users.Customers;

namespace Odyssey.Domain.Reviews.Customers;

public class CustomerReview : Review
{
    public string ToCustomerUserName { get; private set; } = null!;
    public Customer ToCustomer { get; private set; } = null!;

    // Required by EF Core for materialization
    private CustomerReview() { }

    public CustomerReview(string userName, byte rate, string description, string toCustomerUserName)
    {
        Id = Guid.NewGuid();
        UserName = userName;
        Rate = rate;
        Description = description;
        ToCustomerUserName = toCustomerUserName;
    }
}

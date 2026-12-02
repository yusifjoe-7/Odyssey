using Odyssey.Application.Common.Persistence.Interfaces;
using Odyssey.Application.Users.Registering;
using User = Odyssey.Domain.Users.User;

namespace Odyssey.Application.Users.Customers.Registering;

public class CheckNameAndEmailCustomer(ICustomerDb context, ExistChecks EX)
{
    public async Task Check(User user)
    {

        // get bouth in one query for butter performance
        var results = context.Customers.Where(a => a.Email == user.Email || a.UserName == user.UserName );
        
        EX.Check(results, user);
    }
}

using System;
using Odyssey.Application.Common.Persistence.Interfaces;
using Odyssey.Application.Users.Registering;
using Odyssey.Domain.Users.Customers;
using User = Odyssey.Domain.Users.User;
using Odyssey.Domain.Users;

namespace Odyssey.Application.Users.Customers.Registering;


public class CustomerDbRegisteringCommit(ICustomerDb context, CheckNameAndEmailCustomer Checker) : IDbRegisteringCommit
{
    public async Task<Guid> Commit(User user, CancellationToken cancellationToken)
    {
        await Checker.Check(user);

        var customer = new Customer(user);

        context.Customers.Add(customer);

        await context.SaveChangesAsync(cancellationToken);
        return user.Id;
    }
}
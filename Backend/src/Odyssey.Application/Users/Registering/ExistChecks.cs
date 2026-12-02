using Odyssey.Domain.Exceptions;

namespace Odyssey.Application.Users.Registering;

using User = Odyssey.Domain.Users.User;

public class ExistChecks
{
    public void Check(IQueryable<User>  results, User user )
    {
        foreach (var res in results)
        {
            if (res.Email == user.Email)
                throw new EmailAlreadyExistsException("this email already exists");
            else if (res.UserName == user.UserName)
                throw new UserNameAlreadyExistsExeption("this UserName already exist");
        }
    }
}

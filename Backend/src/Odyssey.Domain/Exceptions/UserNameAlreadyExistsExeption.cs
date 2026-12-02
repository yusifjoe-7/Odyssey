namespace Odyssey.Domain.Exceptions;

public class UserNameAlreadyExistsExeption : Exception
{
    public UserNameAlreadyExistsExeption(string message) : base(message) { }
}
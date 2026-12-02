namespace Odyssey.Domain.Exceptions;

public class UnkownRoleException : Exception
{
    public UnkownRoleException(string message) : base(message) { }
}

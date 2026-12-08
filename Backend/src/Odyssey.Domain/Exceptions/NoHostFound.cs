namespace Odyssey.Domain.Exceptions;

public class NoHostFound : Exception
{
    public NoHostFound() : base("NoHostFound") { }

    public NoHostFound(string message) : base(message) { }
}

namespace Odyssey.Domain.Exceptions;

public class OutOfHostRequestLimet : Exception
{
    public OutOfHostRequestLimet(string message) : base(message) { }
}

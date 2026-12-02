namespace Odyssey.Domain.Exceptions;

public class DecisionAlreadyMade : Exception
{
    public DecisionAlreadyMade() { }
    public DecisionAlreadyMade(string message) : base(message) { }
}

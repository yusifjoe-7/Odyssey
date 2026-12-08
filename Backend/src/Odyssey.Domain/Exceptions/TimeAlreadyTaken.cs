namespace Odyssey.Domain.Exceptions;

public class TimeAlreadyTaken : Exception
{
    public TimeAlreadyTaken() : base("That time is already taken.") { }

    public TimeAlreadyTaken(string message) : base(message) { }
}

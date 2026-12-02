using Odyssey.Domain.Users.Owners;

namespace Odyssey.Domain.Reviews.Owners;

public class OwnerReview : Review
{
    public string ToOwnerUserName { get; private set; } = null!;
    public Owner ToOwner { get; private set; } = null!;

    // Required by EF Core for materialization
    private OwnerReview() { }

    public OwnerReview(string userName, byte rate, string description, string toOwnerUserName)
    {
        Id = Guid.NewGuid();
        UserName = userName;
        Rate = rate;
        Description = description;
        ToOwnerUserName = toOwnerUserName;
    }
}

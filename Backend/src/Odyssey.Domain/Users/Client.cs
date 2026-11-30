using Odyssey.Domain.Support;
using Odyssey.Domain.Users;

namespace Odyssey.Domain.Users;

public class Client : User
{
    public ICollection<Issue> OpendIssues {get; set;} = new List<Issue>();

    public string? ImageKey { get; set; }
}

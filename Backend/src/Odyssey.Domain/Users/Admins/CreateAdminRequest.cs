
using Odyssey.Domain.Common;
using Odyssey.Domain.Users;
using Odyssey.Domain.Exceptions;
using Odyssey.Domain.Common.Interfaces;
using Odyssey.Domain.Users.Admins.Event;

namespace Odyssey.Domain.Users.Admins;

public class CreateAdminRequest : Admin
{
    public AddRequestState Situation { get; private set; }= AddRequestState.WAITING;

    public DateTime RequestedDate { get; } = DateTime.Now;

    public DateTime? ResponsedDate { get; private set; }

    public string? DecideWithUser { get; private set; }

    private readonly List<IDomainEvent> _domainEvents = [];

    public IReadOnlyCollection<IDomainEvent> DomainEvents
        => _domainEvents.AsReadOnly();

    protected void AddDomainEvent(IDomainEvent domainEvent)
    {
        _domainEvents.Add(domainEvent);
    }

    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }

    private CreateAdminRequest() : base("", "", "", "") { }

    public CreateAdminRequest(string name, string userName, string email, string hashedPassword) : base(name, userName, email, hashedPassword)
    {
        Id = Guid.NewGuid();
        Name = name;
        UserName = userName;
        Email = email;
        HashedPassword = hashedPassword;
        this.role = Role.Admin;
    }
    
    public void Accept(string DecideWithUser)
    {
        if(ResponsedDate != null || Situation != AddRequestState.WAITING) throw new DecisionAlreadyMade("Decision has already been made.");
        Situation = AddRequestState.APPROVED;
        ResponsedDate = DateTime.Now;
        this.DecideWithUser = DecideWithUser;
        AddDomainEvent(new AdminSituationUpdatedEvent(Id, Situation));
    }

    public void Reject(string DecideWithUser)
    {
        if(ResponsedDate != null || Situation != AddRequestState.WAITING) throw new DecisionAlreadyMade("Decision has already been made.");
        Situation = AddRequestState.REJECTED;
        ResponsedDate = DateTime.Now;
        this.DecideWithUser = DecideWithUser;
        AddDomainEvent(new AdminSituationUpdatedEvent(Id, Situation));
    }


    public CreateAdminRequest(User user) : base(user.Name, user.UserName, user.Email, user.HashedPassword)
    {
        Id = user.Id;
        Name = user.Name;
        UserName = user.UserName;
        Email = user.Email;
        HashedPassword = user.HashedPassword;
        this.role = Role.Admin;
    }
}

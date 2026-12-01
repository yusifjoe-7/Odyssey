using FluentValidation;

namespace Odyssey.Application.Users.Admins.AddHostRequest;

public class AddHostRequestQueryValidation : AbstractValidator<AddHostRequestQuery>
{
    public AddHostRequestQueryValidation()
    {
        RuleFor(q => q.NumberOfPages)
            .GreaterThanOrEqualTo(5)
            .WithMessage("NumberOfPages must be >= 5");
    }
}

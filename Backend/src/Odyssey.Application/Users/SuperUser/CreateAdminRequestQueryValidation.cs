using FluentValidation;

namespace Odyssey.Application.Users.SuperUser;

public class CreateAdminRequestQueryValidation : AbstractValidator<CreateAdminRequestQuery>
{
    public CreateAdminRequestQueryValidation()
    {
        RuleFor(q => q.NumberOfPages)
            .GreaterThanOrEqualTo(5)
            .WithMessage("NumberOfPages must be >= 5");
    }
}

using FluentValidation;
using Odyssey.Application.Users.SuperUser.CreateAdminRequestQuery;

namespace Odyssey.Application.Users.SuperUser.CreateAdminRequestQuery;

public class CreateAdminRequestQueryValidation : AbstractValidator<CreateAdminRequestQuery>
{
    public CreateAdminRequestQueryValidation()
    {
        RuleFor(q => q.NumberOfPages)
            .GreaterThanOrEqualTo(5)
            .WithMessage("NumberOfPages must be >= 5");
    }
}

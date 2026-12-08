using FluentValidation;

namespace Odyssey.Application.Users.Customers.CreateReservation;

public class CreateReservationValidation : AbstractValidator<CreateReservationCommand>
{
    public CreateReservationValidation()
    {
        RuleFor(c => c.HostId)
            .NotEmpty();

        RuleFor(c => c.From)
            .NotEmpty();

        RuleFor(c => c.To)
            .NotEmpty();

        RuleFor(c => c.To)
            .GreaterThanOrEqualTo(c => c.From)
            .WithMessage("The end date must be on or after the start date.");
    }
}

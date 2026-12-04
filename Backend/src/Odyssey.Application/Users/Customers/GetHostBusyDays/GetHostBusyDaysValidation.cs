using System.ComponentModel.DataAnnotations;
using FluentValidation;

namespace Odyssey.Application.Users.Customers.GetHostBusyDays;

public class GetHostBusyDaysValidator : AbstractValidator<GetHostBusyDaysCommand>
{
    public GetHostBusyDaysValidator()
    {
        RuleFor(x => x.to)
            .GreaterThanOrEqualTo(x => x.from)
            .WithMessage("The end date must be on or after the start date.");

        RuleFor(x => x.to)
            .Must((command, to) => to <= command.from.AddMonths(3))
            .WithMessage("You can request at most 3 months at a time.");
    }
}

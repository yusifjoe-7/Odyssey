using FluentValidation;

namespace Odyssey.Application.Search.NormalSearch;

public class SearchCommandValidation : AbstractValidator<SearchCommand>
{
    public SearchCommandValidation()
    {
        RuleFor(c => c.q)
            .MaximumLength(100)
            .WithMessage("q is too long (max 100)");
    }
}

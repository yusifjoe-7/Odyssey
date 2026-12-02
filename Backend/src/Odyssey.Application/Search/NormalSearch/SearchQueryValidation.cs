using FluentValidation;

namespace Odyssey.Application.Search.NormalSearch;

public class SearchQueryValidation : AbstractValidator<SearchQuery>
{
    public SearchQueryValidation()
    {
        RuleFor(c => c.q)
            .MaximumLength(100)
            .WithMessage("q is too long (max 100)");
    }
}

using FluentValidation;
using LemonadeEmporium.Application.Orders.Queries;

namespace LemonadeEmporium.Application.Validation;

public class ListOrdersValidator : AbstractValidator<ListOrdersQuery>
{
    public ListOrdersValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThan(0)
            .WithMessage("Page must be greater than zero");

        RuleFor(x => x.PageSize)
            .GreaterThan(0)
            .LessThanOrEqualTo(100)
            .WithMessage("PageSize must be between 1 and 100");

        When(x => x.MinTotal.HasValue, () =>
        {
            RuleFor(x => x.MinTotal)
                .GreaterThanOrEqualTo(0)
                .WithMessage("MinTotal cannot be negative");
        });

        When(x => x.MaxTotal.HasValue, () =>
        {
            RuleFor(x => x.MaxTotal)
                .GreaterThanOrEqualTo(0)
                .WithMessage("MaxTotal cannot be negative");
        });

        When(x => x.MinTotal.HasValue && x.MaxTotal.HasValue, () =>
        {
            RuleFor(x => x.MinTotal)
                .LessThanOrEqualTo(x => x.MaxTotal)
                .WithMessage("MinTotal must be less than or equal to MaxTotal");
        });
    }
}

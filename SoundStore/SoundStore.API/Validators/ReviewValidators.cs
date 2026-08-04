using FluentValidation;
using SoundStore.API.Interfaces;

namespace SoundStore.API.Validators;

public class CreateReviewDtoValidator : AbstractValidator<CreateReviewDto>
{
    public CreateReviewDtoValidator()
    {
        RuleFor(r => r.ProductId).GreaterThan(0);
        RuleFor(r => r.Rating).InclusiveBetween(1, 5);
        RuleFor(r => r.Title).MaximumLength(100);
        RuleFor(r => r.Comment).MaximumLength(2000);
    }
}

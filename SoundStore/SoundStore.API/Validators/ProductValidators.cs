using FluentValidation;
using SoundStore.API.DTOs;

namespace SoundStore.API.Validators;

public class CreateProductDtoValidator : AbstractValidator<CreateProductDto>
{
    public CreateProductDtoValidator()
    {
        RuleFor(p => p.Name).NotEmpty().MaximumLength(200);
        RuleFor(p => p.Description).MaximumLength(2000);
        RuleFor(p => p.Price).GreaterThan(0);
        RuleFor(p => p.CompareAtPrice).GreaterThan(0).When(p => p.CompareAtPrice.HasValue);
        RuleFor(p => p.StockQuantity).GreaterThanOrEqualTo(0);
        RuleFor(p => p.Sku).MaximumLength(50);
        RuleFor(p => p.CategoryId).GreaterThan(0);
        RuleFor(p => p.BrandId).GreaterThan(0);
    }
}

public class UpdateProductDtoValidator : AbstractValidator<UpdateProductDto>
{
    public UpdateProductDtoValidator()
    {
        RuleFor(p => p.Name).NotEmpty().MaximumLength(200);
        RuleFor(p => p.Description).MaximumLength(2000);
        RuleFor(p => p.Price).GreaterThan(0);
        RuleFor(p => p.CompareAtPrice).GreaterThan(0).When(p => p.CompareAtPrice.HasValue);
        RuleFor(p => p.StockQuantity).GreaterThanOrEqualTo(0);
        RuleFor(p => p.Sku).MaximumLength(50);
        RuleFor(p => p.CategoryId).GreaterThan(0);
        RuleFor(p => p.BrandId).GreaterThan(0);
    }
}

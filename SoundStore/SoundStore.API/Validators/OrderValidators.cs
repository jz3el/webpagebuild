using FluentValidation;
using SoundStore.API.Interfaces;
using SoundStore.API.Models;

namespace SoundStore.API.Validators;

public class CreateOrderDtoValidator : AbstractValidator<CreateOrderDto>
{
    public CreateOrderDtoValidator()
    {
        RuleFor(o => o.ShippingAddressId).GreaterThan(0);
        RuleFor(o => o.BillingAddressId).GreaterThan(0);
        RuleFor(o => o.Notes).MaximumLength(500);
    }
}

public class UpdateOrderStatusDtoValidator : AbstractValidator<UpdateOrderStatusDto>
{
    public UpdateOrderStatusDtoValidator()
    {
        RuleFor(o => o.Status)
            .NotEmpty()
            .Must(status => Enum.TryParse<OrderStatus>(status, true, out _))
            .WithMessage("Status must be a valid order status.");
    }
}

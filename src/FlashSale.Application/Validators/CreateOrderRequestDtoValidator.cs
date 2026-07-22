using FlashSale.Application.DTOs.Orders;
using FluentValidation;

namespace FlashSale.Application.Validators;

public class CreateOrderRequestDtoValidator : AbstractValidator<CreateOrderRequestDto>
{
    public CreateOrderRequestDtoValidator()
    {
        RuleFor(x => x.FlashSaleItemId)
            .NotEmpty().WithMessage("FlashSaleItemId is required.");

        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("Quantity must be greater than 0.")
            .LessThanOrEqualTo(10).WithMessage("Quantity cannot exceed 10 items per flash sale purchase.");
    }
}

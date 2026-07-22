using FlashSale.Application.DTOs.FlashSale;
using FluentValidation;

namespace FlashSale.Application.Validators;

public class CreateFlashSaleRequestDtoValidator : AbstractValidator<CreateFlashSaleRequestDto>
{
    public CreateFlashSaleRequestDtoValidator()
    {
        RuleFor(x => x.ProductId)
            .NotEmpty().WithMessage("ProductId is required.");

        RuleFor(x => x.SalePrice)
            .GreaterThan(0).WithMessage("Sale price must be greater than 0.");

        RuleFor(x => x.FlashStock)
            .GreaterThan(0).WithMessage("Flash stock allocated must be greater than 0.");

        RuleFor(x => x.EndTimeUtc)
            .GreaterThan(x => x.StartTimeUtc).WithMessage("End time must be after start time.");
    }
}

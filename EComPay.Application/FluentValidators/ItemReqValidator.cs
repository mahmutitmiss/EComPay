using EComPay.Application.Contracts;
using FluentValidation;

namespace EComPay.Application.FluentValidators;

public class ItemReqValidator : AbstractValidator<OrderItemRequestDto>
{
    public ItemReqValidator()
    {
        RuleFor(x => x.ProductId)
            .NotEmpty().WithMessage("A valid product must be selected.");

        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("Quantity must be greater than zero.");
    }

}
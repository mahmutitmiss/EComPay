using EComPay.Application.Contracts;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EComPay.Application.FluentValidators
{
    public class OrderValidator : AbstractValidator<AddOrderDto>
    {
        public OrderValidator()
        {
            RuleFor(x => x.BuyerId)
                .NotEmpty().WithMessage("A valid buyer ID is required.");

            RuleFor(x => x.Items)
                .NotEmpty().WithMessage("The order must include at least one item.");

            RuleForEach(x => x.Items)
                .SetValidator(new ItemReqValidator());
        }

    }
}

using System.Linq;
using App.Application.Dtos.Orders;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace App.Dash.Api.Validators
{
    public class CreateOrderRequestValidator : AbstractValidator<CreateOrderRequest>
    {
        public CreateOrderRequestValidator(IStringLocalizer localizer)
        {
            RuleFor(x => x.CustomerId)
                .NotEmpty()
                .WithMessage(localizer["OrderCustomerRequired"]);

            RuleFor(x => x.Products)
                .NotNull().WithMessage(localizer["OrderProductsRequired"])
                .Must(products => products != null && products.Any())
                .WithMessage(localizer["OrderProductsRequired"]);

            RuleForEach(x => x.Products)
                .ChildRules(product =>
                {
                    product.RuleFor(p => p.ProductId)
                        .NotEmpty()
                        .WithMessage(localizer["OrderProductIdRequired"]);

                    product.RuleFor(p => p.Quantity)
                        .GreaterThan(0)
                        .WithMessage(localizer["OrderProductQuantityInvalid"]);
                });
        }
    }
}


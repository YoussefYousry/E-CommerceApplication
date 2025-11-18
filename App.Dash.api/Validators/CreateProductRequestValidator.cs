using App.Application.Dtos.Products;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace App.Dash.Api.Validators
{
    public class CreateProductRequestValidator : AbstractValidator<CreateProductRequest>
    {
        public CreateProductRequestValidator(IStringLocalizer localizer)
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage(localizer["ProductNameRequired"]);

            RuleFor(x => x.Description)
                .NotEmpty()
                .WithMessage(localizer["ProductDescriptionRequired"]);

            RuleFor(x => x.Price)
                .GreaterThan(0)
                .WithMessage(localizer["ProductPriceInvalid"]);

            RuleFor(x => x.Stock)
                .GreaterThanOrEqualTo(0)
                .WithMessage(localizer["ProductStockInvalid"]);
        }
    }
}


using App.Application.Dtos.Customers;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace App.Dash.Api.Validators
{
    public class CreateCustomerRequestValidator : AbstractValidator<CreateCustomerRequest>
    {
        public CreateCustomerRequestValidator(IStringLocalizer localizer)
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage(localizer["CustomerNameRequired"]);

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage(localizer["CustomerEmailRequired"])
                .EmailAddress().WithMessage(localizer["CustomerEmailInvalid"]);
        }
    }
}


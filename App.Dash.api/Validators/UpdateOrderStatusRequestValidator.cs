using App.Application.Dtos.Orders;
using App.Domain.Consts;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace App.Dash.Api.Validators
{
    public class UpdateOrderStatusRequestValidator : AbstractValidator<UpdateOrderStatusRequest>
    {
        public UpdateOrderStatusRequestValidator(IStringLocalizer localizer)
        {
            RuleFor(x => x.Status)
                .NotEmpty().WithMessage(localizer["OrderStatusRequired"])
                .Must(status => OrderStatus.IsValid(status))
                .WithMessage(localizer["OrderStatusInvalid"]);
        }
    }
}


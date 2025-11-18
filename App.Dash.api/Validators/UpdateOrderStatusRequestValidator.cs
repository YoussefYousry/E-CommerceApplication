using App.Domain.Consts;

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


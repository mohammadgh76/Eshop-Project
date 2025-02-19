using FluentValidation;

namespace Shop.Application.Order.DecreaseOrderItemCount
{
    public class DecreaseOrderItemCountCommandValidator : AbstractValidator<DecreaseOrderItemCountCommand>
    {
        public DecreaseOrderItemCountCommandValidator()
        {
            RuleFor(r => r.Count).GreaterThanOrEqualTo(1).WithMessage($"تعداد باید بیشتر از یک باشد");
        }
    }

}

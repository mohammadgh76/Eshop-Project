using FluentValidation;

namespace Shop.Application.Order.IncreaseOrderItemCounts
{
    public class IncreaseOrderItemCountCommandValidator : AbstractValidator<IncreaseOrderItemCountCommand>
    {
        public IncreaseOrderItemCountCommandValidator()
        {
            RuleFor(r => r.Count).GreaterThanOrEqualTo(1).WithMessage($"تعداد باید بیشتر از یک باشد");
        }
    }
}




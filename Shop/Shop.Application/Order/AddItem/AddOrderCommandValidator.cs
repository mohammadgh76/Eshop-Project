using FluentValidation;

namespace Shop.Application.Order.AddItem
{
    public class AddOrderCommandValidator : AbstractValidator<AddOrderCommand> 
    {
        public AddOrderCommandValidator()
        {
            RuleFor(r=> r.Count).GreaterThanOrEqualTo(1).WithMessage($"تعداد باید بیشتر از یک باشد");
        }
    }
}

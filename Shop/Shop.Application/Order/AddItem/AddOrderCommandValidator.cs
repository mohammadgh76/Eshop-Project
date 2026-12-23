using FluentValidation;

namespace Shop.Application.Order.AddItem
{
    public class AddOrderCommandValidator : AbstractValidator<AddOrderCommand> 
    {
        public AddOrderCommandValidator()
        {
            RuleFor(r=> r.Count).GreaterThanOrEqualTo(0).WithMessage($"تعداد باید بیشتر از صفر باشد");
        }
    }
}

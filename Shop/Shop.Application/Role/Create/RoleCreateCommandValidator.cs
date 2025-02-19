using Common.Application;
using FluentValidation;

namespace Shop.Application.Role.Create
{
    public class RoleCreateCommandValidator: AbstractValidator<RoleCreateCommand>
    {
        public RoleCreateCommandValidator()
        {
            RuleFor(role => role.Title).NotEmpty().NotNull().WithMessage(ValidationMessages.required("عنوان"));
        }
    }
}

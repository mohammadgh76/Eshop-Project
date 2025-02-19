using Common.Application;
using FluentValidation;
using Shop.Domain.RoleAgg.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Application.Role.Edit
{
    public class RoleEditCommand : IBaseCommand
    {
        public RoleEditCommand(string title, List<Permission> permissions)
        {
            Title = title;
            Permissions = permissions;
        }

        public long Id { get; set; }
        public string Title { get; set; }
        public List<Permission> Permissions { get; set; }
    }

    internal class RoleEditCommandValidator : AbstractValidator<RoleEditCommand>
    {
        public RoleEditCommandValidator()
        {
            RuleFor(role => role.Title).NotEmpty().NotNull().WithMessage(ValidationMessages.required("عنوان"));
        }
    }
}

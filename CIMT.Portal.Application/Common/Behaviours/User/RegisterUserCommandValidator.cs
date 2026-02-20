using CIMT.Portal.Application.Common.Commands.User;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Application.Common.Behaviours.User;
public class RegisterUserCommandValidator : BaseCommandValidator<RegisterUserCommand>
{
    protected override void ConfigureSpecificRules()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("First name is required.")
            .MaximumLength(100).WithMessage("First name must be less than or equal to 100 characters.");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Last name is required.")
            .MaximumLength(100).WithMessage("Last name must be less than or equal to 100 characters.");

        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("Phone number is required.")
            .Matches(@"^\d+$").WithMessage("Phone number must contain only digits.")
            .Length(10).WithMessage("Phone number must be exactly 10 digits.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required.")
            .MinimumLength(6).WithMessage("Password must be at least 6 characters long.")
            .MaximumLength(50).WithMessage("Password must be less than or equal to 50 characters.");

        RuleFor(x => x.UId)
            .NotEmpty().WithMessage("UId is required.")
            .MinimumLength(6).WithMessage("UId must be at least 6 characters long.")
            .MaximumLength(30).WithMessage("UId must be less than or equal to 30 characters.");
        RuleFor(x => x.UserImage)
           .NotEmpty().WithMessage("CleanImage is required.")
           .Must(BeValidImage).WithMessage("CleanImage must be a valid image file (JPEG, PNG, or JPG).");
    }
}

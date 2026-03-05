using CIMT.Portal.Application.Common.Commands.Auth;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Application.Common.Behaviours.Auth;
public class SignInAuthCommandValidator : BaseCommandValidator<SignInAuthCommand>
{    
    protected override void ConfigureSpecificRules()
    {
        /*
        RuleFor(x => x.LoginId)
            .NotEmpty().WithMessage($"LoginId is required.")
            .Must(p => p.All(char.IsDigit)).WithMessage("LoginId must be numeric.");            
        */
        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required.");
        /*
        RuleFor(x=>x.UId)
            .NotEmpty().WithMessage("UId is required.")
            .Must(p => p.All(char.IsDigit)).WithMessage("UId must be numeric.");
        */
        //.MinimumLength(6).WithMessage("Password must be at least 6 characters long.");
    }
}

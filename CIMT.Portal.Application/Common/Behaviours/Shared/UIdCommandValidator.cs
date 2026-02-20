using CIMT.Portal.Application.Common.Commands.Shared;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Application.Common.Behaviours.Shared;
public class UIdCommandValidator : AbstractValidator<UIdCommand>
{
    public UIdCommandValidator()
    {
        RuleFor(x => x.UId)
            .NotEmpty().WithMessage("UId is required.");
    }
}

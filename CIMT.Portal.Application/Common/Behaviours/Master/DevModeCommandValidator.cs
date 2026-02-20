using CIMT.Portal.Application.Common.Commands.Master;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Application.Common.Behaviours.Master;
public class DevModeCommandValidator : BaseCommandValidator<DevModeCommand>
{
    protected override void ConfigureSpecificRules()
    {
        RuleFor(x => x.UID)
            .NotEmpty().WithMessage("UID is required.");

        RuleFor(x => x.FetchDate)
            .NotEmpty().WithMessage("FetchDate is required");
    }
}

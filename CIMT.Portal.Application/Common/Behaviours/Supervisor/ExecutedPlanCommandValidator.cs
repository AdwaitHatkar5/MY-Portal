using CIMT.Portal.Application.Common.Commands.Supervisor;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Application.Common.Behaviours.Supervisor;
internal class ExecutedPlanCommandValidator : BaseCommandValidator<ExecutedPlanCommand>
{    
    protected override void ConfigureSpecificRules()
    {
        RuleFor(x => x.VillageCode)
            .NotEmpty().WithMessage("VillageCode is required.");
        RuleFor(x => x.PlanCode)
            .NotEmpty().WithMessage("PlanCode is required.");
    }
}
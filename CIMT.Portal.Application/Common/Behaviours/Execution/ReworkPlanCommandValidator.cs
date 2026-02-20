using CIMT.Portal.Application.Common.Commands.Reallocation;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Application.Common.Behaviours.Execution;
public class ReworkPlanCommandValidator : BaseCommandValidator<ReworkPlanCommand>
{
    protected override void ConfigureSpecificRules()
    {
        RuleFor(x => x.VillageCode)
            .NotEmpty().WithMessage("VillageCode is required.");
        RuleFor(x => x.PlanCode)
            .NotEmpty().WithMessage("PlanCode is required.");
    }
}

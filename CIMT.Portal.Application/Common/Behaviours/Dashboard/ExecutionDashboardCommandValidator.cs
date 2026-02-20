using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static CIMT.Portal.Application.Common.Commands.Dashboard.ExecutionDashboardCommand;

namespace CIMT.Portal.Application.Common.Behaviours.Dashboard;
public class ExecutionDashboardCommandValidator
{
    public class ExecutionSummaryCommandValidator : BaseCommandValidator<ExecutionSummaryCommand>
    {
        protected override void ConfigureSpecificRules()
        {
            RuleFor(x => x.ProjectId)
                .NotEmpty().WithMessage("ProjectId is required.")
                .Must(p => p.All(char.IsDigit)).WithMessage("ProjectId must be numeric.");
            RuleFor(x => x.StartDate)
                .NotEmpty().WithMessage("StartDate is required.")
                .Must(BeAValidDate).WithMessage("StartDate must be a valid date in the format YYYY-MM-DD.");
            RuleFor(x => x.EndDate)
                .NotEmpty().WithMessage("EndDate is required.")
                .Must(BeAValidDate).WithMessage("EndDate must be a valid date in the format YYYY-MM-DD.");
        }
    }
    public class ExecutionSummaryDetailsCommandValidator : BaseCommandValidator<ExecutionSummaryDetailsCommand>
    {
        protected override void ConfigureSpecificRules()
        {
            RuleFor(x => x.ProjectId)
                .NotEmpty().WithMessage("ProjectId is required.")
                .Must(p => p.All(char.IsDigit)).WithMessage("ProjectId must be numeric.");
            RuleFor(x => x.StartDate)
                .NotEmpty().WithMessage("StartDate is required.")
                .Must(BeAValidDate).WithMessage("StartDate must be a valid date in the format YYYY-MM-DD.");
            RuleFor(x => x.EndDate)
                .NotEmpty().WithMessage("EndDate is required.")
                .Must(BeAValidDate).WithMessage("EndDate must be a valid date in the format YYYY-MM-DD.");
            RuleFor(x => x.Flag)
                .NotEmpty().WithMessage("Flag is required.");
        }
    }
}

using CIMT.Portal.Application.Common.Commands.Master;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Application.Common.Behaviours.Master;
public class PostReccaRemarkCommandValidator : BaseCommandValidator<PostReccaRemarkCommand>
{
    protected override void ConfigureSpecificRules()
    {
        RuleFor(x => x.ProjectId)
            .NotEmpty().WithMessage("ProjectId is required.");
    }
}

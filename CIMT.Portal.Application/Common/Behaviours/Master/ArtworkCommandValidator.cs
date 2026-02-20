using CIMT.Portal.Application.Common.Commands.Master;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Application.Common.Behaviours.Master;
public class ArtworkCommandValidator : BaseCommandValidator<ArtworkCommand>
{
    protected override void ConfigureSpecificRules()
    {
        RuleFor(x => x.ArtworkId)
            .NotEmpty().WithMessage("ArtworkId is required.");
    }
}

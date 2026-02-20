using CIMT.Portal.Application.Common.Commands.Supervisor;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Application.Common.Behaviours.Supervisor;
public class PostReccaPrintsUploadCommandValidator : BaseCommandValidator<PostReccaPrintsUploadCommand>
{
    protected override void ConfigureSpecificRules()
    {
        RuleFor(x => x.PrintId)
            .NotEmpty().WithMessage("PrintId is required.");
        RuleFor(x => x.PrintNo)
            .NotEmpty().WithMessage("PrintNo is required.");
        RuleFor(x => x.PlanCode)
            .NotEmpty().WithMessage("PlanCode is required.");
        RuleFor(x => x.NearImage)
            .NotEmpty().WithMessage("NearImage is required.")
            .Must(BeValidImage).WithMessage("NearImage must be a valid image file (JPEG, PNG, or JPG).");
        RuleFor(x => x.FarImage)
            .NotEmpty().WithMessage("FarImage is required.")
            .Must(BeValidImage).WithMessage("FarImage must be a valid image file (JPEG, PNG, or JPG).");
        RuleFor(x => x.Near_Latitude)
            .NotEmpty().WithMessage("Near_Latitude is required.")
            .Must(BeValidLatitude).WithMessage("Near_Latitude must be a valid latitude value between -90 and 90.");
        RuleFor(x => x.Near_Longitude)
            .NotEmpty().WithMessage("Near_Longitude is required.")
            .Must(BeValidLongitude).WithMessage("Near_Longitude must be a valid longitude value between -180 and 180.");
        RuleFor(x => x.Far_Latitude)
            .NotEmpty().WithMessage("Far_Latitude is required.")
            .Must(BeValidLatitude).WithMessage("Far_Latitude must be a valid latitude value between -90 and 90.");
        RuleFor(x => x.Far_Longitude)
            .NotEmpty().WithMessage("Far_Longitude is required.")
            .Must(BeValidLongitude).WithMessage("Far_Longitude must be a valid longitude value between -180 and 180.");
        RuleFor(x => x.VillageCode)
            .NotEmpty().WithMessage("VillageCode is required.");
        RuleFor(x => x.Remark);
        RuleFor(x => x.ExecutionDate)
            .NotEmpty().WithMessage("ExecutionDate is required.")
            .Must(BeAValidDateTime).WithMessage("ExecutionDate must be a valid date in the format YYYY-MM-DD HH:MM:SS.");
        RuleFor(x => x.UploadDate)
            .NotEmpty().WithMessage("UploadDate is required.")
            .Must(BeAValidDateTime).WithMessage("UploadDate must be a valid date in the format YYYY-MM-DD HH:MM:SS.");
    }
}

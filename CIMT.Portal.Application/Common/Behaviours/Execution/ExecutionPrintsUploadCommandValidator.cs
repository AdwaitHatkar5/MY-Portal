using CIMT.Portal.Application.Common.Commands.Execution;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Application.Common.Behaviours.Execution;
public class ExecutionPrintsUploadCommandValidator : BaseCommandValidator<ExecutionPrintsUploadCommand>
{    
    protected override void ConfigureSpecificRules()
    {
        RuleFor(x => x.ServerPlanId)
            .NotEmpty().WithMessage("ServerPlanId must be greater than 0.");
        RuleFor(x => x.PlanCode)
            .NotEmpty().WithMessage("PlanCode is required.");
        RuleFor(x => x.PrintNo)
            .NotEmpty().WithMessage("PrintNo is required.");
        RuleFor(x => x.Address)
            .NotEmpty().WithMessage("Address is required.");
        RuleFor(x => x.ExecutionDate)
            .NotEmpty().WithMessage("ExecutionDate is required.")
            .Must(BeAValidDateTime).WithMessage("ExecutionDate must be a valid date in the format YYYY-MM-DD HH:MM:SS.");
        RuleFor(x => x.UploadDate)
            .NotEmpty().WithMessage("UploadDate is required.")
            .Must(BeAValidDateTime).WithMessage("UploadDate must be a valid date in the format YYYY-MM-DD HH:MM:SS.");
        RuleFor(x => x.CleanImage)
            .NotEmpty().WithMessage("CleanImage is required.")
            .Must(BeValidImage).WithMessage("CleanImage must be a valid image file (JPEG, PNG, or JPG).");
        RuleFor(x => x.Clean_Latitude)
            .NotEmpty().WithMessage("Clean_Latitude is required.")
            .Must(BeValidLatitude).WithMessage("Clean_Latitude must be a valid latitude value between -90 and 90.");
        RuleFor(x => x.Clean_Longitude)
            .NotEmpty().WithMessage("Clean_Longitude is required.")
            .Must(BeValidLongitude).WithMessage("Clean_Longitude must be a valid longitude value between -180 and 180.");
        RuleFor(x => x.WBImage)
            .NotEmpty().WithMessage("WBImage is required.")
            .Must(BeValidImage).WithMessage("WBImage must be a valid image file (JPEG, PNG, or JPG).");
        RuleFor(x => x.WB_Latitude)
            .NotEmpty().WithMessage("WB_Latitude is required.")
            .Must(BeValidLatitude).WithMessage("WB_Latitude must be a valid latitude value between -90 and 90.");
        RuleFor(x => x.WB_Longitude)
            .NotEmpty().WithMessage("WB_Longitude is required.")
            .Must(BeValidLongitude).WithMessage("WB_Longitude must be a valid longitude value between -180 and 180.");
        RuleFor(x => x.SprayImage)
            .NotEmpty().WithMessage("SprayImage is required.")
            .Must(BeValidImage).WithMessage("SprayImage must be a valid image file (JPEG, PNG, or JPG).");
        RuleFor(x => x.Spray_Latitude)
            .NotEmpty().WithMessage("Spray_Latitude is required.")
            .Must(BeValidLatitude).WithMessage("Spray_Latitude must be a valid latitude value between -90 and 90.");
        RuleFor(x => x.Spray_Longitude)
            .NotEmpty().WithMessage("Spray_Longitude is required.")
            .Must(BeValidLongitude).WithMessage("Spray_Longitude must be a valid longitude value between -180 and 180.");
        RuleFor(x => x.NearImage)
            .NotEmpty().WithMessage("NearImage is required.")
            .Must(BeValidImage).WithMessage("NearImage must be a valid image file (JPEG, PNG, or JPG).");
        RuleFor(x => x.Near_Latitude)
            .NotEmpty().WithMessage("Near_Latitude is required.")
            .Must(BeValidLatitude).WithMessage("Near_Latitude must be a valid latitude value between -90 and 90.");
        RuleFor(x => x.Near_Longitude)
            .NotEmpty().WithMessage("Near_Longitude is required.")
            .Must(BeValidLongitude).WithMessage("Near_Longitude must be a valid longitude value between -180 and 180.");
        RuleFor(x => x.FarImage)
            .NotEmpty().WithMessage("FarImage is required.")
            .Must(BeValidImage).WithMessage("FarImage must be a valid image file (JPEG, PNG, or JPG).");
        RuleFor(x => x.Far_Latitude)
            .NotEmpty().WithMessage("Far_Latitude is required.")
            .Must(BeValidLatitude).WithMessage("Far_Latitude must be a valid latitude value between -90 and 90.");
        RuleFor(x => x.Far_Longitude)
            .NotEmpty().WithMessage("Far_Longitude is required.")
            .Must(BeValidLongitude).WithMessage("Far_Longitude must be a valid longitude value between -180 and 180.");
        RuleFor(x => x.NewImage6)
            .NotEmpty().WithMessage("NewImage6 is required.")
            .Must(BeValidImage).WithMessage("NewImage6 must be a valid image file (JPEG, PNG, or JPG).");
        RuleFor(x => x.New6_Latitude)
            .NotEmpty().WithMessage("New6_Latitude is required.")
            .Must(BeValidLatitude).WithMessage("New6_Latitude must be a valid latitude value between -90 and 90.");
        RuleFor(x => x.New6_Longitude)
            .NotEmpty().WithMessage("New6_Longitude is required.")
            .Must(BeValidLongitude).WithMessage("New6_Longitude must be a valid longitude value between -180 and 180.");
        RuleFor(x => x.NewImage7)
            .NotEmpty().WithMessage("NewImage7 is required.")
            .Must(BeValidImage).WithMessage("NewImage7 must be a valid image file (JPEG, PNG, or JPG).");
        RuleFor(x => x.New7_Latitude)
            .NotEmpty().WithMessage("New7_Latitude is required.")
            .Must(BeValidLatitude).WithMessage("New7_Latitude must be a valid latitude value between -90 and 90.");
        RuleFor(x => x.New7_Longitude)
            .NotEmpty().WithMessage("New7_Longitude is required.")
            .Must(BeValidLongitude).WithMessage("New7_Longitude must be a valid longitude value between -180 and 180.");
    }
}

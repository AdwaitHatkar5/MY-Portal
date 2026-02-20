using ImageMagick;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Application.Common.DTO.Execution;
public record ExecutionPrintsUploadDTO
{
    public string? ServerPlanId { get; init; }
    public string? PlanCode { get; init; }
    public string? PrintId { get; init; }
    public string? PrintNo { get; init; }
    public string? UId { get; init; }
    public string? Message { get; init; }
}

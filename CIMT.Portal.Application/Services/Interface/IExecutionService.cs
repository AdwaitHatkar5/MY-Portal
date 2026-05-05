using CIMT.Portal.Application.Common.Commands.Execution;
using CIMT.Portal.Application.Common.Commands.Reallocation;
using CIMT.Portal.Application.Common.Commands.Shared;
using CIMT.Portal.Application.Common.DTO.Execution;
using CIMT.Portal.Application.Common.DTO.Master;
using CIMT.Portal.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Application.Services.Interface;

public interface IExecutionService
{
    Task<Result<IEnumerable<PendingPlanDTO>>> GetPendingPlansAsync(PendingPlanCommand command);
    Task<Result<ExecutionPrintsUploadDTO>> PostExecutionPrintsUpload(ExecutionPrintsUploadCommand command);
    Task<Result<ExecutionPrintsUploadDTO>> ResendPostExecutionPrintsUpload(ExecutionPrintsUploadCommand command);
    Task<Result<IEnumerable<ReallocationPlanDTO>>> GetReworkPlan(ReworkPlanCommand command);
    Task<Result<ExecutionPrintsUploadDTO>> ReworkExecutionPrintsUpload(ExecutionPrintsUploadCommand command);
    Task<object> GetPlanPointers(MapPointerCommand command);
    Task<object> PostPrintPointers(PrintMapPointerCommand command);
}

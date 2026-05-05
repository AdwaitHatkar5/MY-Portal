using CIMT.Portal.Application.Common.Commands.Execution;
using CIMT.Portal.Application.Common.Commands.Reallocation;
using CIMT.Portal.Application.Common.Commands.Shared;
using CIMT.Portal.Application.Common.DTO.Execution;
using CIMT.Portal.Application.Common.DTO.Master;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Application.Common.Interfaces;

public interface IExecutionRepository
{
    Task<IEnumerable<PendingPlanDTO>> GetPendingPlansAsync(PendingPlanCommand command);
    Task<ExecutionPrintsUploadDTO> PostExecutionPrintsUpload(ExecutionPrintsUploadCommandDTOWithPaths command);
    Task<ExecutionPrintsUploadDTO> ResendPostExecutionPrintsUpload(ExecutionPrintsUploadCommandDTOWithPaths command);
    Task<CheckClientExecutionDTO> CheckClientExecutionAsync(int ServerPlanId);
    Task<IEnumerable<ReallocationPlanDTO>> GetReworkPlan(ReworkPlanCommand command);
    Task<ExecutionPrintsUploadDTO> ReworkExecutionPrintsUpload(ExecutionPrintsUploadCommandDTOWithPaths command);
    Task<object> GetPlanPointers(MapPointerCommand command);
    Task<object> PostPrintPointers(PrintMapPointerCommand command);
}

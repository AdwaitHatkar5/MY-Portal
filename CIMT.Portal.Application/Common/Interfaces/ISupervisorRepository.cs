using CIMT.Portal.Application.Common.Commands.Execution;
using CIMT.Portal.Application.Common.Commands.Supervisor;
using CIMT.Portal.Application.Common.DTO.Execution;
using CIMT.Portal.Application.Common.DTO.Supervisor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Application.Common.Interfaces;
public interface ISupervisorRepository
{
    Task<IEnumerable<ExecutedPlanDTO>> GetExecutedPlansAsync(ExecutedPlanCommand command);
    Task<string> PostReccaPrintsUpload(PostReccaPrintsUploadCommandWithPaths command);
    Task<CheckClientSupervisorDTO> CheckClientSupervisorAsync(int createPlanVendorId);
}

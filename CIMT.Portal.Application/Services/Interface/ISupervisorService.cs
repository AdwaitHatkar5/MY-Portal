using CIMT.Portal.Application.Common.Commands.Execution;
using CIMT.Portal.Application.Common.Commands.Supervisor;
using CIMT.Portal.Application.Common.DTO.Execution;
using CIMT.Portal.Application.Common.DTO.Supervisor;
using CIMT.Portal.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Application.Services.Interface;
public interface ISupervisorService
{
    Task<Result<IEnumerable<ExecutedPlanDTO>>> GetExecutedPlansAsync(ExecutedPlanCommand command);
    Task<Result<string>> PostReccaPrintsUpload(PostReccaPrintsUploadCommand command);
}

using CIMT.Portal.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static CIMT.Portal.Application.Common.Commands.Dashboard.ExecutionDashboardCommand;
using static CIMT.Portal.Application.Common.DTO.Dashboard.ExecutionDashboardDTO;

namespace CIMT.Portal.Application.Services.Interface;
public interface IDashboardService
{
    Task<Result<ExecutionSummaryDTO>> GetExecutionSummaryAsync(ExecutionSummaryCommand command);
    Task<Result<IEnumerable<ExecutionSummaryDetailsDTO>>> GetExecutionSummaryDetailsAsync(ExecutionSummaryDetailsCommand command);
}

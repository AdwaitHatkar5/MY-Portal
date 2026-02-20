using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static CIMT.Portal.Application.Common.Commands.Dashboard.ExecutionDashboardCommand;
using static CIMT.Portal.Application.Common.DTO.Dashboard.ExecutionDashboardDTO;

namespace CIMT.Portal.Application.Common.Interfaces;
public interface IDashboardRepository
{
    Task<ExecutionSummaryDTO> GetExecutionSummaryAsync(ExecutionSummaryCommand command);
    Task<IEnumerable<ExecutionSummaryDetailsDTO>> GetExecutionSummaryDetailsAsync(ExecutionSummaryDetailsCommand command);
}

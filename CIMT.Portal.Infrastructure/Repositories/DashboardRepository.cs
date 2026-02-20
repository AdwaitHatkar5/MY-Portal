using CIMT.Portal.Application.Common.Commands.Dashboard;
using CIMT.Portal.Application.Common.DTO.Dashboard;
using CIMT.Portal.Application.Common.Interfaces;
using CIMT.Portal.Application.Common.Utility;
using CIMT.Portal.Infrastructure.DataAccess;
using Dapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static CIMT.Portal.Application.Common.Commands.Dashboard.ExecutionDashboardCommand;
using static CIMT.Portal.Application.Common.DTO.Dashboard.ExecutionDashboardDTO;

namespace CIMT.Portal.Infrastructure.Repositories;
public class DashboardRepository(ISqlDataAccess _db) : IDashboardRepository
{
    public async Task<ExecutionSummaryDTO> GetExecutionSummaryAsync(ExecutionSummaryCommand command)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@ProjectId", command.ProjectId);
        parameters.Add("@StartDate", command.StartDate);
        parameters.Add("@EndDate", command.EndDate);
        parameters.Add("@UId", UserContextAccessor.UId);

        var result = await _db
            .QueryFirstAsync<ExecutionSummaryDTO>
            (StoredProcedures.DashboardRepo.stp_GetExecutionDashboardSummary, parameters);

        return result;
    }

    public async Task<IEnumerable<ExecutionSummaryDetailsDTO>> GetExecutionSummaryDetailsAsync(ExecutionSummaryDetailsCommand command)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@ProjectId", command.ProjectId);
        parameters.Add("@StartDate", command.StartDate);
        parameters.Add("@EndDate", command.EndDate);
        parameters.Add("@Flag", command.Flag);
        parameters.Add("@UId", UserContextAccessor.UId);

        var result = await _db
            .QueryAsync<ExecutionSummaryDetailsDTO>
            (StoredProcedures.DashboardRepo.stp_GetExecutionDashboardDetails, parameters);

        return result;
    }
}

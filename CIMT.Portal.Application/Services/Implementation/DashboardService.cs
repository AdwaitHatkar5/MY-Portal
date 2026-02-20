using CIMT.Portal.Application.Common.Commands.Dashboard;
using CIMT.Portal.Application.Common.DTO.Dashboard;
using CIMT.Portal.Application.Common.Interfaces;
using CIMT.Portal.Application.Services.Interface;
using CIMT.Portal.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static CIMT.Portal.Application.Common.Commands.Dashboard.ExecutionDashboardCommand;
using static CIMT.Portal.Application.Common.DTO.Dashboard.ExecutionDashboardDTO;

namespace CIMT.Portal.Application.Services.Implementation;
public class DashboardService(IUnitOfWork unitOfWork) : IDashboardService
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    public async Task<Result<ExecutionSummaryDTO>> GetExecutionSummaryAsync(ExecutionSummaryCommand command)
    {
        var result = await _unitOfWork.DashboardRepository.GetExecutionSummaryAsync(command);

        if (result is null)
        {
            return Result<ExecutionSummaryDTO>.Failure("No Summary found.");
        }

        return Result<ExecutionSummaryDTO>.Success(result);
    }

    public async Task<Result<IEnumerable<ExecutionSummaryDetailsDTO>>> GetExecutionSummaryDetailsAsync(ExecutionSummaryDetailsCommand command)
    {
        var result = await _unitOfWork.DashboardRepository.GetExecutionSummaryDetailsAsync(command);

        if (result is null || !result.Any())
        {
            return Result<IEnumerable<ExecutionSummaryDetailsDTO>>.Failure("No Summary Details found");
        }

        return Result<IEnumerable<ExecutionSummaryDetailsDTO>>.Success(result);
    }
}

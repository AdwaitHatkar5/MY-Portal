using CIMT.Portal.Application.Common.Utility;
using CIMT.Portal.Application.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static CIMT.Portal.Application.Common.Commands.Dashboard.ExecutionDashboardCommand;

namespace CIMT.Portal.API.Controllers;
public class DashboardController(IServiceManager serviceManager,
    IServiceProvider serviceProvider) : BaseApiController(serviceProvider)
{
    private readonly IServiceManager _serviceManager = serviceManager;

    [Authorize(Roles = UserRoles.Paster)]
    [HttpGet("execution/summary")]
    public Task<IActionResult> GetExecutionSummary([FromQuery] ExecutionSummaryCommand command)
        => ValidateAndExecuteAsync(command, _serviceManager.DashboardService.GetExecutionSummaryAsync);

    [Authorize(Roles = UserRoles.Paster)]
    [HttpGet("execution/summary-details")]
    public Task<IActionResult> GetExecutionSummaryDetails([FromQuery] ExecutionSummaryDetailsCommand command)
        => ValidateAndExecuteAsync(command, _serviceManager.DashboardService.GetExecutionSummaryDetailsAsync);
}

using CIMT.Portal.Application.Common.Commands.Execution;
using CIMT.Portal.Application.Common.Commands.Supervisor;
using CIMT.Portal.Application.Common.Utility;
using CIMT.Portal.Application.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CIMT.Portal.API.Controllers;
[Authorize(Roles = UserRoles.Supervisor)]
public class SupervisorController(IServiceManager serviceManager,
    IServiceProvider serviceProvider) : BaseApiController(serviceProvider)
{
    private readonly IServiceManager _serviceManager = serviceManager;

    [HttpGet("plans/post-recca/executed-plan")]
    public Task<IActionResult> GetExecutedPlansAsync([FromQuery] ExecutedPlanCommand command)
        => ValidateAndExecuteAsync(command, _serviceManager.SupervisorService.GetExecutedPlansAsync);

    [HttpPost("plans/post-recca/upload-prints")]
    public Task<IActionResult> PostReccaPrintsUpload([FromForm] PostReccaPrintsUploadCommand command)
        => ValidateAndExecuteAsync(command, _serviceManager.SupervisorService.PostReccaPrintsUpload);
}

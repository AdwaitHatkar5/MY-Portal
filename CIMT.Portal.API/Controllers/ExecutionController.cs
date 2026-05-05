using CIMT.Portal.Application.Common.Commands.Execution;
using CIMT.Portal.Application.Common.Commands.Reallocation;
using CIMT.Portal.Application.Common.Utility;
using CIMT.Portal.Application.Services.Interface;
using CIMT.Portal.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CIMT.Portal.API.Controllers;

[Authorize(Roles = UserRoles.Paster)]
public class ExecutionController(IServiceManager serviceManager,
    IServiceProvider serviceProvider) : BaseApiController(serviceProvider)
{
    private readonly IServiceManager _serviceManager = serviceManager;

    [HttpGet("plans/pending-plan")]
    public Task<IActionResult> GetPendingPlansAsync([FromQuery] PendingPlanCommand command)
        => ValidateAndExecuteAsync(command, 
            _serviceManager.ExecutionService.GetPendingPlansAsync);

    [HttpPost("plans/upload-prints")]
    public Task<IActionResult> PostExecutionPrintsUpload([FromForm] ExecutionPrintsUploadCommand command)
        => ValidateAndExecuteAsync(command, 
            _serviceManager.ExecutionService.PostExecutionPrintsUpload);

    [HttpPost("plans/resend-upload-prints")]
    public Task<IActionResult> ResendPostExecutionPrintsUpload([FromForm] ExecutionPrintsUploadCommand command)
        => ValidateAndExecuteAsync(command,
            _serviceManager.ExecutionService.ResendPostExecutionPrintsUpload);

    [HttpGet("plans/rework-plan")]
    public Task<IActionResult> GetReworkPlans([FromQuery] ReworkPlanCommand command)
         => ValidateAndExecuteAsync(command, _serviceManager.ExecutionService.GetReworkPlan);

    [HttpPost("plans/rework-upload-prints")]
    public Task<IActionResult> ReworkExecutionPrintsUpload([FromForm] ExecutionPrintsUploadCommand command)
        => ValidateAndExecuteAsync(command,
            _serviceManager.ExecutionService.ReworkExecutionPrintsUpload);

    [HttpGet("Maps/getpointers")]
    public async Task<object> GetPlanPointers([FromForm] MapPointerCommand command)
    {
        try
        {
            var result = await _serviceManager.ExecutionService.GetPlanPointers(command);
            return result;
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
    [HttpPost("Maps/PostPointers")]
    public async Task<object> PostPrintPointers([FromForm] PrintMapPointerCommand command)
    {
        try
        {
            var result = await _serviceManager.ExecutionService.PostPrintPointers(command);
            return result;
        }
        catch (Exception ex)
        {   
            return StatusCode(500, ex.Message);
        }
    }
}

using CIMT.Portal.Application.Common.Commands.Master;
using CIMT.Portal.Application.Services.Implementation;
using CIMT.Portal.Application.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CIMT.Portal.API.Controllers;

[Authorize]
public class MasterController(IServiceManager serviceManager,
    IServiceProvider serviceProvider) : BaseApiController(serviceProvider)
{
    private readonly IServiceManager _serviceManager = serviceManager;

    [HttpGet("artworks")]
    public Task<IActionResult> GetArtworkDetails([FromQuery] ArtworkCommand command)
        => ValidateAndExecuteAsync(command, _serviceManager.MasterService.GetArtworkDetailsAsync);

    [HttpGet("post-recca-remarks")]
    public Task<IActionResult> PostReccaRemarks([FromQuery] PostReccaRemarkCommand command)
        => ValidateAndExecuteAsync(command, _serviceManager.MasterService.GetPostReccaRemarksAsync);

    [HttpGet("user-projects")]
    public Task<IActionResult> UserProjects()
        => ValidateAndExecuteAsync(() => _serviceManager.MasterService.GetUserProjectsAsync());

    [HttpGet("DevMode-Logs")]
    public Task<IActionResult> DevLogs([FromQuery] DevModeCommand command)
        => ValidateAndExecuteAsync(command, _serviceManager.MasterService.GetDevModeAsync);
}

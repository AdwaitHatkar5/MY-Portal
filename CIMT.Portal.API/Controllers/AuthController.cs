using CIMT.Portal.Application.Common.Commands.Auth;
using CIMT.Portal.Application.Services.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;

namespace CIMT.Portal.API.Controllers;
public class AuthController(IServiceManager serviceManager,
    IServiceProvider serviceProvider) : BaseApiController(serviceProvider)
{
    private readonly IServiceManager _serviceManager = serviceManager;

    [HttpPost("sign-in")]
    public Task<IActionResult> SignInAsync([FromBody] SignInAuthCommand command)
        => ValidateAndExecuteAsync(command, _serviceManager.AuthService.SignInAsync);
    [HttpPost("Login")]
    public Task<IActionResult> SignInWebAsync([FromBody] SignInAuthCommand command)
        => ValidateAndExecuteAsync(command, _serviceManager.AuthService.SignInAsync);
}

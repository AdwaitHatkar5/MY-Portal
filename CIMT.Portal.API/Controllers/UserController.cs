using CIMT.Portal.Application.Common.Commands.Auth;
using CIMT.Portal.Application.Common.Commands.User;
using CIMT.Portal.Application.Services.Interface;
using Microsoft.AspNetCore.Mvc;

namespace CIMT.Portal.API.Controllers;
public class UserController(IServiceManager serviceManager, 
    IServiceProvider serviceProvider) : BaseApiController(serviceProvider)
{
    private readonly IServiceManager _serviceManager = serviceManager;

    [HttpPost("register-user")]
    public Task<IActionResult> RegsiterUser([FromForm] RegisterUserCommand command)
        => ValidateAndExecuteAsync(command, _serviceManager.UserService.RegisterUserAsync);
}

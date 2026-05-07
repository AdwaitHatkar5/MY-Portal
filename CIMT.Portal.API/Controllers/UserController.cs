using System.Formats.Asn1;
using CIMT.Portal.Application.Common.Commands.Auth;
using CIMT.Portal.Application.Common.Commands.User;
using CIMT.Portal.Application.Common.Responses.User;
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

    [HttpPost("GetUserDetails")]
    public async Task<IActionResult> GetUserDetails()
    {
        try
        {
            var data = await _serviceManager.UserService.GetUserDetails();
            return Ok(data);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
    [HttpPost("GetUserDetailsById")]
    public async Task<IActionResult> GetUserDetailsById(int Id)
    {
        try
        {
            var data = await _serviceManager.UserService.GetUserDetailsById(Id);
            if (data != null)
            {
                return Ok(data);
            }
            else
            {
                return BadRequest("User not found");
            }
        }
        catch (System.Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
    [HttpPost("UpdateUserDetails")]
    public async Task<IActionResult> UpdateUserDetails(UserUpDateEntity entity)
    {
        try
        {
            var data = _serviceManager.UserService.UpdateUserDetails(entity);
            return Ok(data);
        }
        catch (System.Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
    [HttpPost("ActivateDeactivateUser")]
    public async Task<IActionResult> ActivateDeactivateUser(int Id, bool IsActive)
    {
        try
        {
            _serviceManager.UserService.ActivateDeactivateUser(Id, IsActive);
            return Ok("User Active Status Updated Successfully");
        }
        catch (System.Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}

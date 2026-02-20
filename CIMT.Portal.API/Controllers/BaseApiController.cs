using CIMT.Portal.Domain.Common;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace CIMT.Portal.API.Controllers;
[Route("api/[controller]")]
[ApiController]
public class BaseApiController(IServiceProvider _serviceProvider) : ControllerBase
{
    protected async Task<Result<TCommand>> ValidateRequestAsync<TCommand>(TCommand command)
    {
        var validator = _serviceProvider.GetService<IValidator<TCommand>>();
        if (validator != null)
        {
            var validationResult = await validator.ValidateAsync(command);
            if (!validationResult.IsValid)
            {
                var errorMessage = string.Join(" | ", validationResult.Errors.Select(e => e.ErrorMessage));
                return Result<TCommand>.Failure(errorMessage);
            }
        }

        return Result<TCommand>.Success(command);
    }

    protected async Task<IActionResult> ValidateAndExecuteAsync<TCommand, TResult>(
    TCommand command,
    Func<TCommand, Task<Result<TResult>>> serviceCall)
    {
        var validationResult = await ValidateRequestAsync(command);
        if (!validationResult.IsSuccess)
            return BadRequest(validationResult);

        var result = await serviceCall(command);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    protected async Task<IActionResult> ValidateAndExecuteAsync<TResult>(
        Func<Task<Result<TResult>>> serviceCall)
    {
        var result = await serviceCall();
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}

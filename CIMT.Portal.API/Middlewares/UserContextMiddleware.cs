using CIMT.Portal.Application.Common.Utility;

namespace CIMT.Portal.API.Middlewares;

public class UserContextMiddleware
{
    private readonly RequestDelegate _next;

    public UserContextMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var user = context.User;

        var userId = ClaimsHelper.GetClaimValue(user, CustomClaimTypes.UserId);
        var uId = ClaimsHelper.GetClaimValue(user, CustomClaimTypes.UId);

        UserContextAccessor.UserId = userId;
        UserContextAccessor.UId = uId;

        await _next(context);
    }
}


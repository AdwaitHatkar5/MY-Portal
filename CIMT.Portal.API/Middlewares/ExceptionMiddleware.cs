using CIMT.Portal.Domain.Common;
using Microsoft.AspNetCore.Routing;
using System.Net;
using System.Text.Json;
using ILogger = Serilog.ILogger;

namespace CIMT.Portal.API.Middlewares
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger _logger;

        public ExceptionMiddleware(RequestDelegate next, ILogger logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            var routeData = context.GetRouteData();
            var controllerName = routeData.Values["controller"] ?? "UnknownController";
            var actionName = routeData.Values["action"] ?? "UnknownAction";

            _logger.Error(exception,
                "Unhandled exception in {ControllerName}:{ActionName}. Message: {Message}",
                controllerName, actionName, exception.Message);

            var result = Result<object>.Failure(exception.Message);

            // Mobile-friendly: always return 200 OK
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            context.Response.ContentType = "application/json";

            var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

            return context.Response.WriteAsync(JsonSerializer.Serialize(result, options));
        }
    }
}

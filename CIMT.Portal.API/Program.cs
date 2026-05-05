using System.Net;
using CIMT.Portal.API.Extensions;
using CIMT.Portal.Application;
using CIMT.Portal.Infrastructure;
using FluentValidation;
using Serilog;

namespace CIMT.Portal.API;

public class Program
{
    private static void ConfigureServices(IServiceCollection serviceCollection, IConfiguration config)
    {
        serviceCollection.AddInfrastructureLayer();
        serviceCollection.AddApplicationLayer();
        serviceCollection.AddPresentationLayer(config);
    }
    public static void Main(string[] args)
    {
        var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";

        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.

        builder.WebHost.ConfigureKestrel(options =>
        {
            options.Listen(IPAddress.Any, 1003); // HTTP
            options.Listen(IPAddress.Any, 1004, listenOptions =>
            {
                listenOptions.UseHttps();
            });
        });

        builder.Services.AddCors(options =>
        {
            options.AddPolicy(MyAllowSpecificOrigins, policy =>
            {
                policy.AllowAnyOrigin()
                    .AllowAnyMethod()
                    .AllowAnyHeader();
            });
        });

        builder.Services.AddControllers();
        builder.Services.AddHttpContextAccessor();
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();
        builder.Services.AddSwaggerGen();

        builder.Host.UseSerilog((hostingContext, loggerConfig) =>
        {
            loggerConfig.ReadFrom.Configuration(hostingContext.Configuration);
        });

        ConfigureServices(builder.Services, builder.Configuration);

        var app = builder.Build();

        if (app.Environment.IsDevelopment() || app.Environment.IsProduction())
        {
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.RoutePrefix = "swagger"; // optional (default is already swagger)
            });
            app.MapGet("/", context =>
            {
                context.Response.Redirect("/swagger");
                return Task.CompletedTask;
            });
        }

        // app.UseHttpsRedirection();
        app.UseSerilogRequestLogging();

        app.UseCors(MyAllowSpecificOrigins);

        app.UseExceptionMiddleware();
        app.UseRequestResponseLoggingMiddleware();

        app.UseAuthentication();
        app.UseUserContextMiddleware();
        app.UseAuthorization();

        app.MapControllers();
        app.Run();
    }
}

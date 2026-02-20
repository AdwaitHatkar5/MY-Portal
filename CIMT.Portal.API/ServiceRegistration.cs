using CIMT.Portal.API.Extensions;

namespace CIMT.Portal.API;

public static class ServiceRegistration
{
    public static void AddPresentationLayer(this IServiceCollection services, IConfiguration config)
    {        
        services.useJWTAuth(config);
        services.UseSwaggerGen();
    }
}

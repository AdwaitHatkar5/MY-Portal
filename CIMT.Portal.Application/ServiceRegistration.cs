using CIMT.Portal.Application.Services.Implementation;
using CIMT.Portal.Application.Services.Interface;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Application;
public static class ServiceRegistration
{
    public static void AddApplicationLayer(this IServiceCollection services)
    {
        services.AddScoped<IServiceManager, ServiceManager>();
        //services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        var assemblies = AppDomain.CurrentDomain.GetAssemblies();
        services.AddValidatorsFromAssemblies(assemblies);
    }
}

using CIMT.Portal.Application.Common.Interfaces;
using CIMT.Portal.Infrastructure.DataAccess;
using CIMT.Portal.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Infrastructure;
public static class ServiceRegistration
{
    public static void AddInfrastructureLayer(this IServiceCollection services)
    {
        services.AddTransient<ISqlDataAccess, SqlDataAccess>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
    }
}

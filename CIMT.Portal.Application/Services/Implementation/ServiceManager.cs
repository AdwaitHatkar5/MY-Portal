using CIMT.Portal.Application.Common.Interfaces;
using CIMT.Portal.Application.Services.Interface;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Application.Services.Implementation;

public class ServiceManager(IUnitOfWork unitOfWork, IConfiguration config) : IServiceManager
{
    private readonly Lazy<IAuthService> _lazyAuthService = new Lazy<IAuthService>(() => new AuthService(unitOfWork, config));
    private readonly Lazy<IUserService> _lazyUserService = new Lazy<IUserService>(() => new UserService(unitOfWork, config));
    private readonly Lazy<IExecutionService> _lazyExecutionService = new Lazy<IExecutionService>(() => new ExecutionService(unitOfWork, config));
    private readonly Lazy<ISupervisorService> _lazySupervisorService = new Lazy<ISupervisorService>(() => new SupervisorService(unitOfWork, config));
    private readonly Lazy<IMasterService> _lazyMasterService = new Lazy<IMasterService>(() => new MasterService(unitOfWork));
    private readonly Lazy<IDashboardService> _lazyDashboardService = new Lazy<IDashboardService>(() => new DashboardService(unitOfWork));
    private readonly Lazy<IAllocationService> _lazyAllocationService = new Lazy<IAllocationService>(() => new AllocationService(unitOfWork));
    private readonly Lazy<IProjectService> _lazyProjectService = new Lazy<IProjectService>(() => new ProjectService(unitOfWork));
    private readonly Lazy<ICimtPrintsService> _lazyCimtPrintsService = new Lazy<ICimtPrintsService>(() => new CimtPrintsService(unitOfWork));
    private readonly Lazy<ICimtPlanAllocationService> _lazyCimtPlanAllocationService = new Lazy<ICimtPlanAllocationService>(() => new CimtPlanAllocationService(unitOfWork));

    private readonly Lazy<IScreenMasterService> _lazyScreenService = new Lazy<IScreenMasterService>(() => new ScreenMasterService(unitOfWork, config));

    public IAuthService AuthService => _lazyAuthService.Value;
    public IUserService UserService => _lazyUserService.Value;
    public IExecutionService ExecutionService => _lazyExecutionService.Value;
    public ISupervisorService SupervisorService => _lazySupervisorService.Value;
    public IMasterService MasterService => _lazyMasterService.Value;
    public IDashboardService DashboardService => _lazyDashboardService.Value;
    public IAllocationService AllocationService => _lazyAllocationService.Value;
    public IProjectService ProjectService => _lazyProjectService.Value;
    public ICimtPrintsService CimtPrintsService => _lazyCimtPrintsService.Value;
    public ICimtPlanAllocationService CimtPlanAllocationService => _lazyCimtPlanAllocationService.Value;
    public IScreenMasterService screenMasterService => _lazyScreenService.Value;

}

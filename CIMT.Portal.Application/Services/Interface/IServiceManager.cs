using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Application.Services.Interface;

public interface IServiceManager
{
    IAuthService AuthService { get; }
    IUserService UserService { get; }
    IExecutionService ExecutionService { get; }
    ISupervisorService SupervisorService { get; }
    IMasterService MasterService { get; }
    IDashboardService DashboardService { get; }
    IAllocationService AllocationService { get; }
    IProjectService ProjectService { get; }
    ICimtPrintsService CimtPrintsService { get; }
    ICimtPlanAllocationService CimtPlanAllocationService { get; }
    IScreenMasterService screenMasterService { get;}
}

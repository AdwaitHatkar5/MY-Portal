using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Application.Common.Interfaces;

public interface IUnitOfWork
{
    IAuthRepository AuthRepository { get; }
    IUserRepository UserRepository { get; }
    IExecutionRepository ExecutionRepository { get; }
    ISupervisorRepository SupervisorRepository { get; }
    IMasterRepository MasterRepository { get; }
    IDashboardRepository DashboardRepository { get; }
    IAllocationRepository AllocationRepository { get; }
    IProjectRepository ProjectRepository { get; }
    ICimtPrintsRepository CimtPrintsRepository { get; }
    ICimtPlanAllocationRepository CimtPlanAllocationRepository { get; }
    IScreenMasterRepository ScreenMasterRepository { get; }
}

using CIMT.Portal.Application.Common.Interfaces;
using CIMT.Portal.Infrastructure.DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Infrastructure.Repositories;

public sealed class UnitOfWork(ISqlDataAccess _db) : IUnitOfWork
{
    private readonly Lazy<IAuthRepository> _lazyAuthRepository = new(() => new AuthRepository(_db));
    private readonly Lazy<IUserRepository> _lazyUserRepository = new(() => new UserRepository(_db));
    private readonly Lazy<IExecutionRepository> _lazyExecutionRepository = new(() => new ExecutionRepository(_db));
    private readonly Lazy<ISupervisorRepository> _lazySupervisorRepository = new(() => new SupervisorRepository(_db));
    private readonly Lazy<IMasterRepository> _lazyMasterRepository = new(() => new MasterRepository(_db));
    private readonly Lazy<IDashboardRepository> _lazyDashboardRepository = new(() => new DashboardRepository(_db));
    private readonly Lazy<IAllocationRepository> _lazyAllocationRepository = new(() => new AllocationRepository(_db));
    private readonly Lazy<IProjectRepository> _projectRepository = new(() => new ProjectRepository(_db));
    private readonly Lazy<ICimtPrintsRepository> _CimtPrintsRepository = new(() => new CimtPrintsRepository(_db));
    private readonly Lazy<ICimtPlanAllocationRepository> _CimtPlanAllocationRepository = new(() => new CimtAllocationRepository(_db));
    private readonly Lazy<IScreenMasterRepository> _ScreenMasterRepository = new(() => new ScreenMasterRepository(_db));

    public IAuthRepository AuthRepository => _lazyAuthRepository.Value;
    public IUserRepository UserRepository => _lazyUserRepository.Value;
    public IExecutionRepository ExecutionRepository => _lazyExecutionRepository.Value;
    public ISupervisorRepository SupervisorRepository => _lazySupervisorRepository.Value;
    public IMasterRepository MasterRepository => _lazyMasterRepository.Value;
    public IDashboardRepository DashboardRepository => _lazyDashboardRepository.Value;
    public IAllocationRepository AllocationRepository => _lazyAllocationRepository.Value;
    public IProjectRepository ProjectRepository => _projectRepository.Value;
    public ICimtPrintsRepository CimtPrintsRepository => _CimtPrintsRepository.Value;
    public ICimtPlanAllocationRepository CimtPlanAllocationRepository => _CimtPlanAllocationRepository.Value;
    public IScreenMasterRepository ScreenMasterRepository => _ScreenMasterRepository.Value;
}

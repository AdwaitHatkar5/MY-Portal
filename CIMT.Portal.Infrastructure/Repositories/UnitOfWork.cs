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
    private readonly Lazy<IAuthRepository> _lazyAuthRepository = new Lazy<IAuthRepository>(()=> new AuthRepository(_db));
    private readonly Lazy<IUserRepository> _lazyUserRepository = new Lazy<IUserRepository>(() => new UserRepository(_db));
    private readonly Lazy<IExecutionRepository> _lazyExecutionRepository = new Lazy<IExecutionRepository>(() => new ExecutionRepository(_db));
    private readonly Lazy<ISupervisorRepository> _lazySupervisorRepository = new Lazy<ISupervisorRepository>(() => new SupervisorRepository(_db));
    private readonly Lazy<IMasterRepository> _lazyMasterRepository = new Lazy<IMasterRepository>(() => new MasterRepository(_db));
    private readonly Lazy<IDashboardRepository> _lazyDashboardRepository = new Lazy<IDashboardRepository>(() => new DashboardRepository(_db));
    private readonly Lazy<IAllocationRepository> _lazyAllocationRepository = new Lazy<IAllocationRepository>(() => new AllocationRepository(_db));

    public IAuthRepository AuthRepository => _lazyAuthRepository.Value;
    public IUserRepository UserRepository => _lazyUserRepository.Value;
    public IExecutionRepository ExecutionRepository => _lazyExecutionRepository.Value;
    public ISupervisorRepository SupervisorRepository => _lazySupervisorRepository.Value;
    public IMasterRepository MasterRepository => _lazyMasterRepository.Value;
    public IDashboardRepository DashboardRepository => _lazyDashboardRepository.Value;
    public IAllocationRepository AllocationRepository => _lazyAllocationRepository.Value;
}

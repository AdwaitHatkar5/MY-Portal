using CIMT.Portal.Application.Common.Commands.Master;
using CIMT.Portal.Application.Common.DTO.Master;
using CIMT.Portal.Application.Common.Interfaces;
using CIMT.Portal.Application.Common.Utility;
using CIMT.Portal.Infrastructure.DataAccess;
using Dapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CIMT.Portal.Infrastructure.Repositories;
public class AllocationRepository(ISqlDataAccess _db) : IAllocationRepository
{
    public async Task<IEnumerable<UserAllocationDTO>> UserAllocation(PlanAllocationCommand command)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@PlanId", command.PlanID);
        parameters.Add("@UserId", command.UserId);
        parameters.Add("@RoleType", command.RoleType);
        parameters.Add("@Createby", UserContextAccessor.UserId);

        var result =  await _db.QueryAsync<UserAllocationDTO>(StoredProcedures.AllocationRepo.stp_PlanAllocation, parameters);
        return result;
    }
}
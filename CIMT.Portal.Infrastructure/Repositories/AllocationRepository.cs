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
    public async Task<IEnumerable<UserAllocationDTO>> UserAllocation(List<PlanAllocationCommand> command)
    {
        var result = new List<UserAllocationDTO>();
        foreach (var item in command)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@PlanId", item.PlanID);
            parameters.Add("@UserType", item.UserType);
            parameters.Add("@UserId", item.UserId);
            parameters.Add("@Flag", item.Flag);
            parameters.Add("@Createby", UserContextAccessor.UserId);
            var data = await _db.QueryAsync<UserAllocationDTO>(StoredProcedures.AllocationRepo.stp_UserAllocation, parameters);

            result.AddRange(data);
        }
        return result;
    }

    public async Task<IEnumerable<UserAllocationDTO>> GetDataAllocation(GetDataAllocationCommand command)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@PlanId", command.PlanID);
        parameters.Add("@ProjectId", command.ProjectID);
        parameters.Add("@Flag", command.Flag);
        parameters.Add("@Createby", UserContextAccessor.UserId);
        var result = await _db.QueryAsync<UserAllocationDTO>(StoredProcedures.AllocationRepo.stp_UserAllocation, parameters);

        return result;
    }
}
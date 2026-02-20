using CIMT.Portal.Application.Common.Commands.Supervisor;
using CIMT.Portal.Application.Common.DTO.Execution;
using CIMT.Portal.Application.Common.DTO.Supervisor;
using CIMT.Portal.Application.Common.Interfaces;
using CIMT.Portal.Application.Common.Utility;
using CIMT.Portal.Infrastructure.DataAccess;
using Dapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Infrastructure.Repositories;
public class SupervisorRepository(ISqlDataAccess _db) : ISupervisorRepository
{
    public async Task<CheckClientSupervisorDTO> CheckClientSupervisorAsync(int createPlanVendorId)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@CreatePlanId", createPlanVendorId);

        var result = await _db
            .QueryFirstAsync<CheckClientSupervisorDTO>(StoredProcedures.SupervisorRepo.stp_checkclientforSupervisor, parameters);

        return result;
    }

    public async Task<IEnumerable<ExecutedPlanDTO>> GetExecutedPlansAsync(ExecutedPlanCommand command)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@UserId", UserContextAccessor.UserId);
        parameters.Add("@UId", UserContextAccessor.UId);
        parameters.Add("@PlanCode", command.PlanCode);
        parameters.Add("@VillageCode", command.VillageCode);

        var result = await _db
            .QueryAsync<ExecutedPlanDTO>(StoredProcedures.SupervisorRepo.stp_GetSupervisorExecutedPlan, parameters);

        return result;
    }

    public async Task<string> PostReccaPrintsUpload(PostReccaPrintsUploadCommandWithPaths command)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@NearImage", command.NearImagePath);
        parameters.Add("@Near_Latitude",command.Near_Latitude);
        parameters.Add("@Near_Longitude",command.Near_Longitude);
        parameters.Add("@FarImage",command.FarImagePath);
        parameters.Add("@Far_Latitude",command.Far_Latitude);
        parameters.Add("@Far_Longitude",command.Far_Longitude);
        parameters.Add("@Remark",command.Remark);
        parameters.Add("@ExecutionDate",command.ExecutionDate);
        parameters.Add("@UploadDate",command.UploadDate);
        parameters.Add("@UId",UserContextAccessor.UId);
        parameters.Add("@PrintId", command.PrintId);

        var result = await _db
            .QueryFirstAsync<string>(StoredProcedures.SupervisorRepo.stp_SupervisorPostReccaPrintsUpload, parameters);

        return result;
    }
}

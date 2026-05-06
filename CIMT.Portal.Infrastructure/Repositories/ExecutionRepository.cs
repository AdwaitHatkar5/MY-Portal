using CIMT.Portal.Application.Common.Commands.Execution;
using CIMT.Portal.Application.Common.Commands.Reallocation;
using CIMT.Portal.Application.Common.Commands.Shared;
using CIMT.Portal.Application.Common.DTO.Execution;
using CIMT.Portal.Application.Common.DTO.Master;
using CIMT.Portal.Application.Common.DTO.Supervisor;
using CIMT.Portal.Application.Common.Interfaces;
using CIMT.Portal.Application.Common.Responses.User;
using CIMT.Portal.Application.Common.Utility;
using CIMT.Portal.Infrastructure.DataAccess;
using Dapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Infrastructure.Repositories;
public class ExecutionRepository(ISqlDataAccess _db) : IExecutionRepository
{
    public async Task<CheckClientExecutionDTO> CheckClientExecutionAsync(int ServerPlanId)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@CreatePlanId", ServerPlanId);

        var result = await _db
            .QueryFirstAsync<CheckClientExecutionDTO>(StoredProcedures.ExecutionRepo.stp_checkclient, parameters);

        return result;
    }

    public async Task<IEnumerable<PendingPlanDTO>> GetPendingPlansAsync(PendingPlanCommand command)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@UserId", UserContextAccessor.UserId);
        parameters.Add("@UId", UserContextAccessor.UId);
        parameters.Add("@PlanCode", command.PlanCode);
        parameters.Add("@VillageCode", command.VillageCode);

        var result = await _db
            .QueryAsync<PendingPlanDTO>(StoredProcedures.ExecutionRepo.stp_GetPastersPendingPlan, parameters);

        return result;
    }
    //This is used to get the Rework plans
    public async Task<IEnumerable<ReallocationPlanDTO>> GetReworkPlan(ReworkPlanCommand command)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@UserId", UserContextAccessor.UserId);
        parameters.Add("@UId", UserContextAccessor.UId);
        parameters.Add("@PlanCode", command.PlanCode);
        parameters.Add("@VillageCode", command.VillageCode);

        var result = await _db
            .QueryAsync<ReallocationPlanDTO>(StoredProcedures.ExecutionRepo.stp_GetPasterReworkPlan, parameters);

        return result;
    }

    public async Task<ExecutionPrintsUploadDTO> PostExecutionPrintsUpload(ExecutionPrintsUploadCommandDTOWithPaths command)
    {
        return await ExecutePrintsUpload(command, StoredProcedures.ExecutionRepo.stp_PostExecutionPrintsUpload);
    }

    public async Task<ExecutionPrintsUploadDTO> ResendPostExecutionPrintsUpload(ExecutionPrintsUploadCommandDTOWithPaths command)
    {
        return await ExecutePrintsUpload(command, StoredProcedures.ExecutionRepo.stp_ResendPostExecutionPrintsUpload);
    }

    public async Task<ExecutionPrintsUploadDTO> ReworkExecutionPrintsUpload(ExecutionPrintsUploadCommandDTOWithPaths command)
    {
        return await ExecutePrintsUpload(command, StoredProcedures.ExecutionRepo.stp_ReworkExecutionPrintsUpload);
    }

    private async Task<ExecutionPrintsUploadDTO> ExecutePrintsUpload(
        ExecutionPrintsUploadCommandDTOWithPaths command,
        string storedProcedure)
    {
        var parameters = BuildExecutionParameters(command);

        return await _db.QueryFirstAsync<ExecutionPrintsUploadDTO>(storedProcedure, parameters);
    }

    private DynamicParameters BuildExecutionParameters(ExecutionPrintsUploadCommandDTOWithPaths command)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@ServerPlanId", command.ServerPlanId);
        parameters.Add("@PlanCode", command.PlanCode);
        parameters.Add("@PrintNo", command.PrintNo);
        parameters.Add("@CleanImages", command.CleanImagePath);
        parameters.Add("@Clean_Latitude", command.Clean_Latitude);
        parameters.Add("@Clean_Longitude", command.Clean_Longitude);
        parameters.Add("@WBImages", command.WBImagePath);
        parameters.Add("@WB_Latitude", command.WB_Latitude);
        parameters.Add("@WB_Longitude", command.WB_Longitude);
        parameters.Add("@SprayImages", command.SprayImagePath);
        parameters.Add("@Spray_Latitude", command.Spray_Latitude);
        parameters.Add("@Spray_Longitude", command.Spray_Longitude);
        parameters.Add("@NearImages", command.NearImagePath);
        parameters.Add("@Near_Latitude", command.Near_Latitude);
        parameters.Add("@Near_Longitude", command.Near_Longitude);
        parameters.Add("@FarImages", command.FarImagePath);
        parameters.Add("@Far_Latitude", command.Far_Latitude);
        parameters.Add("@Far_Longitude", command.Far_Longitude);
        parameters.Add("@NewImagesp6", command.NewImage6Path);
        parameters.Add("@New6_Latitude", command.New6_Latitude);
        parameters.Add("@New6_Longitude", command.New6_Longitude);
        parameters.Add("@NewImagesp7", command.NewImage7Path);
        parameters.Add("@New7_Latitude", command.New7_Latitude);
        parameters.Add("@New7_Longitude", command.New7_Longitude);
        parameters.Add("@Address", command.Address);
        parameters.Add("@ExecutionDate", command.ExecutionDate);
        parameters.Add("@UploadDate", command.UploadDate);
        parameters.Add("@ExecutionFlag", 6);
        parameters.Add("@UId", UserContextAccessor.UId);
        parameters.Add("@NETWORK", command.NetworkStatus);
        parameters.Add("@RefCanId", command.PrintId);
        parameters.Add("@LocateId", command.LocateId);
        return parameters;
    }

    public async Task<object> GetPlanPointers(MapPointerCommand command)
    {
        try
        {
            var parameters = new DynamicParameters();
            parameters.Add("@planid", command.Planid ?? (object)string.Empty);
            parameters.Add("@flag", "ViewPlans");
            var result = await _db.QueryAsync<object>(StoredProcedures.ExecutionRepo.stp_Project_Mapping_Plans, parameters);
            return result;
        }
        catch (Exception ex)
        {
            return ex;
        }
    }
    public async Task<object> PostPrintPointers(PrintMapPointerCommand command)
    {
        try
        {
            var parameters = new DynamicParameters();
            parameters.Add("@printid", command.Printid ?? (object)string.Empty);
            parameters.Add("@locateid", command.Locateid ?? (object)string.Empty);
            parameters.Add("@flag", "GetPrints");
            var result = await _db.QueryAsync<object>(StoredProcedures.ExecutionRepo.stp_Project_Mapping_Plans, parameters);
            return result;
        }
        catch (Exception ex)
        {
            return ex;
        }
    }
}

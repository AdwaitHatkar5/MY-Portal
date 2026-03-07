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
public class MasterRepository(ISqlDataAccess _db) : IMasterRepository
{
    public async Task<IEnumerable<ArtworkDTO>> GetArtworkDetailsAsync(ArtworkCommand command)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@UId", UserContextAccessor.UId);
        parameters.Add("@UserId", UserContextAccessor.UserId);
        parameters.Add("@ArtworkId", command.ArtworkId);

        var result = await _db
            .QueryAsync<ArtworkDTO>(StoredProcedures.MasterRepo.stp_ExecutionArtworkDetails, parameters);

        return result;
    }

    public async Task<IEnumerable<PostReccaRemarkDTO>> GetPostReccaRemarkAsync(PostReccaRemarkCommand command)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@ProjectId", command.ProjectId);
        parameters.Add("@flag", "PostReccaRemarks");

        var result = await _db
            .QueryAsync<PostReccaRemarkDTO>(StoredProcedures.MasterRepo.stp_MasterMobile_API, parameters);

        return result;
    }

    public async Task<IEnumerable<UserProjectDTO>> GetUserProjectsAsync()
    {
        var parameters = new DynamicParameters();
        parameters.Add("@UserId", UserContextAccessor.UserId);

        var result = await _db
            .QueryAsync<UserProjectDTO>(StoredProcedures.MasterRepo.stp_GetUserProjects, parameters);

        return result;
    }

    public async Task<IEnumerable<DevModeDTO>> GetDevModeAsync(DevModeCommand command)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@Flag", "2");
        parameters.Add("@UID", command.UID);
        parameters.Add("@FetchDate", command.FetchDate);

        var result = await _db
            .QueryAsync<DevModeDTO>(StoredProcedures.MasterRepo.stp_DevLogs, parameters);

        return result;
    }
    public async Task<string> UploadProjectExcel(DataTable dt)
    {
        foreach (DataRow row in dt.Rows)
        {
            var parameters = new DynamicParameters();

            parameters.Add("@ProjectId", row["ProjectId"]?.ToString());
            parameters.Add("@ProjectName", row["ProjectName"]?.ToString());
            parameters.Add("@stateCode", row["stateCode"]?.ToString());
            parameters.Add("@stateName", row["stateName"]?.ToString());
            parameters.Add("@DistrictCode", row["DistrictCode"]?.ToString());
            parameters.Add("@DistrictName", row["DistrictName"]?.ToString());
            parameters.Add("@CddCode", row["TehsilCode"]?.ToString());
            parameters.Add("@Tehsil", row["TehsilName"]?.ToString());
            parameters.Add("@VillageCode", row["VillageCode"]?.ToString());
            parameters.Add("@VillageName", row["VillageName"]?.ToString());
            parameters.Add("@artworkId", row["artworkId"]?.ToString());
            parameters.Add("@NoOfPrints", row["NoOfPrints"]?.ToString());
            parameters.Add("@PlanType", row["PlanType"]?.ToString());

            DateTime startDate;
            if (DateTime.TryParse(row["PlanStartDate"]?.ToString(), out startDate))
                parameters.Add("@StartDate", startDate);
            else
                parameters.Add("@StartDate", null);

            DateTime endDate;
            if (DateTime.TryParse(row["PlanEndDate"]?.ToString(), out endDate))
                parameters.Add("@EndDate", endDate);
            else
                parameters.Add("@EndDate", null);

            parameters.Add("@AgencyId", row["AgencyId"]?.ToString());
            parameters.Add("@Latitude", row["Latitude"]?.ToString());
            parameters.Add("@Longitude", row["Longitude"]?.ToString());
            parameters.Add("@AdditionalInfo", row["AdditionalInfo"]?.ToString());

            parameters.Add("@Flag", "2");

            var result = await _db
            .QueryAsync<object>(StoredProcedures.MasterRepo.stp_ProjectDataUpload, parameters);
        }

        return "Data ready for summary Successfully";
    }
    public async Task ConfirmUpload(int flag)
    {
        var parameters = new DynamicParameters();
        if (flag == 3)
        {
            parameters.Add("@Flag", "3");
            await _db.QueryAsync<object>(StoredProcedures.MasterRepo.stp_ProjectDataUpload, parameters);
        }
        else if (flag == 1)
        {
            parameters.Add("@Flag", "1");
            await _db.QueryAsync<object>(StoredProcedures.MasterRepo.stp_ProjectDataUpload, parameters);
        }
        else if (flag == 2)
        {
            await _db.QueryAsync<object>(StoredProcedures.MasterRepo.Insert_HUL_Prints, parameters);
        }

    }
    public async Task UploadHulPrints(DataTable dt)
    {
        var parameters = new DynamicParameters();

        parameters.Add("@PrintsData", dt.AsTableValuedParameter("dbo.HUL_PrintsType"));

        var result = await _db.QueryAsync<object>(StoredProcedures.MasterRepo.Insert_HUL_Prints_Temp, parameters);

    }

    public async Task<object> SummaryDataShow(int flag)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@Flag", flag);

        var result = await _db.QueryAsync<object>(StoredProcedures.MasterRepo.stp_Summary_Details, parameters);
        return result;
    }
}

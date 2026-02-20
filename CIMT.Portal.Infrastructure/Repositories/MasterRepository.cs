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

}

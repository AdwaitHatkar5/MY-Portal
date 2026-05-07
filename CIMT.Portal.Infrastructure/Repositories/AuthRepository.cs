using CIMT.Portal.Application.Common.Commands.Auth;
using CIMT.Portal.Application.Common.DTO.Auth;
using CIMT.Portal.Application.Common.Interfaces;
using CIMT.Portal.Application.Common.Responses.User;
using CIMT.Portal.Application.Common.Utility;
using CIMT.Portal.Infrastructure.DataAccess;
using Dapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Infrastructure.Repositories;
public class AuthRepository(ISqlDataAccess _db) : IAuthRepository
{
    public async Task<AuthDto?> SignInAsync(SignInAuthCommand obj)
    {
        var parameters = new DynamicParameters();

        parameters.Add("@Password", obj.Password);
        //parameters.Add("@UserId",obj.UserId);
        if (obj.UId == null || obj.UId == "" || obj.UId == "string")
        {
            parameters.Add("@username", obj.LoginId);
            parameters.Add("@UId", "");
            parameters.Add("@flag", "SignIn");
            var result = await _db.QueryFirstAsync<AuthDto?>(StoredProcedures.AuthRepo.stp_User_API, parameters);
            return result ?? new();
        }
        else
        {
            parameters.Add("@PhoneNumber", obj.LoginId);
            parameters.Add("@UId", obj.UId);
            parameters.Add("@flag", "SignIn");
            var result = await _db.QueryFirstAsync<AuthDto?>(StoredProcedures.AuthRepo.stp_Auth_API, parameters);
            return result ?? new();
        }


    }

    public async Task<int?> UpdateRefreshTokenAsync(UpdateRefreshTokenCommand obj)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@userId", obj.userId);
        parameters.Add("@jwtToken", obj.jwtToken);
        parameters.Add("@refreshToken", obj.refreshToken);
        parameters.Add("@expiresAt", obj.expiresAt);
        parameters.Add("@flag", "UpdateRefreshToken");


        var result = await _db
            .ExecuteAsync(StoredProcedures.AuthRepo.stp_Auth_API, parameters);

        if (result == null)
        {
            return 0;
        }

        return result;
    }
    public async Task<dynamic> GetScreenListData(int? RoleId)
    {
        try
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Roleid", RoleId);
            var result = await _db.QueryAsync<ScreenListDto>("Stp_GetScreenDetailsByRoleId", parameters);

            return result.ToList();
        }
        catch (System.Exception ex)
        {
            return ex.Message;
        }
    }
}

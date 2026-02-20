using CIMT.Portal.Application.Common.Commands.User;
using CIMT.Portal.Application.Common.DTO.Auth;
using CIMT.Portal.Application.Common.Interfaces;
using CIMT.Portal.Application.Common.Responses.User;
using CIMT.Portal.Application.Common.Utility;
using CIMT.Portal.Infrastructure.DataAccess;
using Dapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Infrastructure.Repositories;
public class UserRepository(ISqlDataAccess _db) : IUserRepository
{
    public async Task<UserResponse?> RegisterUserAsync(RegisterUserCommand command)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@FirstName", command.FirstName);
        parameters.Add("@LastName", command.LastName);
        parameters.Add("@PhoneNumber", command.PhoneNumber);
        parameters.Add("@Password", command.Password);
        parameters.Add("@UId", command.UId);
        parameters.Add("@RoleFlag", command.RoleFlag);
        parameters.Add("@flag", "CreateUser");

        var result = await _db
            .QueryFirstAsync<UserResponse?>(StoredProcedures.UserRepo.stp_User_Phone_API, parameters);

        return result;
    }
    public async Task ImagePathUpdate(string? path,int? userid)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@imagepath", path);
        parameters.Add("@NewID", userid);
        parameters.Add("@flag", "updateuser");

        var result = await _db
            .QueryFirstAsync<UserResponse?>(StoredProcedures.UserRepo.stp_User_Phone_API, parameters);

    }
}

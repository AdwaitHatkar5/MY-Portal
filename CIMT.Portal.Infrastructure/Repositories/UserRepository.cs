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
    public async Task ImagePathUpdate(string? path, int? userid)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@imagepath", path);
        parameters.Add("@NewID", userid);
        parameters.Add("@flag", "updateuser");

        var result = await _db
            .QueryFirstAsync<UserResponse?>(StoredProcedures.UserRepo.stp_User_Phone_API, parameters);

    }
    public async Task<dynamic> GetUserDetails()
    {
        try
        {
            var parameters = new DynamicParameters();
            var data = await _db.QueryAsync<UserDetailsEntity>("Stp_GetUserDashboardData", parameters);
            return data;

        }
        catch (System.Exception ex)
        {
            return Task.FromResult<dynamic>(ex.Message);
        }
    }
    public async Task<dynamic> GetUserDetailsById(int Id)
    {
        try
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Id", Id);
            var data = await _db.QueryFirstAsync<UserUpDateEntity>("Stp_GetUserDetailsById", parameters);
            return data;
        }
        catch (System.Exception ex)
        {
            return ex.Message;
        }
    }
    public async Task<dynamic> UpdateUserDetails(UserUpDateEntity user)
    {
        try
        {
            var parameters = new DynamicParameters();
            parameters.Add("@FirstName", user.FirstName);
            parameters.Add("@LastName", user.LastName);
            parameters.Add("@RoleId", user.RoleId);
            parameters.Add("@PhoneNumber", user.PhoneNumber);
            parameters.Add("@Email", user.Email);
            parameters.Add("@PinCode", user.PinCode);
            parameters.Add("@Address", user.Address);
            parameters.Add("@State", user.State);
            parameters.Add("@PanNo", user.PanNo);
            parameters.Add("@GstNo", user.GstNo);
            parameters.Add("@AgencyName", user.AgencyName);
            parameters.Add("@CompanyName", user.CompanyName);
            parameters.Add("@ImeiNumber", user.ImeiNumber);
            parameters.Add("@Id", user.Id);
            var data = _db.QueryFirstAsync<UserUpDateEntity>("Stp_UpdateUserDetails", parameters);
            return data;
        }
        catch (System.Exception ex)
        {
            return ex.Message;
        }
    }
    public async void ActivateDeactivateUser(int Id, bool IsActive)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@id", Id);
        parameters.Add("@IsActive", IsActive);
        await _db.ExecuteAsync("Stp_ActivateDeactivateUser", parameters);
    }
}

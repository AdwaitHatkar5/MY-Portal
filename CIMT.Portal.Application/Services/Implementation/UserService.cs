using CIMT.Portal.Application.Common.Commands.User;
using CIMT.Portal.Application.Common.Interfaces;
using CIMT.Portal.Application.Common.Responses.Auth;
using CIMT.Portal.Application.Common.Responses.User;
using CIMT.Portal.Application.Services.Interface;
using CIMT.Portal.Domain.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Application.Services.Implementation;

public class UserService(IUnitOfWork unitOfWork, IConfiguration configuration) : IUserService
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    private readonly string _imageStoragePath = configuration["ImageConfig:UserImagePath"];

    public async Task<Result<UserResponse>> RegisterUserAsync(RegisterUserCommand command)
    {
        var result = await _unitOfWork.UserRepository.RegisterUserAsync(command);

        if (result is null || result.Message == "User Already Exist")
        {
            return Result<UserResponse>.Failure(result.Message);
        }
        else if (result.Message.Contains("Succesfully"))
        {
            //  Save image if provided
            if (command.UserImage != null)
            {
                string savedImagePath = await SaveImageAsync(command.UserImage, command.FirstName, command.LastName, result.UserId);
                // You add this property to command
                await _unitOfWork.UserRepository.ImagePathUpdate(savedImagePath, result.UserId);
            }
        }
        return Result<UserResponse>.Success(result, result.Message);
    }

    private async Task<string> SaveImageAsync(IFormFile file, string? fname, string? lname, int? userid)
    {
        if (file == null || file.Length == 0)
            return null;

        /*
        var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
        var fullPath = Path.Combine(_imageStoragePath, fileName);
        */
        var fileName = fname + "_" + lname + "_" + userid + Path.GetExtension(file.FileName);

        var fullPath = Path.Combine(_imageStoragePath, fileName);

        using (var stream = new FileStream(fullPath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }
        fileName = "~/UserImages/" + fileName;
        return fileName;   // If DB needs relative path, tell me 
    }
    public async Task<dynamic> GetUserDetails()
    {
        try
        {
            var data = await _unitOfWork.UserRepository.GetUserDetails();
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
            var data = await _unitOfWork.UserRepository.GetUserDetailsById(Id);
            return data;
        }
        catch (System.Exception ex)
        {
            return ex.Message;
        }
    }
    public async Task<dynamic> UpdateUserDetails(UserUpDateEntity entity)
    {
        try
        {
            var data = _unitOfWork.UserRepository.UpdateUserDetails(entity);
            return data;
        }
        catch (System.Exception ex)
        {
            return ex.Message;
        }
    }
    public async void ActivateDeactivateUser(int Id, bool IsActive)
    {
        _unitOfWork.UserRepository.ActivateDeactivateUser(Id, IsActive);
    }

}


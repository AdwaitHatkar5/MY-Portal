using CIMT.Portal.Application.Common.Commands.Auth;
using CIMT.Portal.Application.Common.DTO.Auth;
using CIMT.Portal.Application.Common.Interfaces;
using CIMT.Portal.Application.Common.Responses.Auth;
using CIMT.Portal.Application.Services.Interface;
using CIMT.Portal.Domain.Common;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Application.Services.Implementation;
public class AuthService(IUnitOfWork unitOfWork, IConfiguration config) : IAuthService
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly IConfiguration _config = config;

    public async Task<Result<AuthTokenResponse>> SignInAsync(SignInAuthCommand command)
    {
        var result = await _unitOfWork.AuthRepository.SignInAsync(command);
        var screendata = await _unitOfWork.AuthRepository.GetScreenListData(result.RoleId);

        if (result is null || result.IsSuccess == false)
        {
            return Result<AuthTokenResponse>.Failure("PhoneNumber OR Password is Incorrect.");
        }

        // Generate tokens
        var accessToken = GenerateAccessToken(result.UserId!.Value, result.UniqueId!, result.RoleName!);
        var refreshToken = GenerateRefreshToken();

        var response = new AuthTokenResponse
        (
            result.UserId.ToString(),
            result.UniqueId!,
            result.RoleId.ToString(),
            result.RoleName.ToString(),
            result.fname.ToString(),
            accessToken.Token,
            accessToken.ExpiresAt,
            screendata
        );

        return Result<AuthTokenResponse>.Success(response,"Valid User");
    }

    private AccessTokenResult GenerateAccessToken(int userId, string uniqueId, string role)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Secret"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var expires = DateTime.UtcNow.AddDays(double.Parse(_config["Jwt:AccessTokenExpiryDays"]!));

        var claims = new[]
        {
                new Claim("userId", userId.ToString()),
                new Claim("uniqueId", uniqueId),
                new Claim(ClaimTypes.Role, role),
                //new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: expires,
            signingCredentials: creds
        );

        return new AccessTokenResult
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            ExpiresAt = expires
        };
    }

    private RefreshTokenResult GenerateRefreshToken()
    {
        var randomNumber = new byte[32];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomNumber);

        var token = Convert.ToBase64String(randomNumber);
        var expires = DateTime.UtcNow.AddDays(double.Parse(_config["Jwt:RefreshTokenExpiryDays"]!));

        return new RefreshTokenResult
        {
            Token = token,
            ExpiresAt = expires
        };
    }
}

using CIMT.Portal.Application.Common.Commands.Auth;
using CIMT.Portal.Application.Common.DTO.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Application.Common.Interfaces;
public interface IAuthRepository
{
    Task<AuthDto?> SignInAsync(SignInAuthCommand obj);
    Task<int?> UpdateRefreshTokenAsync(UpdateRefreshTokenCommand obj);
    Task<dynamic> GetScreenListData(int? RoleId);
}

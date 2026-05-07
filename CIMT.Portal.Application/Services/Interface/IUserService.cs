using CIMT.Portal.Application.Common.Commands.Auth;
using CIMT.Portal.Application.Common.Commands.User;
using CIMT.Portal.Application.Common.Responses.Auth;
using CIMT.Portal.Application.Common.Responses.User;
using CIMT.Portal.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Application.Services.Interface;
public interface IUserService
{
    Task<Result<UserResponse>> RegisterUserAsync(RegisterUserCommand command);
    Task<dynamic> GetUserDetails();
    Task<dynamic> GetUserDetailsById(int Id);
    Task<dynamic> UpdateUserDetails(UserUpDateEntity entity);
    void ActivateDeactivateUser(int Id, bool IsActive);
}

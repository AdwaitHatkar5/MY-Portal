using CIMT.Portal.Application.Common.Commands.User;
using CIMT.Portal.Application.Common.Responses.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Application.Common.Interfaces;
public interface IUserRepository
{
    Task<UserResponse?> RegisterUserAsync(RegisterUserCommand command);
    Task ImagePathUpdate(string? path, int? userid);
    Task<dynamic> GetUserDetails();
    Task<dynamic> GetUserDetailsById(int Id);
    Task<dynamic> UpdateUserDetails(UserUpDateEntity user);
    void ActivateDeactivateUser(int Id,bool IsActive);
}

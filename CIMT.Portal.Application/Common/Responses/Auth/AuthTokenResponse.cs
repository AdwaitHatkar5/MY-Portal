using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Application.Common.Responses.Auth;
public record AuthTokenResponse
(
    string UserId,
    string UId,
    string RoleFlag,
    string RoleName,
    string fname,
    string AccessToken,
    DateTime ExpiresAt
);

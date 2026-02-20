using CIMT.Portal.Application.Common.Utility;
using CIMT.Portal.Application.Services.Interface;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Application.Services.Implementation;
public class UserContext : IUserContext
{
    public string? UserId { get; }
    public string? UId { get; }

    public UserContext(IHttpContextAccessor httpContextAccessor)
    {
        var user = httpContextAccessor.HttpContext?.User;
        UserId = ClaimsHelper.GetClaimValue(user, CustomClaimTypes.UserId);
        UId = ClaimsHelper.GetClaimValue(user, CustomClaimTypes.UId);

        UserContextAccessor.UserId = UserId;
        UserContextAccessor.UId = UId;
    }
}


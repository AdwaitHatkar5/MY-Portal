using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Application.Common.Utility;
public static class ClaimsHelper
{
    public static string GetClaimValue(ClaimsPrincipal user, string ClaimType)
    {
        var claim = user.Claims.FirstOrDefault(c => c.Type == ClaimType);
        return claim?.Value;
    }
}

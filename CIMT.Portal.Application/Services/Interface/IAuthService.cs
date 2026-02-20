using CIMT.Portal.Application.Common.Commands.Auth;
using CIMT.Portal.Application.Common.Responses.Auth;
using CIMT.Portal.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Application.Services.Interface;
public interface IAuthService
{
    Task<Result<AuthTokenResponse>> SignInAsync(SignInAuthCommand command);
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Application.Common.Commands.Auth;
public record SignInAuthCommand
(
    string LoginId,
    string Password,
    string? UId
);
public record LoginInAuthCommand
(
    string LoginId,
    string Password
);
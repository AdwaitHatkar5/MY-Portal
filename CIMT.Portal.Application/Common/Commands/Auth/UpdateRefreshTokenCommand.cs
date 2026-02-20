using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Application.Common.Commands.Auth;
public record UpdateRefreshTokenCommand
(
    int? userId,
    string? jwtToken,
    string? refreshToken,
    DateTime? expiresAt
);

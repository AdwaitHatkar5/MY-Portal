using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Application.Common.DTO.Auth;
public record AuthDto
{
    public int? UserId { get; init; }
    public string? UniqueId { get; init; }
    public int? RoleId { get; init; }
    public string? RoleName { get; init; }
    public string? fname { get; init; }
    public bool? IsSuccess { get; init; }
}

public class AccessTokenResult
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
}

public class RefreshTokenResult
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
}

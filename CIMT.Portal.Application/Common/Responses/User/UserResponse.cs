using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Application.Common.Responses.User;
public record UserResponse
{
    public string? Message { get; init; }
    public int? UserId { get; init; }
    public int? roleFlag { get; init; }
}


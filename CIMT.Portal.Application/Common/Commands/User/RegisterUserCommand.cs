using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Application.Common.Commands.User;
public record RegisterUserCommand
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Password { get; set; }
    public string? UId { get; set; }
    public string? RoleFlag { get; set; }
    public IFormFile UserImage { get; set; }
    public string? UserImagePath { get; set; }
}


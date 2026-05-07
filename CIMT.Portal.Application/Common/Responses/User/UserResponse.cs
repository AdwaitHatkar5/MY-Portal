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
public class UserDetailsEntity
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? ImeiNumber { get; set; }
    public string? LoginId { get; set; }
    public int? Id { get; set; }
    public string? RoleName { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? CreatedOn { get; set; }
    public bool? IsActive { get; set; }

}
public class UserUpDateEntity
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? RoleId { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
    public int? PinCode { get; set; }
    public string? Address { get; set; }
    public string? State { get; set; }
    public string? PanNo { get; set; }
    public string? GstNo { get; set; }
    public string? AgencyName { get; set; }
    public string? CompanyName { get; set; }
    public string? ImeiNumber { get; set; }
    public int? Id { get; set; }

}


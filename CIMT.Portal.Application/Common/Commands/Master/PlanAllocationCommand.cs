using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Application.Common.Commands.Master;

public record PlanAllocationCommand
{
    public string? PlanID { get; set; }
    public string? UserId { get; set; }
    public string? RoleType { get; set; }
    public string? CreateDate { get; set; }
    public string? CreateBy { get; set; }
    
}
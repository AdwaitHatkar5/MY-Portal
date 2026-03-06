using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Application.Common.Commands.Master;

public record PlanAllocationCommand
{
    public string? PlanID { get; set; }
    public int? UserId { get; set; }
    public string? UserType { get; set; }
    public string? CreateBy { get; set; }
    public string? Flag { get; set; }

}

public record GetDataAllocationCommand
{
    public string? PlanID { get; set; }
    public int? ProjectID { get; set; }
    public string? Flag { get; set; }

}

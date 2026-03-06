using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Application.Common.DTO.Master;

public record UserAllocationDTO
{
    public string? UserID { get; init; }

    public string? Message { get; init; }

    public string? PlanID { get; set; }
    public string? PlanName { get; set; }

}
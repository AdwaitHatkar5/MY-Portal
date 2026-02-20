using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Application.Common.Commands.Reallocation;
public record ReworkPlanCommand
(    
    string? PlanCode,
    string? VillageCode
);
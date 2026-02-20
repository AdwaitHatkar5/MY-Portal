using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Application.Common.DTO.Supervisor;
public record CheckClientSupervisorDTO
{
    public string? Pname { get; init; }
    public string? Tehsil { get; init; }
    public string? watermark { get; init; }
}

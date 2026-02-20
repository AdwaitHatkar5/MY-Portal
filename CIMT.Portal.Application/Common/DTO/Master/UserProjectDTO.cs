using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Application.Common.DTO.Master;
public record UserProjectDTO
{
    public int ProjectId { get; init; }
    public string ProjectName { get; init; }
}

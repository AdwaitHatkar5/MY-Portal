using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Application.Common.DTO.Master;
public record PostReccaRemarkDTO
{
    public int Id { get; init; }
    public string? Remarks { get; init; }
}

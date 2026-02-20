using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Application.Common.DTO.Master;
public record DevModeDTO
{
    public string UID { get; init; }
    public DateTime FetchDate { get; init; }
}
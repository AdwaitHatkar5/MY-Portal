using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Application.Common.Commands.Execution;

public record MapPointerCommand
{
    public string? Planid { get; set; }
}
public record PrintMapPointerCommand
{
    public string? Printid { get; set; }    
    public string? Locateid{ get; set; }
}
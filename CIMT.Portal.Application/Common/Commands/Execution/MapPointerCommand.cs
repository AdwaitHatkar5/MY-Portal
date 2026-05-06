using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Application.Common.Commands.Execution;

public record MapPointerCommand
{
    public int? PlanServerid { get; set; }
}
public record PrintMapPointerCommand
{
    public string? Printid { get; set; }
    public string? Locateid { get; set; }
}
public record DdpnMapPointerCommand
{
    public string? Flag { get; set; }
    public string? ProjectCode { get; set; }
    public string? PlanCode { get; set; }
    public string? VillageCode { get; set; }

}
public record ShowMapPointerCommand
{
    public string? Flag { get; set; }
    public int? locateid { get; set; }
    public int? planid { get; set; }
    public string? latitude { get; set; }
    public string? longitude { get; set; }
    public string? projectcode { get; set; }
    public string? villagecode { get; set; }
    public string? plancode { get; set; }
}
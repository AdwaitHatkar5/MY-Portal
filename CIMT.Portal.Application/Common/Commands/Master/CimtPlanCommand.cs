using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Application.Common.Commands.Master;


public record Plandropdownsrecord
{
  public string? Flag { get; set; }
  public string? projectcode { get; set; }
  public string? statecode { get; set; }
  public string? vendorcode { get; set; }   
}
public record Planviewrecord
{
    public string? Flag { get; set; }
    public string? projectcode { get; set; }
    public string? statecode { get; set; }
    public string? districtcode { get; set; }
    public string? tehsilcode { get; set; }
    public string? vendorcode { get; set; }
    public string? Plancode { get; set; }
    public string? Agencyid { get; set; }
}
public record Planallocationrecord
{
    public string? Flag { get; set; }
    public string? projectcode { get; set; }
    public string? statecode { get; set; }
    public string? districtcode { get; set; }
    public string? tehsilcode { get; set; }
    public string? villagecode { get; set; }
    public string? vendorcode { get; set; }
    public string? pastercode { get; set; }
    public string? supercode { get; set; }
    public string? Plancode { get; set; }
}
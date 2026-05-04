using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Application.Common.Commands.Master;

public record CimtPrintsCommandApproval
{
    public string? ProjectCode { get; set; }
    public string? StateCode { get; set; }
    public string? DistrictCode { get; set; }
    public string? Flag { get; set; }
    public string? PlanCode { get; set; }
    public string? Remark1 { get; set; }
    public string? Remark2 { get; set; }
    public string? Remark3 { get; set; }
    public string? UserID { get; set; }
    public string? Canid { get; set; }
    public string? CPID { get; set; }
    public string? CddCode { get; set; }
    private string? set { get; set; }
    private string? Remarkvendor { get; set; }
    public string? Status { get; set; }
}

public record CimtPrintsCommandRejected
{
    public string? ProjectCode { get; set; }
    public string? StateCode { get; set; }
    public string? DistrictCode { get; set; }
    public string? Flag { get; set; }
    public string? PlanCode { get; set; }
    public string? Remark1 { get; set; }
    public string? Remark2 { get; set; }
    public string? Remark3 { get; set; }
    public string? UserID { get; set; }
    public string? Canid { get; set; }
    public string? CPID { get; set; }
    public string? CddCode { get; set; }
    private string? set { get; set; }
    private string? Remarkvendor { get; set; }
    public string? Status { get; set; }
    public string? RefVillageCode { get; set; }
    public string? RefCanid { get; set; }
    public string? PenRemark { get; set; }
    public string? PenData { get; set; }
}


public record CimtPrintsCommandPartial
{
    public string? ProjectCode { get; set; }
    public string? StateCode { get; set; }
    public string? DistrictCode { get; set; }
    public string? Flag { get; set; }
    public string? PlanCode { get; set; }
    public string? Remark1 { get; set; }
    public string? Remark2 { get; set; }
    public string? Remark3 { get; set; }
    public string? UserID { get; set; }
    public string? Canid { get; set; }
    public string? CPID { get; set; }
    public string? CddCode { get; set; }
    private string? set { get; set; }
    private string? Remarkvendor { get; set; }
    public string? Status { get; set; }
}

public record CimtPrintsCommandHold
{
    public string? ProjectCode { get; set; }
    public string? StateCode { get; set; }
    public string? DistrictCode { get; set; }
    public string? Flag { get; set; }
    public string? PlanCode { get; set; }
    public string? Remark1 { get; set; }
    public string? Remark2 { get; set; }
    public string? Remark3 { get; set; }
    public string? UserID { get; set; }
    public string? Canid { get; set; }
    public string? CPID { get; set; }
    public string? CddCode { get; set; }
    private string? set { get; set; }
    private string? Remarkvendor { get; set; }
    public string? Status { get; set; }
}
public record CimtPrintsExport
{
    public string? ProjectCode { get; set; }
}
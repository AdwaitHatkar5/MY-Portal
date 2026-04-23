using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Application.Common.Commands.Master;

public record PlanAllocationCommand
{
    public string? PlanID { get; set; }
    public int? UserId { get; set; }
    public string? UserType { get; set; }
    public string? AllocationType { get; set; }
    public string? CreateBy { get; set; }
    public string? Flag { get; set; }
    public int? ProjectId { get; set; }
}

public record GetDataAllocationCommand
{
    public int? ProjectId { get; set; }
    public string? Flag { get; set; }
    public string? ProjectName { get; set; }
}
public record GetPrintsDataCommand
{
    public int? ProjectId { get; set; }
    public string? Flag { get; set; }
    public string? PlanCode { get; set; }
    public string? id { get; set; }
    public string? VillageCode { get; set; }
    public string? artworkname { get; set; }

}
public record PostPrintsDataCommand
{
    public int? ProjectId { get; set; }
    public string? Flag { get; set; }
    public string? PlanCode { get; set; }
    public string? id { get; set; }
    public string? VillageCode { get; set; }
    public string? artworkname { get; set; }
    public string? Canid { get; set; }
    public string? RemarksNew { get; set; }
    public string? Remark1 { get; set; }
    public string? Remark2 { get; set; }
    public string? Remark3 { get; set; }
    public string? Status { get; set; }

}
public record GetHulDataCommand
{
    public string? ProjectName { get; set; }
    public string? Flag { get; set; }
    public string? PlanCode { get; set; }
    public string? Userid { get; set; }
    public string? VillageCode { get; set; }
    public string? artworkname { get; set; }
    public string? VendorCode { get; set; }
    public string? DistrictCode { get; set; }
    public string? TehsilCode { get; set; }
    public string? StateCode { get; set; }
    public string? DONumber { get; set; }
    public string? IMEINumber { get; set; }
}

public record GetHulExportDataCommand
{
    public string? DONumber { get; set; }
    public string? StateCode { get; set; }
    public string? DistrictCode { get; set; }
    public string? TehsilCode { get; set; }
    public string? VendorCode { get; set; }
}
public record GetHulUserDataCommand
{
    public string? Flag { get; set; }
    public string? ShowUserId { get; set; }
    public string? VillageCode { get; set; }    
    public string? Userids { get; set; }
    public string? Recordids { get; set; }
}
public record GetHULPrints
{
    public string? Flag { get; set; }
    public string? DONumber { get; set; }
    public string? IMEI { get; set; }
    public string? VendorCode { get; set; }
    public string? LotNo { get; set; }
    public string? RecordID { get; set; }
    public string? Remark1 { get; set; }
    public string? Remark2 { get; set; }
    public string? Remark3 { get; set; }
    public string? Remark4 { get; set; }
    public string? Penalty { get; set; }
    public string? IsRework { get; set; }
    public string? Status { get; set; }
    public string? VillageCode { get; set; }
}
public record GetArtworkCommand
{
    public string? ProjectCode { get; set; }
    public string? Flag { get; set; }
    public string? PlanCode { get; set; }
    public int? id { get; set; }
    public string? VillageCode { get; set; }
    public string? artworkname { get; set; }
}
public record GetRemarksCommand
{
    public string? PageCode { get; set; }
    public string? Flag { get; set; }
    public string? Remarks { get; set; }
    public string? Type { get; set; }
    public string? RemarkID { get; set; }
    public string? loginID { get; set; }
    public string? MSG { get; set; }
}
public record GetCimtRemarksCommand
{
    public string? ProjectCode { get; set; }
    public string? Flag { get; set; }
    public string? Remarks { get; set; }
    public string? Type { get; set; }
    public string? RemarkID { get; set; }
    public string? loginID { get; set; }
    public string? MSG { get; set; }
}
public record GetLotNoChange
{
    public string? Flag { get; set; }
    public string? NewLot { get; set; }
    public string? Recordid { get; set; }
}
public record GetScreendata
{
    public string? tableid { get; set; }
    public string? columnid { get; set; }
    public string? userid { get; set; }
}
public record GetArtworkDataCommand
{
    public string? User { get; set; }
    public string? EntryType { get; set; }
    public string? ID { get; set; }
    public string? ProjectID { get; set; }
    public string? ArtworkName { get; set; }
    public string? SizeH { get; set; }
    public string? SizeW { get; set; }
    public string? Sqft { get; set; }
    public string? language { get; set; }
    public string? IsDisable { get; set; }
    public string? ImageFile { get; set; }
    public string? Flag { get; set; }
    public string? role { get; set; }

}
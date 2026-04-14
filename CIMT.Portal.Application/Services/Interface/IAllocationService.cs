using CIMT.Portal.Application.Common.Commands.Master;
using CIMT.Portal.Application.Common.DTO.Master;
using CIMT.Portal.Domain.Common;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Application.Services.Interface;

public interface IAllocationService
{
    Task<Result<UserAllocationDTO>> UserAllocation(List<PlanAllocationCommand> command);
    Task<object> GetDataAllocation(GetDataAllocationCommand command);
    Task<object> GetPrintsData(GetPrintsDataCommand command);
    Task<object> GetPrintsListData(GetPrintsDataCommand command);
    Task<object> GetHULDataAllocation(GetHulDataCommand command);
    Task<object> UpdatePrintsArtwork(List<GetArtworkCommand> command);
    Task<object> PostPrintsData(List<PostPrintsDataCommand> command);
    Task<object> UploadHulRemarks(DataTable dt);
    Task<object> ManageHulRemarks(GetRemarksCommand command);
    Task<object> HULPlanAllocation(List<GetHulDataCommand> command);
    Task<object> GetHULUserAllocation(GetHulUserDataCommand command);
    //Approved
    Task<object> GetHULDataPrints(GetHULPrints command);
    Task<object> UpdateHULPrintsData(List<GetHULPrints> command);
    //Reject
    Task<object> GetHULRejectDataPrints(GetHULPrints command);
    Task<object> UpdateHULRejectPrintsData(List<GetHULPrints> command);
    //Audit-Approved
    Task<object> GetHULApproveDataPrints_AUDIT(GetHULPrints command);
    Task<object> UpdateHULApprovePrintsData_AUDIT(List<GetHULPrints> command);
    //Audit-Rejected
    Task<object> GetHULRejectDataPrints_AUDIT(GetHULPrints command);
    Task<object> UpdateHULRejectPrintsData_AUDIT(List<GetHULPrints> command);
    //Audit-AutoReject
    Task<object> GetHULAutoRejectDataPrints_AUDIT(GetHULPrints command);
    Task<object> UpdateHULAutoRejectPrintsData_AUDIT(List<GetHULPrints> command);
    //HUL-LOTNOchange
    Task<object> GetHULLotNoData(GetLotNoChange command);

    Task<object> GetManageScreenCols(GetScreendata command);
    Task<object> GetInsertScreenCols(GetScreendata command);

    Task<object> GetUserAllocationdata();
    Task<object> GetImeiImprovementdata();//GetImeiRejectiondata
    Task<object> GetImeiRejectiondata();
}
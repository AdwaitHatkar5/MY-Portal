using CIMT.Portal.Application.Common.Commands.Master;
using CIMT.Portal.Application.Common.DTO.Master;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CIMT.Portal.Application.Common.Interfaces;

public interface IAllocationRepository
{
    Task<IEnumerable<UserAllocationDTO>> UserAllocation(List<PlanAllocationCommand> command);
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
    //DAT Approved Page API
    Task<object> GetHULDataPrints(GetHULPrints command);
    Task<object> UpdateHULPrintsData(List<GetHULPrints> command);
    //DAT Rejected Page API
    Task<object> GetHULRejectDataPrints(GetHULPrints command);
    Task<object> UpdateHULRejectPrintsData(List<GetHULPrints> command);
    //AUDIT Approved Page API
    Task<object> GetHULApproveDataPrints_AUDIT(GetHULPrints command);
    Task<object> UpdateHULApprovePrintsData_AUDIT(List<GetHULPrints> command);
    //AUDIT Rejected Page API
    Task<object> GetHULRejectDataPrints_AUDIT(GetHULPrints command);
    Task<object> UpdateHULRejectPrintsData_AUDIT(List<GetHULPrints> command);
    //AUDIT Auto-Reject Page API
    Task<object> GetHULAutoRejectDataPrints_AUDIT(GetHULPrints command);
    Task<object> UpdateHULAutoRejectPrintsData_AUDIT(List<GetHULPrints> command);
    //Check LotNo
    Task<object> GetHULLotNoData(GetLotNoChange command);
    Task<object> GetManageScreenCols(GetScreendata command);
    Task<object> GetInsertScreenCols(GetScreendata command);
    //HulReports Data
    Task<object> GetUserAllocationdata();
    Task<object> GetImeiImprovementdata();
    Task<object> GetImeiRejectiondata();

}
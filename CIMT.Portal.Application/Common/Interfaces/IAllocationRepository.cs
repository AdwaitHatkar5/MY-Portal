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
    //Approved Page API
    Task<object> GetHULDataPrints(GetHULPrints command);
    Task<object> UpdateHULPrintsData(List<GetHULPrints> command);
    //Rejected Page API
    Task<object> GetHULRejectDataPrints(GetHULPrints command);
    Task<object> UpdateHULRejectPrintsData(List<GetHULPrints> command);
}
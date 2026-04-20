using CIMT.Portal.Application.Common.Commands.Master;
using CIMT.Portal.Application.Common.DTO.Master;
using CIMT.Portal.Application.Common.Interfaces;
using CIMT.Portal.Application.Services.Interface;
using CIMT.Portal.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CIMT.Portal.Application.Services.Implementation;

public class AllocationService(IUnitOfWork unitOfWork) : IAllocationService
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    public async Task<Result<UserAllocationDTO>> UserAllocation(List<PlanAllocationCommand> command)
    {

        var result = (await _unitOfWork.AllocationRepository.UserAllocation(command))
             .FirstOrDefault();

        if (result is null)
        {
            return Result<UserAllocationDTO>.Failure("No Data found for User Allocation API.");
        }

        return Result<UserAllocationDTO>.Success(result);
    }
    public async Task<object> GetDataAllocation(GetDataAllocationCommand command)
    {

        var result = await _unitOfWork.AllocationRepository.GetDataAllocation(command);

        if (result is null)
        {
            return Result<object>.Failure("No Data found for Data Allocation API");
        }

        return Result<object>.Success(result);
    }
    public async Task<object> GetPrintsData(GetPrintsDataCommand command)
    {

        var result = await _unitOfWork.AllocationRepository.GetPrintsData(command);

        if (result is null)
        {
            return Result<object>.Failure("No Data found for GetPrintsData API");
        }

        return Result<object>.Success(result);
    }
    public async Task<object> GetPrintsListData(GetPrintsDataCommand command)
    {

        var result = await _unitOfWork.AllocationRepository.GetPrintsListData(command);

        if (result is null)
        {
            return Result<object>.Failure("No Data found for GetPrintsData API.");
        }

        return Result<object>.Success(result);
    }

    public async Task<object> GetHULDataAllocation(GetHulDataCommand command)
    {

        var result = await _unitOfWork.AllocationRepository.GetHULDataAllocation(command);

        if (result is null)
        {
            return Result<object>.Failure("No Data found for GetHULDataAllocation API.");
        }

        return Result<object>.Success(result);
    }

    public async Task<object> UpdatePrintsArtwork(List<GetArtworkCommand> command)
    {

        var result = await _unitOfWork.AllocationRepository.UpdatePrintsArtwork(command);

        if (result is null)
        {
            return Result<object>.Failure("No Data found for GetPrintsArtwork API.");
        }

        return Result<object>.Success(result);
    }
    public async Task<object> PostPrintsData(List<PostPrintsDataCommand> command)
    {

        var result = await _unitOfWork.AllocationRepository.PostPrintsData(command);

        if (result is null)
        {
            return Result<object>.Failure("No Data found for PostPrintData API.");
        }

        return Result<object>.Success(result);
    }
    #region HUL Remarks
    public async Task<object> UploadHulRemarks(DataTable dt)
    {

        var result = await _unitOfWork.AllocationRepository.UploadHulRemarks(dt);

        if (result is null)
        {
            return Result<object>.Failure("No Data found for UploadHulRemarks API.");
        }

        return Result<object>.Success(result);
    }
    public async Task<object> ManageHulRemarks(GetRemarksCommand command)
    {

        var result = await _unitOfWork.AllocationRepository.ManageHulRemarks(command);

        if (result is null)
        {
            return Result<object>.Failure("No Data found for ManageHulRemarks API.");
        }

        return Result<object>.Success(result);
    }
    #endregion
    public async Task<object> HULPlanAllocation(List<GetHulDataCommand> command)
    {

        var result = await _unitOfWork.AllocationRepository.HULPlanAllocation(command);

        if (result is null)
        {
            return Result<object>.Failure("No Data found for HULPlanAllocation API.");
        }
        else if (result == string.Empty)
        {
            return Result<object>.Failure("No Data found for GetHULUserAllocation API.");
        }
        return Result<object>.Success(result);
    }
    public async Task<object> GetHULUserAllocation(GetHulUserDataCommand command)
    {

        var result = await _unitOfWork.AllocationRepository.GetHULUserAllocation(command);

        if (result is null || result == "{object[0]}")
        {
            return Result<object>.Failure("No Data found for GetHULUserAllocation API.");
        }

        return Result<object>.Success(result);

    }
    #region DAT-APPROVED
    public async Task<object> GetHULDataPrints(GetHULPrints command)
    {

        var result = await _unitOfWork.AllocationRepository.GetHULDataPrints(command);

        if (result is null || result == "{object[0]}")
        {
            return Result<object>.Failure("No Data found for GetHULUserAllocation API.");
        }

        return Result<object>.Success(result);

    }
    public async Task<object> UpdateHULPrintsData(List<GetHULPrints> command)
    {

        var result = await _unitOfWork.AllocationRepository.UpdateHULPrintsData(command);

        if (result is null || result == "{object[0]}")
        {
            return Result<object>.Failure("No Data found for UpdateHULPrintsData API.");
        }

        return Result<object>.Success(result);

    }
    #endregion
    #region DAT-REJECTED
    //DAT REJECTED
    public async Task<object> GetHULRejectDataPrints(GetHULPrints command)
    {

        var result = await _unitOfWork.AllocationRepository.GetHULRejectDataPrints(command);

        if (result is null || result == "{object[0]}")
        {
            return Result<object>.Failure("No Data found for GetHULUserAllocation API.");
        }

        return Result<object>.Success(result);

    }
    public async Task<object> UpdateHULRejectPrintsData(List<GetHULPrints> command)
    {

        var result = await _unitOfWork.AllocationRepository.UpdateHULRejectPrintsData(command);

        if (result is null || result == "{object[0]}")
        {
            return Result<object>.Failure("No Data found for UpdateHULPrintsData API.");
        }

        return Result<object>.Success(result);

    }
    #endregion
    #region AUDIT-APPROVED
    //AUDIT APPROVED
    public async Task<object> GetHULApproveDataPrints_AUDIT(GetHULPrints command)
    {

        var result = await _unitOfWork.AllocationRepository.GetHULApproveDataPrints_AUDIT(command);

        if (result is null || result == "{object[0]}")
        {
            return Result<object>.Failure("No Data found for GetHULUserAllocation API.");
        }

        return Result<object>.Success(result);

    }
    public async Task<object> UpdateHULApprovePrintsData_AUDIT(List<GetHULPrints> command)
    {

        var result = await _unitOfWork.AllocationRepository.UpdateHULApprovePrintsData_AUDIT(command);

        if (result is null || result == "{object[0]}")
        {
            return Result<object>.Failure("No Data found for UpdateHULPrintsData API.");
        }

        return Result<object>.Success(result);
    }
    #endregion
    #region AUDIT-REJECTED
    //AUDIT APPROVED
    public async Task<object> GetHULRejectDataPrints_AUDIT(GetHULPrints command)
    {

        var result = await _unitOfWork.AllocationRepository.GetHULRejectDataPrints_AUDIT(command);

        if (result is null || result == "{object[0]}")
        {
            return Result<object>.Failure("No Data found for GetHULUserAllocation API.");
        }

        return Result<object>.Success(result);

    }
    public async Task<object> UpdateHULRejectPrintsData_AUDIT(List<GetHULPrints> command)
    {

        var result = await _unitOfWork.AllocationRepository.UpdateHULRejectPrintsData_AUDIT(command);

        if (result is null || result == "{object[0]}")
        {
            return Result<object>.Failure("No Data found for UpdateHULPrintsData API.");
        }

        return Result<object>.Success(result);
    }
    #endregion

    #region AUTOREJECT
    //AUDIT APPROVED
    public async Task<object> GetHULAutoRejectDataPrints_AUDIT(GetHULPrints command)
    {

        var result = await _unitOfWork.AllocationRepository.GetHULAutoRejectDataPrints_AUDIT(command);

        if (result is null || result.ToString() == "{object[0]}")
        {
            return Result<object>.Failure("No Data found for GetHULUserAllocation API.");
        }

        return Result<object>.Success(result);

    }
    public async Task<object> UpdateHULAutoRejectPrintsData_AUDIT(List<GetHULPrints> command)
    {

        var result = await _unitOfWork.AllocationRepository.UpdateHULAutoRejectPrintsData_AUDIT(command);

        if (result is null || result.ToString() == "{object[0]}")
        {
            return Result<object>.Failure("No Data found for UpdateHULPrintsData API.");
        }

        return Result<object>.Success(result);
    }
    #endregion
    #region LOTNO-AUDIT
    public async Task<object> GetHULLotNoData(GetLotNoChange command)
    {

        var result = await _unitOfWork.AllocationRepository.GetHULLotNoData(command);

        if (result is null || result.ToString() == "{object[0]}")
        {
            return Result<object>.Failure("No Data found for GetHULUserAllocation API.");
        }

        return Result<object>.Success(result);

    }
    #endregion

    public async Task<object> GetManageScreenCols(GetScreendata command)
    {

        var result = await _unitOfWork.AllocationRepository.GetManageScreenCols(command);

        if (result is null || result.ToString() == "{object[0]}")
        {
            return Result<object>.Failure("No Data found for GetHULUserAllocation API.");
        }

        return Result<object>.Success(result);

    }

    public async Task<object> GetInsertScreenCols(GetScreendata command)
    {

        var result = await _unitOfWork.AllocationRepository.GetInsertScreenCols(command);

        if (result is null || result.ToString() == "{object[0]}")
        {
            return Result<object>.Failure("No Data found for GetHULUserAllocation API.");
        }

        return Result<object>.Success(result);

    }
    #region HUL REPORTS
    public async Task<object> GetUserAllocationdata()
    {

        var result = await _unitOfWork.AllocationRepository.GetUserAllocationdata();

        if (result is null || result.ToString() == "{object[0]}")
        {
            return Result<object>.Failure("No Data found for GetHULUserAllocation API.");
        }

        return Result<object>.Success(result);

    }
    //Task<object> GetImeiImprovementdata()

    public async Task<object> GetImeiImprovementdata()
    {

        var result = await _unitOfWork.AllocationRepository.GetImeiImprovementdata();

        if (result is null || result.ToString() == "{object[0]}")
        {
            return Result<object>.Failure("No Data found for GetHULUserAllocation API.");
        }

        return Result<object>.Success(result);

    }
    public async Task<object> GetImeiRejectiondata()
    {

        var result = await _unitOfWork.AllocationRepository.GetImeiRejectiondata();

        if (result is null || result.ToString() == "{object[0]}")
        {
            return Result<object>.Failure("No Data found for GetHULUserAllocation API.");
        }

        return Result<object>.Success(result);

    }
    #endregion
}

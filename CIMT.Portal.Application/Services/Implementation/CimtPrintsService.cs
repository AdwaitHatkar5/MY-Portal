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

public class CimtPrintsService(IUnitOfWork unitOfWork) : ICimtPrintsService
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    public async Task<object> ManageCimtRemarks(GetCimtRemarksCommand command)
    {

        var result = await _unitOfWork.CimtPrintsRepository.ManageCimtRemarks(command);

        if (result is null || result == "{object[0]}")
        {
            return Result<object>.Failure("No Data found for ManageHulRemarks API.");
        }

        return Result<object>.Success(result);
    }

    public async Task<object> UploadCimtRemarks(DataTable dt)
    {

        var result = await _unitOfWork.CimtPrintsRepository.UploadCimtRemarks(dt);

        if (result is null || result == "{object[0]}")
        {
            return Result<object>.Failure("No Data found for UploadHulRemarks API.");
        }

        return Result<object>.Success(result);
    }
    public async Task<object> CimtPrintsApproval(CimtPrintsCommandApproval command)
    {

        var result = await _unitOfWork.CimtPrintsRepository.CimtPrintsApproval(command);

        if (result is null || result == "{object[0]}")
        {
            return Result<object>.Failure("No Data found for CimtApproval API.");
        }

        return Result<object>.Success(result);
    }
    public async Task<object> UpdateCimtPrintsApproval(List<CimtPrintsCommandApproval> command)
    {

        var result = await _unitOfWork.CimtPrintsRepository.UpdateCimtPrintsApproval(command);

        if (result is null || result == "{object[0]}")
        {
            return Result<object>.Failure("No Data found for CimtApproval API.");
        }

        return Result<object>.Success(result);
    }
    public async Task<object> CimtPrintsRejected(CimtPrintsCommandRejected command)
    {

        var result = await _unitOfWork.CimtPrintsRepository.CimtPrintsRejected(command);

        if (result is null || result == "{object[0]}")
        {
            return Result<object>.Failure("No Data found for CimtApproval API.");
        }

        return Result<object>.Success(result);
    }
    public async Task<object> UpdateCimtPrintsRejected(List<CimtPrintsCommandRejected> command)
    {

        var result = await _unitOfWork.CimtPrintsRepository.UpdateCimtPrintsRejected(command);

        if (result is null || result == "{object[0]}")
        {
            return Result<object>.Failure("No Data found for CimtApproval API.");
        }

        return Result<object>.Success(result);
    }
    public async Task<object> CimtPrintsPartial(CimtPrintsCommandPartial command)
    {

        var result = await _unitOfWork.CimtPrintsRepository.CimtPrintsPartial(command);

        if (result is null || result == "{object[0]}")
        {
            return Result<object>.Failure("No Data found for CimtApproval API.");
        }

        return Result<object>.Success(result);
    }
    public async Task<object> UpdateCimtPrintsPartial(List<CimtPrintsCommandPartial> command)
    {

        var result = await _unitOfWork.CimtPrintsRepository.UpdateCimtPrintsPartial(command);

        if (result is null || result == "{object[0]}")
        {
            return Result<object>.Failure("No Data found for CimtApproval API.");
        }

        return Result<object>.Success(result);
    }
    public async Task<object> CimtPrintsHold(CimtPrintsCommandHold command)
    {

        var result = await _unitOfWork.CimtPrintsRepository.CimtPrintsHold(command);

        if (result is null || result == "{object[0]}")
        {
            return Result<object>.Failure("No Data found for CimtApproval API.");
        }

        return Result<object>.Success(result);
    }
    public async Task<object> UpdateCimtPrintsHold(List<CimtPrintsCommandHold> command)
    {

        var result = await _unitOfWork.CimtPrintsRepository.UpdateCimtPrintsHold(command);

        if (result is null || result == "{object[0]}")
        {
            return Result<object>.Failure("No Data found for CimtApproval API.");
        }

        return Result<object>.Success(result);
    }
}
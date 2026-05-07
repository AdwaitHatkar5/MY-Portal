using CIMT.Portal.Application.Common.Commands.Master;
using CIMT.Portal.Application.Common.Commands.Execution;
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

public class CimtPlanAllocationService(IUnitOfWork unitOfWork) : ICimtPlanAllocationService
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    public async Task<object> GetPlanDropdowns(Plandropdownsrecord command)
    {

        var result = await _unitOfWork.CimtPlanAllocationRepository.GetPlanDropdowns(command);

        if (result is null || result == "{object[0]}")
        {
            return Result<object>.Failure("No Data found for ManageHulRemarks API.");
        }

        return Result<object>.Success(result);
    }
    public async Task<object> Showplanviews(Planviewrecord command)
    {

        var result = await _unitOfWork.CimtPlanAllocationRepository.Showplanviews(command);

        if (result is null || result == "{object[0]}")
        {
            return Result<object>.Failure("No Data found for ManageHulRemarks API.");
        }

        return Result<object>.Success(result);
    }
    public async Task<object> UpdateAllocation(List<Planallocationrecord> command)
    {

        var result = await _unitOfWork.CimtPlanAllocationRepository.UpdateAllocation(command);

        if (result is null || result == "{object[0]}")
        {
            return Result<object>.Failure("No Data found for ManageHulRemarks API.");
        }

        return Result<object>.Success(result);
    }
    public async Task<object> GetPointersDropdown(DdpnMapPointerCommand command)
    {

        var result = await _unitOfWork.CimtPlanAllocationRepository.GetPointersDropdown(command);

        if (result is null || result == "{object[0]}")
        {
            return Result<object>.Failure("No Data found for GetPointersDropdown API.");
        }

        return Result<object>.Success(result);
    }
    public async Task<object> InsertMapPointers(List<ShowMapPointerCommand> command)
    {

        var result = await _unitOfWork.CimtPlanAllocationRepository.InsertMapPointers(command);

        if (result is null || result == "{object[0]}")
        {
            return Result<object>.Failure("No Data found for GetPointersDropdown API.");
        }

        return Result<object>.Success(result);
    }

    public async Task<object> ShowMapPointers(ShowMapPointerCommand command)
    {

        var result = await _unitOfWork.CimtPlanAllocationRepository.ShowMapPointers(command);

        if (result is null || result == "{object[0]}")
        {
            return Result<object>.Failure("No Data found for GetPointersDropdown API.");
        }

        return Result<object>.Success(result);
    }
}
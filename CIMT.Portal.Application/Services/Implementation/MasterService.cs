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

public class MasterService(IUnitOfWork unitOfWork) : IMasterService
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    public async Task<Result<IEnumerable<ArtworkDTO>>> GetArtworkDetailsAsync(ArtworkCommand command)
    {
        var result = await _unitOfWork.MasterRepository.GetArtworkDetailsAsync(command);

        if (result is null || !result.Any())
        {
            return Result<IEnumerable<ArtworkDTO>>.Failure("No artworks found.");
        }

        return Result<IEnumerable<ArtworkDTO>>.Success(result);
    }

    public async Task<Result<IEnumerable<PostReccaRemarkDTO>>> GetPostReccaRemarksAsync(PostReccaRemarkCommand command)
    {
        var result = await _unitOfWork.MasterRepository.GetPostReccaRemarkAsync(command);

        if (result is null || !result.Any())
        {
            return Result<IEnumerable<PostReccaRemarkDTO>>.Failure("No remarks found.");
        }

        return Result<IEnumerable<PostReccaRemarkDTO>>.Success(result);
    }

    public async Task<Result<IEnumerable<UserProjectDTO>>> GetUserProjectsAsync()
    {
        var result = await _unitOfWork.MasterRepository.GetUserProjectsAsync();

        if (result is null || !result.Any())
        {
            return Result<IEnumerable<UserProjectDTO>>.Failure("No Projects found.");
        }

        return Result<IEnumerable<UserProjectDTO>>.Success(result);
    }

    public async Task<Result<IEnumerable<DevModeDTO>>> GetDevModeAsync(DevModeCommand command)
    {
        var result = await _unitOfWork.MasterRepository.GetDevModeAsync(command);

        if (result is null || !result.Any())
        {
            return Result<IEnumerable<DevModeDTO>>.Failure("No remarks found.");
        }

        return Result<IEnumerable<DevModeDTO>>.Success(result);
    }
    public async Task<string> UploadProjectExcel(DataTable dt)
    {
        return await _unitOfWork.MasterRepository.UploadProjectExcel(dt);
    }
    public async Task ConfirmUpload(int flag)
    {
        await _unitOfWork.MasterRepository.ConfirmUpload(flag);
    }
    public async Task UploadHulPrints(DataTable dt)
    {
        await _unitOfWork.MasterRepository.UploadHulPrints(dt);
    }

    public async Task<object> SummaryDataShow(int flag)
    {
        var result = await _unitOfWork.MasterRepository.SummaryDataShow(flag);

        return result;
    }
    public async Task<object> UploadHulPlan(DataTable dt)
    {
        var result = await _unitOfWork.MasterRepository.UploadHulPlan(dt);

        return result;
    }
    public async Task<object> UploadArtwork(DataTable dt)
    {
        var result = await _unitOfWork.MasterRepository.UploadArtwork(dt);

        return result;
    }
    public async Task<byte[]> HULSuccessPlan_Dump()
    {
        var result = await _unitOfWork.MasterRepository.HULSuccessPlan_Dump();

        return result;
    }
    public async Task<byte[]> HULPrints_Dump()
    {
        var result = await _unitOfWork.MasterRepository.HULPrints_Dump();

        return result;
    }
    public async Task<byte[]> HULSuccessPlan_Export(GetHulExportDataCommand command)
    {
        var result = await _unitOfWork.MasterRepository.HULSuccessPlan_Export(command);

        return result;
    }

    public async Task<object> GetDropdownData(string type)
    {
        var result = await _unitOfWork.MasterRepository.GetDropdownData(type);

        return result;
    }

    public async Task<object> CimtManageArtwork(ArtworkManageCommand command)
    {

        var result = await _unitOfWork.MasterRepository.CimtManageArtwork(command);

        if (result is null || result == "{object[0]}")
        {
            return Result<object>.Failure("No Data found for UpdateHULPrintsData API.");
        }

        return Result<object>.Success(result);
    }
    public async Task<byte[]> CimtArtwork_Export(ArtworkManageCommand command)
    {

        var result = await _unitOfWork.MasterRepository.CimtArtwork_Export(command);

        return result;
    }
    public async Task<byte[]> CimtProject_Export(CimtPrintsExport command)
    {

        var result = await _unitOfWork.MasterRepository.CimtProject_Export(command);

        return result;
    }
}

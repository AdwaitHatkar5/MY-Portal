using CIMT.Portal.Application.Common.Commands.Master;
using CIMT.Portal.Application.Common.DTO.Master;
using CIMT.Portal.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Application.Services.Interface;

public interface IMasterService
{
    Task<Result<IEnumerable<ArtworkDTO>>> GetArtworkDetailsAsync(ArtworkCommand command);
    Task<Result<IEnumerable<PostReccaRemarkDTO>>> GetPostReccaRemarksAsync(PostReccaRemarkCommand command);
    Task<Result<IEnumerable<UserProjectDTO>>> GetUserProjectsAsync();
    Task<Result<IEnumerable<DevModeDTO>>> GetDevModeAsync(DevModeCommand command);
    Task<string> UploadProjectExcel(DataTable dt);
    Task ConfirmUpload(int flag);
    Task UploadHulPrints(DataTable dt);
    Task<object> SummaryDataShow(int flag);
    Task<object> UploadHulPlan(DataTable dt);
    Task<object> UploadArtwork(DataTable dt);
    Task<byte[]> HULSuccessPlan_Dump();
    Task<object> GetDropdownData(string type);
    Task<byte[]> HULSuccessPlan_Export(GetHulExportDataCommand command);
    Task<byte[]> HULPrints_Dump();
    Task<object> CimtManageArtwork(ArtworkManageCommand command);
    Task<byte[]> CimtArtwork_Export(ArtworkManageCommand command);
    Task<byte[]> CimtProject_Export(CimtPrintsExport command);
}

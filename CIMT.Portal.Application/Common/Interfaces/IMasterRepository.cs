using CIMT.Portal.Application.Common.Commands.Master;
using CIMT.Portal.Application.Common.DTO.Master;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CIMT.Portal.Application.Common.Interfaces;

public interface IMasterRepository
{
    Task<IEnumerable<ArtworkDTO>> GetArtworkDetailsAsync(ArtworkCommand command);
    Task<IEnumerable<PostReccaRemarkDTO>> GetPostReccaRemarkAsync(PostReccaRemarkCommand command);
    Task<IEnumerable<UserProjectDTO>> GetUserProjectsAsync();
    Task<IEnumerable<DevModeDTO>> GetDevModeAsync(DevModeCommand command);
    Task<string> UploadProjectExcel(DataTable dt);
    Task ConfirmUpload(int flag);
    Task UploadHulPrints(DataTable dt);
    Task<object> SummaryDataShow(int flag);
    Task<object> UploadHulPlan(DataTable dt);
    Task<object> UploadArtwork(DataTable dt);
    Task<byte[]> HULSuccessPlan_Dump();
    Task<byte[]> HULPrints_Dump();
    Task<IEnumerable<object>> GetDropdownData(string type);
    Task<byte[]> HULSuccessPlan_Export(GetHulExportDataCommand command);
    Task<object> CimtManageArtwork(ArtworkManageCommand command);
    Task<byte[]> CimtArtwork_Export(ArtworkManageCommand command);
    Task<byte[]> CimtProject_Export(CimtPrintsExport command);

}

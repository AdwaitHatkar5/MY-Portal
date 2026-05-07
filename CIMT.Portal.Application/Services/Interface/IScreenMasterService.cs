using CIMT.Portal.Application.Common.DTO.Auth;
using CIMT.Portal.Application.Common.DTO.ScreenMaster;
using CIMT.Portal.Domain.Common;

namespace CIMT.Portal.Application.Services
{
    public interface IScreenMasterService
    {
        Task<dynamic> GetScreensData(int RoleId);
        Task<dynamic> UpdateScreenData(List<ScreenMasterDto> screendata);
    }
}
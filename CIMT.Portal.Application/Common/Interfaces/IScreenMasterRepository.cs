using CIMT.Portal.Application.Common.DTO.Auth;
using CIMT.Portal.Application.Common.DTO.ScreenMaster;

namespace CIMT.Portal.Application.Common.Interfaces
{
    public interface IScreenMasterRepository
    {
        Task<dynamic> GetScreenListData(int? RoleId);
        Task<dynamic> UpdateScreenData(List<ScreenMasterDto> screenLists);
    }
}
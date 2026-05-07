using CIMT.Portal.Application.Common.DTO.Auth;
using CIMT.Portal.Application.Common.DTO.ScreenMaster;
using CIMT.Portal.Application.Common.Interfaces;
using CIMT.Portal.Domain.Common;
using Microsoft.Extensions.Configuration;

namespace CIMT.Portal.Application.Services.Implementation
{
    public class ScreenMasterService(IUnitOfWork unitOfWork, IConfiguration config) : IScreenMasterService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IConfiguration _config = config;

        public async Task<dynamic> GetScreensData(int RoleId)
        {
            try
            {
                var data = await _unitOfWork.ScreenMasterRepository.GetScreenListData(RoleId);
                return data;
            }
            catch (System.Exception ex)
            {
                return Task.FromResult<dynamic>(ex.Message);
            }
        }
        public async Task<dynamic> UpdateScreenData(List<ScreenMasterDto> screendata)
        {
            try
            {
                var data = _unitOfWork.ScreenMasterRepository.UpdateScreenData(screendata);
                return data;
            }
            catch (System.Exception ex)
            {
                return ex.Message;
            }
        }
    }
}
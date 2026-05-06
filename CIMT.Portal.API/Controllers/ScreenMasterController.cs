using CIMT.Portal.Application.Common.DTO.ScreenMaster;
using CIMT.Portal.Application.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CIMT.Portal.API.Controllers
{
    [Authorize]
    public class ScreenMasterController(IServiceManager serviceManager,
    IServiceProvider serviceProvider) : BaseApiController(serviceProvider)
    {
        private readonly IServiceManager _serviceManager = serviceManager;

        [HttpPost("GetScreenData")]
        public async Task<IActionResult> GetScreenData(int RoleId)
        {
            var data = await _serviceManager.screenMasterService.GetScreensData(RoleId);
            return Ok(data);
        }
        [HttpPost("UpdateScreenData")]
        public async Task<IActionResult> UpdateScreenData(List<ScreenMasterDto> screenMasters)
        {
            var data = await _serviceManager.screenMasterService.UpdateScreenData(screenMasters);
            return Ok(data);
        }
    }
}
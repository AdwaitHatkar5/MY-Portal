using CIMT.Portal.Application.Common.Commands.Master;
using CIMT.Portal.Application.Services.Implementation;
using CIMT.Portal.Application.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ExcelDataReader;
using System.Data;
using System.Text;
using CIMT.Portal.Domain.Common;

namespace CIMT.Portal.API.Controllers;

[Authorize]
public class HulViewPrintsController(IServiceManager serviceManager,
    IServiceProvider serviceProvider) : BaseApiController(serviceProvider)
{
    private readonly IServiceManager _serviceManager = serviceManager;

    //Approved Pages
    [HttpPost("GetApprovePageData")]
    public async Task<object> GetHULDataPrints([FromBody] GetHULPrints command)
    {
        try
        {
            var result = await _serviceManager.AllocationService.GetHULDataPrints(command);
            return result;
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
    [HttpPost("UpdateApprovePageData")]
    public async Task<object> UpdateHULPrintsData([FromBody] List<GetHULPrints> command)
    {
        try
        {
            var result = await _serviceManager.AllocationService.UpdateHULPrintsData(command);
            return result;
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    //Rejected Page
    [HttpPost("GetRejectPageData")]
    public async Task<object> GetHULRejectDataPrints([FromBody] GetHULPrints command)
    {
        try
        {
            var result = await _serviceManager.AllocationService.GetHULRejectDataPrints(command);
            return result;
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
    [HttpPost("UpdateRejectPageData")]
    public async Task<object> UpdateHULRejectPrintsData([FromBody] List<GetHULPrints> command)
    {
        try
        {
            var result = await _serviceManager.AllocationService.UpdateHULRejectPrintsData(command);
            return result;
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
}

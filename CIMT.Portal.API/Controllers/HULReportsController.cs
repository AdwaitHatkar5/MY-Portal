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

[AllowAnonymous]
public class HulReportsController(IServiceManager serviceManager,
    IServiceProvider serviceProvider) : BaseApiController(serviceProvider)
{
    private readonly IServiceManager _serviceManager = serviceManager;

    [HttpPost("USER_ALLOCATION_DATA")]
    public async Task<object> GetUserAllocationdata()
    {
        try
        {
            var result = await _serviceManager.AllocationService.GetUserAllocationdata();
            return result;
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    [HttpPost("IMEI_IMPROVEMENT")]
    public async Task<object> GetImeiImprovementdata()
    {
        try
        {
            var result = await _serviceManager.AllocationService.GetImeiImprovementdata();
            return result;
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
    [HttpPost("IMEI_REJECTION_SUMMARY")]
    public async Task<object> GetImeiRejectiondata()
    {
        try
        {
            var result = await _serviceManager.AllocationService.GetImeiRejectiondata();
            return result;
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
}
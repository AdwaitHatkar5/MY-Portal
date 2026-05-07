using CIMT.Portal.Application.Common.Commands.Master;
using CIMT.Portal.Application.Common.Commands.Execution;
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
public class CimtPlanAllocationController(IServiceManager serviceManager,
    IServiceProvider serviceProvider) : BaseApiController(serviceProvider)
{
    private readonly IServiceManager _serviceManager = serviceManager;
    [HttpPost("Dropdowns")]
    public async Task<object> GetPlanDropdowns([FromBody] Plandropdownsrecord command)
    {
        try
        {
            var result = await _serviceManager.CimtPlanAllocationService.GetPlanDropdowns(command);
            return result;
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
    [HttpPost("Planviews")]
    public async Task<object> Showplanviews([FromBody] Planviewrecord command)
    {
        try
        {
            var result = await _serviceManager.CimtPlanAllocationService.Showplanviews(command);
            return result;
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
    [HttpPost("UpdateAllocation")]
    public async Task<object> UpdateAllocation([FromBody] List<Planallocationrecord> command)
    {
        try
        {
            var result = await _serviceManager.CimtPlanAllocationService.UpdateAllocation(command);
            return result;
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
    [HttpPost("GetPointersDropdown")]
    public async Task<object> GetPointersDropdown([FromBody] DdpnMapPointerCommand command)
    {
        try
        {
            var result = await _serviceManager.CimtPlanAllocationService.GetPointersDropdown(command);
            return result;
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
    [HttpPost("InsertMapPointers")]
    public async Task<object> InsertMapPointers([FromBody] List<ShowMapPointerCommand> command)
    {
        try
        {
            var result = await _serviceManager.CimtPlanAllocationService.InsertMapPointers(command);
            return result;
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
    [HttpPost("ShowMapPointers")]
    public async Task<object> ShowMapPointers([FromBody] ShowMapPointerCommand command)
    {
        try
        {
            var result = await _serviceManager.CimtPlanAllocationService.ShowMapPointers(command);
            return result;
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
}
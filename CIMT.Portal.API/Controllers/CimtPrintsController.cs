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
public class CimtPrintsController(IServiceManager serviceManager,
    IServiceProvider serviceProvider) : BaseApiController(serviceProvider)
{
    private readonly IServiceManager _serviceManager = serviceManager;

    //Approved Pages
    [HttpPost("GetCimtApprovedData")]
    public async Task<object> CimtPrintsApproval([FromBody] CimtPrintsCommandApproval command)
    {
        try
        {
            var result = await _serviceManager.CimtPrintsService.CimtPrintsApproval(command);
            return result;
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
    [HttpPost("UpdateCimtApprovedData")]
    public async Task<object> UpdateCimtPrintsApproval([FromBody] List<CimtPrintsCommandApproval> command)
    {
        try
        {
            var result = await _serviceManager.CimtPrintsService.UpdateCimtPrintsApproval(command);
            return result;
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
    [HttpPost("GetCimtRejectedData")]
    public async Task<object> CimtPrintsRejected([FromBody] CimtPrintsCommandRejected command)
    {
        try
        {
            var result = await _serviceManager.CimtPrintsService.CimtPrintsRejected(command);
            return result;
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
    [HttpPost("UpdateCimtRejectedData")]
    public async Task<object> UpdateCimtPrintsRejected([FromBody] List<CimtPrintsCommandRejected> command)
    {
        try
        {
            var result = await _serviceManager.CimtPrintsService.UpdateCimtPrintsRejected(command);
            return result;
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
    [HttpPost("GetCimtPartialData")]
    public async Task<object> CimtPrintsPartial([FromBody] CimtPrintsCommandPartial command)
    {
        try
        {
            var result = await _serviceManager.CimtPrintsService.CimtPrintsPartial(command);
            return result;
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
    [HttpPost("UpdateCimtPartialData")]
    public async Task<object> UpdateCimtPrintsPartial([FromBody] List<CimtPrintsCommandPartial> command)
    {
        try
        {
            var result = await _serviceManager.CimtPrintsService.UpdateCimtPrintsPartial(command);
            return result;
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
    /// <summary>
    /// This is function for Hold --> Which will refered as PendingForClarification
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [HttpPost("GetCimtHoldData")]
    public async Task<object> CimtPrintsHold([FromBody] CimtPrintsCommandHold command)
    {
        try
        {
            var result = await _serviceManager.CimtPrintsService.CimtPrintsHold(command);
            return result;
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
    [HttpPost("UpdateCimtHoldData")]
    public async Task<object> UpdateCimtPrintsHold([FromBody] List<CimtPrintsCommandHold> command)
    {
        try
        {
            var result = await _serviceManager.CimtPrintsService.UpdateCimtPrintsHold(command);
            return result;
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
}
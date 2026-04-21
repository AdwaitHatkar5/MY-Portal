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
}
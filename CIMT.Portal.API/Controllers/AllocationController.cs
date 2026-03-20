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
public class AllocationController(IServiceManager serviceManager,
    IServiceProvider serviceProvider) : BaseApiController(serviceProvider)
{
    private readonly IServiceManager _serviceManager = serviceManager;

    [HttpPost("UserAllocation")]
    public async Task<object> UserAllocation([FromBody] List<PlanAllocationCommand> command)
    {
        try
        {
            var result = await _serviceManager.AllocationService.UserAllocation(command);

            return result;
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
    [HttpPost("GetDataAllocation")]
    public async Task<object> GetDataAllocation([FromBody] GetDataAllocationCommand command)
    {
        try
        {
            var result = await _serviceManager.AllocationService.GetDataAllocation(command);
            return result;
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
    [AllowAnonymous]
    [HttpPost("GetProjects")]
    public async Task<object> GetProjects([FromBody] GetDataAllocationCommand command)
    {
        try
        {
            if (command.Flag == "CIMT")
            {
                var result = await _serviceManager.AllocationService.GetDataAllocation(command);

                return result;
            }
            var obj = "Incorrect Input to fetch the data.";
            return obj;
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
    [HttpPost("GetPrintsData")]
    public async Task<object> GetPrintsData([FromBody] GetPrintsDataCommand command)
    {
        try
        {
            var result = await _serviceManager.AllocationService.GetPrintsData(command);
            return result;
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
    [HttpPost("GetPrintsListData")]
    public async Task<object> GetPrintsListData([FromBody] GetPrintsDataCommand command)
    {
        try
        {
            var result = await _serviceManager.AllocationService.GetPrintsListData(command);
            return result;
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
    [HttpPost("GetHULDataAllocation")]
    public async Task<object> GetHULDataAllocation([FromBody] GetHulDataCommand command)
    {
        try
        {
            var result = await _serviceManager.AllocationService.GetHULDataAllocation(command);
            return result;
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
    [HttpPost("UpdatePrintsArtwork")]
    public async Task<object> UpdatePrintsArtwork([FromBody] List<GetArtworkCommand> command)
    {
        try
        {
            var result = await _serviceManager.AllocationService.UpdatePrintsArtwork(command);
            return result;
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
    [HttpPost("PostPrintsData")]
    public async Task<object> PostPrintsData([FromBody] List<PostPrintsDataCommand> command)
    {
        try
        {
            var result = await _serviceManager.AllocationService.PostPrintsData(command);
            return result;
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
}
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
public class HulDataController(IServiceManager serviceManager,
    IServiceProvider serviceProvider) : BaseApiController(serviceProvider)
{
    private readonly IServiceManager _serviceManager = serviceManager;

    [HttpPost("UploadHulRemarks")]
    public async Task<object> UploadHulRemarks(IFormFile file)
    {
        try
        {
            if (file == null || file.Length == 0)
                return BadRequest("File not uploaded.");

            DataTable dt = new DataTable();
            int dataValid = 0;
            bool headerRead = false;

            using (var stream = file.OpenReadStream())
            using (var reader = new StreamReader(stream))
            {
                while (!reader.EndOfStream)
                {
                    var line = await reader.ReadLineAsync();
                    var values = line.Split('\t');

                    if (!headerRead)
                    {
                        foreach (var col in values)
                            dt.Columns.Add(col.Trim());

                        headerRead = true;
                    }
                    else
                    {
                        dt.Rows.Add(values);
                    }
                }
            }

            // ✅ Validate Required Column
            foreach (DataColumn dr in dt.Columns)
            {
                if (dr.ColumnName == "Remarks_Name")
                {
                    dataValid = 1;
                    break;
                }
            }

            if (dataValid != 1)
                return BadRequest("Fields mismatch in Excel file.");

            var result = await _serviceManager.AllocationService.UploadHulRemarks(dt);
            return result;
        }
        catch (Exception)
        {
            throw;
        }

    }
    [HttpPost("ManageHulRemarks")]
    public async Task<object> ManageHulRemarks([FromBody] GetRemarksCommand command)
    {
        try
        {
            var result = await _serviceManager.AllocationService.ManageHulRemarks(command);
            return result;
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
    [HttpPost("HULPlanAllocation")]
    public async Task<object> HULPlanAllocation([FromBody] List<GetHulDataCommand> command)
    {
        try
        {
            var result = await _serviceManager.AllocationService.HULPlanAllocation(command);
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

    [HttpPost("GetHULUserAllocation")]
    public async Task<object> GetHULUserAllocation([FromBody] GetHulUserDataCommand command)
    {
        try
        {
            var result = await _serviceManager.AllocationService.GetHULUserAllocation(command);
            return result;
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    //Get hul data prints for DAT
    [HttpPost("HULLotNoData")]
    public async Task<object> GetHULLotNoData([FromBody] GetLotNoChange command)
    {
        try
        {
            var result = await _serviceManager.AllocationService.GetHULLotNoData(command);
            return result;
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
    [AllowAnonymous]
    [HttpPost("ManageScreenCols")]
    public async Task<object> GetManageScreenCols([FromBody] GetScreendata command)
    {
        try
        {
            var result = await _serviceManager.AllocationService.GetManageScreenCols(command);
            return result;
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
    [AllowAnonymous]
    [HttpPost("UpdateScreenCols")]
    public async Task<object> GetInsertScreenCols([FromBody] GetScreendata command)
    {
        try
        {
            var result = await _serviceManager.AllocationService.GetInsertScreenCols(command);
            return result;
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
}
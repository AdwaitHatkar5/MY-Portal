using CIMT.Portal.Application.Common.Commands.Master;
using CIMT.Portal.Application.Services.Implementation;
using CIMT.Portal.Application.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ExcelDataReader;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Text;

namespace CIMT.Portal.API.Controllers;

[Authorize]
public class MasterController(IServiceManager serviceManager,
    IServiceProvider serviceProvider) : BaseApiController(serviceProvider)
{
    private readonly IServiceManager _serviceManager = serviceManager;

    [HttpGet("artworks")]
    public Task<IActionResult> GetArtworkDetails([FromQuery] ArtworkCommand command)
        => ValidateAndExecuteAsync(command, _serviceManager.MasterService.GetArtworkDetailsAsync);

    [HttpGet("post-recca-remarks")]
    public Task<IActionResult> PostReccaRemarks([FromQuery] PostReccaRemarkCommand command)
        => ValidateAndExecuteAsync(command, _serviceManager.MasterService.GetPostReccaRemarksAsync);

    [HttpGet("user-projects")]
    public Task<IActionResult> UserProjects()
        => ValidateAndExecuteAsync(() => _serviceManager.MasterService.GetUserProjectsAsync());

    [HttpGet("DevMode-Logs")]
    public Task<IActionResult> DevLogs([FromQuery] DevModeCommand command)
        => ValidateAndExecuteAsync(command, _serviceManager.MasterService.GetDevModeAsync);


    [HttpPost("UploadProjectExcel")]
    public async Task<IActionResult> UploadProjectExcel(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest("File not uploaded");

        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

        DataTable dt = new DataTable();

        using (var stream = file.OpenReadStream())
        {
            using (var reader = ExcelReaderFactory.CreateReader(stream))
            {
                var result = reader.AsDataSet(new ExcelDataSetConfiguration()
                {
                    ConfigureDataTable = _ => new ExcelDataTableConfiguration()
                    {
                        UseHeaderRow = true
                    }
                });

                dt = result.Tables[0];
            }
        }

        if (!dt.Columns.Contains("ProjectId"))
            return BadRequest("Excel format invalid");

        var resultData = await serviceManager.MasterService.UploadProjectExcel(dt);

        return Ok(resultData);
    }
    [HttpPost("ConfirmUpload")]
    public async Task<IActionResult> ConfirmUpload([FromQuery] int flag)
    {
        try
        {
            await _serviceManager.MasterService.ConfirmUpload(flag);

            if (flag == 3)
                return Ok("Captured Data is saved in database");

            if (flag == 1)
                return Ok("Captured Data is not saved in database");

            return Ok("Operation completed");
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
    [HttpPost("UploadHulPrints")]
    public async Task<IActionResult> UploadHulPrints(IFormFile file)
    {
        try
        {
            if (file == null || file.Length == 0)
                return BadRequest("File not uploaded.");

            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

            DataTable dt;

            using (var stream = file.OpenReadStream())
            using (var reader = ExcelReaderFactory.CreateReader(stream))
            {
                var result = reader.AsDataSet(new ExcelDataSetConfiguration
                {
                    ConfigureDataTable = _ => new ExcelDataTableConfiguration
                    {
                        UseHeaderRow = true
                    }
                });

                dt = result.Tables[0];
            }

            // Convert object columns to string
            foreach (DataColumn col in dt.Columns.Cast<DataColumn>().ToList())
            {
                if (col.DataType == typeof(object))
                {
                    string tempColName = col.ColumnName + "_temp";
                    DataColumn newCol = new DataColumn(tempColName, typeof(string));
                    dt.Columns.Add(newCol);

                    foreach (DataRow row in dt.Rows)
                        row[newCol] = row[col] != DBNull.Value ? row[col].ToString() : null;

                    int ordinal = col.Ordinal;
                    newCol.SetOrdinal(ordinal);
                    dt.Columns.Remove(col);
                    newCol.ColumnName = col.ColumnName;
                }
            }

            string[] stringColumns = { "Record ID", "IMEI", "Near By Location Record ID", "District Population" };

            foreach (string colName in stringColumns)
            {
                if (dt.Columns.Contains(colName))
                {
                    DataColumn col = dt.Columns[colName];

                    DataColumn newCol = new DataColumn(colName + "_temp", typeof(string));
                    dt.Columns.Add(newCol);

                    foreach (DataRow row in dt.Rows)
                    {
                        if (row[col] != DBNull.Value)
                        {
                            double dblValue;
                            if (double.TryParse(row[col].ToString(), out dblValue))
                                row[newCol] = dblValue.ToString("0");
                        }
                    }

                    int ordinal = col.Ordinal;
                    newCol.SetOrdinal(ordinal);
                    dt.Columns.Remove(col);
                    newCol.ColumnName = colName;
                }
            }

            if (!dt.Columns.Contains("Record ID"))
                return BadRequest("Fields mismatch in Excel file.");

            await _serviceManager.MasterService.UploadHulPrints(dt);

            return Ok("Captured Data is saved successfully!");
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    [HttpPost("HULConfirmUpload")]
    public async Task<IActionResult> HULConfirmUpload([FromQuery] int flag)
    {
        try
        {
            await _serviceManager.MasterService.HULConfirmUpload(flag);

            if (flag == 3)
                return Ok("Captured Data is saved in database");

            if (flag == 1)
                return Ok("Captured Data is not saved in database");

            return Ok("Operation completed");
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
}

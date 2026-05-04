using CIMT.Portal.Application.Common.Commands.Master;
using CIMT.Portal.Application.Services.Implementation;
using CIMT.Portal.Application.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ExcelDataReader;
using System.Data;
using System.Text;
using CIMT.Portal.Domain.Common;
using CsvHelper;
using CsvHelper.Configuration;
using System.Globalization;

namespace CIMT.Portal.API.Controllers;

[Authorize]
public class MasterController(IServiceManager serviceManager,
    IServiceProvider serviceProvider, IConfiguration configuration) : BaseApiController(serviceProvider)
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
            string ext = Path.GetExtension(file.FileName).ToLower();

            using (var stream = file.OpenReadStream())
            {
                if (ext == ".csv")
                {
                    using var reader = new StreamReader(stream);
                    using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
                    using var dr = new CsvDataReader(csv);
                    dt = new DataTable();
                    dt.Load(dr);
                }
                else if (ext == ".xls")
                {
                    using var reader = ExcelReaderFactory.CreateBinaryReader(stream);
                    dt = reader.AsDataSet(new ExcelDataSetConfiguration
                    {
                        ConfigureDataTable = _ => new ExcelDataTableConfiguration { UseHeaderRow = true }
                    }).Tables[0];
                }
                else if (ext == ".xlsx")
                {
                    using var reader = ExcelReaderFactory.CreateOpenXmlReader(stream);
                    dt = reader.AsDataSet(new ExcelDataSetConfiguration
                    {
                        ConfigureDataTable = _ => new ExcelDataTableConfiguration { UseHeaderRow = true }
                    }).Tables[0];
                }
                else
                {
                    return BadRequest("Only .xls, .xlsx or .csv files are supported.");
                }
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

            if (!dt.Columns.Contains("ProjectCode"))
                dt.Columns.Add("ProjectCode");

            // ✅ Step 3 — YEH NAYA CODE YAHAN DAALO (stringColumns ke baad, validation se pehle)
            string[] dateOnlyColumns = { "Date" };
            string[] dateTimeColumns = { "Time stamp(Image)", "Time stamp of submission" };

            foreach (string colName in dateOnlyColumns)
            {
                if (dt.Columns.Contains(colName))
                {
                    DataColumn newCol = new DataColumn(colName + "_temp", typeof(DateTime));
                    dt.Columns.Add(newCol);

                    foreach (DataRow row in dt.Rows)
                    {
                        if (row[colName] != DBNull.Value && !string.IsNullOrEmpty(row[colName].ToString()))
                        {
                            if (DateTime.TryParseExact(row[colName].ToString(), "dd-MM-yyyy",
                                CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsed))
                                row[newCol] = parsed;
                            else
                                row[newCol] = DBNull.Value;
                        }
                        else row[newCol] = DBNull.Value;
                    }

                    int ordinal = dt.Columns[colName].Ordinal;
                    newCol.SetOrdinal(ordinal);
                    dt.Columns.Remove(colName);
                    newCol.ColumnName = colName;
                }
            }

            foreach (string colName in dateTimeColumns)
            {
                if (dt.Columns.Contains(colName))
                {
                    DataColumn newCol = new DataColumn(colName + "_temp", typeof(DateTime));
                    dt.Columns.Add(newCol);

                    foreach (DataRow row in dt.Rows)
                    {
                        if (row[colName] != DBNull.Value && !string.IsNullOrEmpty(row[colName].ToString()))
                        {
                            if (DateTime.TryParseExact(row[colName].ToString(),
                                new[] { "dd-MM-yyyy HH:mm", "dd-MM-yyyy HH:mm:ss" },
                                CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsed))
                                row[newCol] = parsed;
                            else
                                row[newCol] = DBNull.Value;
                        }
                        else row[newCol] = DBNull.Value;
                    }

                    int ordinal = dt.Columns[colName].Ordinal;
                    newCol.SetOrdinal(ordinal);
                    dt.Columns.Remove(colName);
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
    [HttpPost("UploadHulSuccessPlan")]
    public async Task<IActionResult> UploadHulSuccessPlan(List<IFormFile> files)
    {
        try
        {

            if (files == null || files.Count == 0)
                return BadRequest("No files uploaded.");

            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

            foreach (var file in files)
            {
                if (file == null || file.Length == 0)
                    continue;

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

                // 🔁 Object → String Conversion (UNCHANGED)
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

                // 🔁 Numeric Cleanup (UNCHANGED)
                string[] stringColumns = {
                            "Planned",
                            "GIS Code",
                            "Advertisement Type",
                            "Planned Area",
                            "Brand Name",
                            "SubBrand Name"
                        };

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
                                else
                                    row[newCol] = row[col].ToString();
                            }
                        }

                        int ordinal = col.Ordinal;
                        newCol.SetOrdinal(ordinal);
                        dt.Columns.Remove(col);
                        newCol.ColumnName = colName;
                    }
                }

                // ❗ Validation
                if (!dt.Columns.Contains("State Code"))
                    return BadRequest($"Fields mismatch in file: {file.FileName}");

                // 🚀 Service Call (per file)
                await _serviceManager.MasterService.UploadHulPlan(dt);
            }

            return Ok("All files uploaded successfully!");
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    [HttpPost("SummaryDataShow")]
    public async Task<object> SummaryDataShow([FromQuery] int flag)
    {
        try
        {
            var result = await _serviceManager.MasterService.SummaryDataShow(flag);
            return result;
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
    // This is used to dump all the success plan data in a zip file containing Excel files for each state. The Excel files are generated on the fly and contain the data in tabular format.
    [HttpPost("HULSuccessPlan_Dump")]
    public async Task<object> HULSuccessPlan_Dump()
    {
        try
        {
            var fileBytes = await _serviceManager.MasterService.HULSuccessPlan_Dump();
            var fileName = $"HUL_SuccessPlan_{DateTime.Now:ddMMMyyyy_HHmmss}.zip";
            return File(fileBytes, "application/zip", fileName);
        }
        catch (Exception)
        {
            throw;
        }

    }
    [HttpPost("HULPrints_Dump")]
    public async Task<object> HULPrints_Dump()
    {
        try
        {
            var fileBytes = await _serviceManager.MasterService.HULPrints_Dump();
            var fileName = $"HUL_Prints_{DateTime.Now:ddMMMyyyy_HHmmss}.zip";
            return File(fileBytes, "application/zip", fileName);
        }
        catch (Exception)
        {
            throw;
        }

    }

    //This is dynamic export based on the filters applied by user in frontend. The Excel file is generated on the fly and contains the data in tabular format.
    [HttpPost("HULSuccessPlan_Export")]
    public async Task<object> HULSuccessPlan_Export(GetHulExportDataCommand command)
    {
        try
        {
            var fileBytes = await _serviceManager.MasterService.HULSuccessPlan_Export(command);
            var fileName = $"HUL_SuccessPlan_{DateTime.Now:ddMMMyyyy_HHmmss}.zip";
            return File(fileBytes, "application/zip", fileName);
        }
        catch (Exception)
        {
            throw;
        }

    }

    [HttpPost("UploadArtwork")]
    public async Task<IActionResult> UploadArtwork(IFormFile file)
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

            // string[] stringColumns = { "ID", "Artwork", "Size_H", "Size_W", "Sq_Ft", "Language", "File" };
            string[] stringColumns = { "Artwork" };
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
                            else
                                row[newCol] = row[col].ToString();
                        }
                    }

                    int ordinal = col.Ordinal;
                    newCol.SetOrdinal(ordinal);
                    dt.Columns.Remove(col);
                    newCol.ColumnName = colName;
                }
            }

            if (!dt.Columns.Contains("Artwork"))
                return BadRequest("Fields mismatch in Excel file.");

            await _serviceManager.MasterService.UploadArtwork(dt);

            return Ok("Captured Data is saved successfully!");
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    private readonly string? _imageStoragePath = configuration["ImageConfig:ArtworkPath"];
    [HttpPost("uploadArtworkImages")]
    [RequestSizeLimit(104857600)] // 100 MB (adjust as needed)
    public async Task<IActionResult> UploadFiles(List<IFormFile> files)
    {
        if (files == null || files.Count == 0)
            return BadRequest("No files uploaded");

        var uploadPath = _imageStoragePath;

        if (!Directory.Exists(uploadPath))
            Directory.CreateDirectory(uploadPath);

        var uploadedFiles = new List<string>();

        foreach (var file in files)
        {
            if (file.Length > 0)
            {
                var originalName = Path.GetFileNameWithoutExtension(file.FileName);
                var extension = Path.GetExtension(file.FileName)?.Trim().ToLowerInvariant();
                var fileName = originalName + extension;
                var filePath = Path.Combine(uploadPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                uploadedFiles.Add(fileName);
            }
        }

        return Ok(new
        {
            Message = "Files uploaded successfully",
            Files = uploadedFiles
        });
    }
    [HttpPost("GetDropdown")]
    public async Task<IActionResult> GetDropdown([FromBody] DropdownRequest request)
    {
        try
        {
            if (request == null || string.IsNullOrEmpty(request.Type))
            {
                return BadRequest("Type is required");
            }

            var result = await _serviceManager.MasterService.GetDropdownData(request.Type);

            return Ok(result);
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
    [HttpPost("UploadCimtRemarks")]
    public async Task<object> UploadCimtRemarks(IFormFile file)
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

            var result = await _serviceManager.CimtPrintsService.UploadCimtRemarks(dt);
            return result;
        }
        catch (Exception)
        {
            throw;
        }
    }
    [HttpPost("ManageCimtRemarks")]
    public async Task<object> ManageCimtRemarks([FromBody] GetCimtRemarksCommand command)
    {
        try
        {
            var result = await _serviceManager.CimtPrintsService.ManageCimtRemarks(command);
            return result;
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
    [HttpPost("ManageCimtArtworks")]
    public async Task<object> CimtManageArtwork([FromBody] ArtworkManageCommand command)
    {
        try
        {
            var result = await _serviceManager.MasterService.CimtManageArtwork(command);
            return result;
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
    [HttpPost("CimtArtwork_Export")]
    public async Task<object> CimtArtwork_Export(ArtworkManageCommand command)
    {
        try
        {
            var fileBytes = await _serviceManager.MasterService.CimtArtwork_Export(command);
            var fileName = $"Artworks_File_{DateTime.Now:ddMMMyyyy_HHmmss}.zip";
            return File(fileBytes, "application/zip", fileName);
        }
        catch (Exception)
        {
            throw;
        }

    }
    [HttpPost("CimtProject_Export")]
    public async Task<object> CimtProject_Export(CimtPrintsExport command)
    {
        try
        {
            var fileBytes = await _serviceManager.MasterService.CimtProject_Export(command);
            var fileName = $"MergeProject_File_{DateTime.Now:ddMMMyyyy_HHmmss}.zip";
            return File(fileBytes, "application/zip", fileName);
        }
        catch (Exception)
        {
            throw;
        }

    }
}

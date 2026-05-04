using CIMT.Portal.Application.Common.Commands.Master;
using CIMT.Portal.Application.Common.DTO.Master;
using CIMT.Portal.Application.Common.Interfaces;
using CIMT.Portal.Application.Common.Utility;
using CIMT.Portal.Infrastructure.DataAccess;
using Dapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CIMT.Portal.Domain.Common;
using ClosedXML.Excel;
using System.IO.Compression;

namespace CIMT.Portal.Infrastructure.Repositories;

public class MasterRepository(ISqlDataAccess _db) : IMasterRepository
{
    public async Task<IEnumerable<ArtworkDTO>> GetArtworkDetailsAsync(ArtworkCommand command)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@UId", UserContextAccessor.UId);
        parameters.Add("@UserId", UserContextAccessor.UserId);
        parameters.Add("@ArtworkId", command.ArtworkId);

        var result = await _db
            .QueryAsync<ArtworkDTO>(StoredProcedures.MasterRepo.stp_ExecutionArtworkDetails, parameters);

        return result;
    }

    public async Task<IEnumerable<PostReccaRemarkDTO>> GetPostReccaRemarkAsync(PostReccaRemarkCommand command)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@ProjectId", command.ProjectId);
        parameters.Add("@flag", "PostReccaRemarks");

        var result = await _db
            .QueryAsync<PostReccaRemarkDTO>(StoredProcedures.MasterRepo.stp_MasterMobile_API, parameters);

        return result;
    }

    public async Task<IEnumerable<UserProjectDTO>> GetUserProjectsAsync()
    {
        var parameters = new DynamicParameters();
        parameters.Add("@UserId", UserContextAccessor.UserId);

        var result = await _db
            .QueryAsync<UserProjectDTO>(StoredProcedures.MasterRepo.stp_GetUserProjects, parameters);

        return result;
    }

    public async Task<IEnumerable<DevModeDTO>> GetDevModeAsync(DevModeCommand command)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@Flag", "2");
        parameters.Add("@UID", command.UID);
        parameters.Add("@FetchDate", command.FetchDate);

        var result = await _db
            .QueryAsync<DevModeDTO>(StoredProcedures.MasterRepo.stp_DevLogs, parameters);

        return result;
    }
    public async Task<string> UploadProjectExcel(DataTable dt)
    {
        var param = new DynamicParameters();
        param.Add("@Flag", "RMVHULPR"); //Removed the previous temp data which was not cleared.
        await _db.QueryAsync<object>(StoredProcedures.MasterRepo.stp_ProjectDataUpload, param);

        foreach (DataRow row in dt.Rows)
        {
            var parameters = new DynamicParameters();

            parameters.Add("@ProjectId", row["ProjectId"]?.ToString());
            parameters.Add("@ProjectName", row["ProjectName"]?.ToString());
            parameters.Add("@stateCode", row["stateCode"]?.ToString());
            parameters.Add("@stateName", row["stateName"]?.ToString());
            parameters.Add("@DistrictCode", row["DistrictCode"]?.ToString());
            parameters.Add("@DistrictName", row["DistrictName"]?.ToString());
            parameters.Add("@CddCode", row["TehsilCode"]?.ToString());
            parameters.Add("@Tehsil", row["TehsilName"]?.ToString());
            parameters.Add("@VillageCode", row["VillageCode"]?.ToString());
            parameters.Add("@VillageName", row["VillageName"]?.ToString());
            parameters.Add("@artworkId", row["artworkId"]?.ToString());
            parameters.Add("@NoOfPrints", row["NoOfPrints"]?.ToString());
            parameters.Add("@PlanType", row["PlanType"]?.ToString());

            DateTime startDate;
            if (DateTime.TryParse(row["PlanStartDate"]?.ToString(), out startDate))
                parameters.Add("@StartDate", startDate);
            else
                parameters.Add("@StartDate", null);

            DateTime endDate;
            if (DateTime.TryParse(row["PlanEndDate"]?.ToString(), out endDate))
                parameters.Add("@EndDate", endDate);
            else
                parameters.Add("@EndDate", null);

            parameters.Add("@AgencyId", row["AgencyId"]?.ToString());
            parameters.Add("@Latitude", row["Latitude"]?.ToString());
            parameters.Add("@Longitude", row["Longitude"]?.ToString());
            parameters.Add("@AdditionalInfo", row["AdditionalInfo"]?.ToString());

            parameters.Add("@Flag", "2");

            var result = await _db
            .QueryAsync<object>(StoredProcedures.MasterRepo.stp_ProjectDataUpload, parameters);
        }

        return "Data ready for summary Successfully";
    }
    public async Task<object> UploadHulPlan(DataTable dt)
    {

        var param = new DynamicParameters();
        param.Add("@Flag", "RMVHULPL"); //Removed the previous temp data which was not cleared.
        await _db.QueryAsync<object>(StoredProcedures.MasterRepo.stp_ProjectDataUpload, param);

        foreach (DataRow row in dt.Rows)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Planned", row["Planned"]?.ToString());
            parameters.Add("@GISCode", row["GIS Code"]?.ToString());
            parameters.Add("@AdvertisementType", row["Advertisement Type"]?.ToString());
            parameters.Add("@PlannedArea", row["Planned Area"]?.ToString());
            parameters.Add("@BrandName", row["Brand Name"]?.ToString());
            parameters.Add("@SubBrandName", row["SubBrand Name"]?.ToString());
            parameters.Add("@Name", row["Name"]?.ToString());
            parameters.Add("@NoOfWP", row["No.Of WP"]?.ToString());
            //parameters.Add("@NoOfPrints", row["No of Prints"]?.ToString());
            parameters.Add("@PlanDate", row["Plan Date"]?.ToString());
            parameters.Add("@IMEI", row["IMEI"]?.ToString());
            parameters.Add("@DONumber", row["DO Number"]?.ToString());
            parameters.Add("@PlanType", row["Plan Type"]?.ToString());
            parameters.Add("@EndDate", row["End Date"]?.ToString());
            parameters.Add("@HULPerson", row["HUL Person"]?.ToString());
            parameters.Add("@Status", row["Status"]?.ToString());
            parameters.Add("@StateName", row["State Name"]?.ToString());
            parameters.Add("@StateCode", row["State Code"]?.ToString());
            parameters.Add("@DistrictName", row["District Name"]?.ToString());
            parameters.Add("@DistrictCode", row["District Code"]?.ToString());
            parameters.Add("@Tehsil", row["Tehsil Name"]?.ToString());
            parameters.Add("@TehsilCode", row["Tehsil Code"]?.ToString());
            parameters.Add("@VillageName", row["Village Name"]?.ToString());
            parameters.Add("@VillageCode", row["Village Code"]?.ToString());
            parameters.Add("@VillagePopulation", row["Village Population"]?.ToString());
            parameters.Add("@UserID", UserContextAccessor.UserId);
            parameters.Add("@Flag", "HULTEMP");
            var result = await _db.QueryAsync<object>(StoredProcedures.MasterRepo.stp_ProjectDataUpload, parameters);
        }
        var obj = "Data is not inserted properly";
        return obj;

    }
    public async Task<object> UploadArtwork(DataTable dt)
    {
        var result = new object();
        foreach (DataRow row in dt.Rows)
        {
            if (string.IsNullOrEmpty(row["ID"]?.ToString()))
            {
                break;
            }
            else
            {
                var parameters = new DynamicParameters();
                parameters.Add("@ID", row["ID"]?.ToString());
                parameters.Add("@Artwork", row["Artwork"]?.ToString());
                parameters.Add("@Size_H", row["Size_H"]?.ToString());
                parameters.Add("@Size_W", row["Size_W"]?.ToString());
                parameters.Add("@Sq_Ft", row["Sq_Ft"]?.ToString());
                parameters.Add("@Language", row["Language"]?.ToString());
                Console.WriteLine(row["Language"]?.ToString());
                parameters.Add("@Url", row["File"]?.ToString());
                parameters.Add("@Flag", "1");
                result = await _db.QueryAsync<object>(StoredProcedures.MasterRepo.stp_ArtworkDataUpload, parameters);
            }
        }
        return result;
    }
    #region Artwork-Manage
    //Function to add new Artwork
    public async Task<object> CimtManageArtwork(ArtworkManageCommand command)
    {
        try
        {
            var result = new object();

            var parameters = new DynamicParameters();
            parameters.Add("@Flag", command.Flag?.ToString());
            parameters.Add("@Artworkid", command.Artworkid?.ToString());
            parameters.Add("@Projectid", command.Projectid?.ToString());
            parameters.Add("@ArtworkName", command.ArtworkName?.ToString());
            parameters.Add("@SizeH", command.SizeH?.ToString());
            parameters.Add("@SizeW", command.SizeW?.ToString());
            parameters.Add("@SqFt", command.SqFt?.ToString());
            parameters.Add("@Language", command.Language?.ToString());
            parameters.Add("@Imagefile", command.Imagefile?.ToString());
            parameters.Add("@user", UserContextAccessor.UserId);
            result = await _db.QueryAsync<object>(StoredProcedures.MasterRepo.stp_Manage_Artwork, parameters);
            return result;
        }
        catch (Exception ex)
        {
            //Console.WriteLine(ex);
            return ex.ToString();
        }
    }
    public async Task<byte[]> CimtArtwork_Export(ArtworkManageCommand command)
    {
        try
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Flag", command.Flag?.ToString());
            parameters.Add("@user", UserContextAccessor.UserId);
            var result = await _db.QueryAsync<object>(StoredProcedures.MasterRepo.stp_Manage_Artwork, parameters);
            DataTable dt = ConvertToDataTable(result);
            return ConvertDataTableToZip_Dump(dt);
        }
        catch (Exception ex)
        {
            throw;
        }
    }
    public async Task<byte[]> CimtProject_Export(CimtPrintsExport command)
    {
        try
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Flag", "2");
            parameters.Add("@ProjectCode", command.ProjectCode?.ToString());
            parameters.Add("@user", UserContextAccessor.UserId);
            var result = await _db.QueryAsync<object>(StoredProcedures.MasterRepo.stp_AuditDump, parameters);
            DataTable dt = ConvertToDataTable(result);
            return ConvertDataTableToZip_Dump(dt);
        }
        catch (Exception ex)
        {
            throw;
        }
    }
    #endregion
    public async Task ConfirmUpload(int flag)
    {
        var parameters = new DynamicParameters();

        if (flag == 1)
        {
            parameters.Add("@Flag", "1");
            await _db.QueryAsync<object>(StoredProcedures.MasterRepo.stp_ProjectDataUpload, parameters);
        }
        else if (flag == 2)
        {
            await _db.QueryAsync<object>(StoredProcedures.MasterRepo.Insert_HUL_Prints, parameters);
        }
        else if (flag == 3)
        {
            parameters.Add("@Flag", "3");
            await _db.QueryAsync<object>(StoredProcedures.MasterRepo.stp_ProjectDataUpload, parameters);
        }
        else if (flag == 4)
        {
            parameters.Add("@Flag", "HULPLAN");
            await _db.QueryAsync<object>(StoredProcedures.MasterRepo.stp_ProjectDataUpload, parameters);
        }
        else if (flag == 5)
        {
            parameters.Add("@Flag", "RMVHULPR");
            await _db.QueryAsync<object>(StoredProcedures.MasterRepo.stp_ProjectDataUpload, parameters);
        }
        else if (flag == 6)
        {
            parameters.Add("@Flag", "RMVHULPL");
            await _db.QueryAsync<object>(StoredProcedures.MasterRepo.stp_ProjectDataUpload, parameters);
        }

    }
    public async Task UploadHulPrints(DataTable dt)
    {
        var parameters = new DynamicParameters();

        parameters.Add("@PrintsData", dt.AsTableValuedParameter("dbo.HUL_PrintsType"));

        var result = await _db.QueryAsync<object>(StoredProcedures.MasterRepo.Insert_HUL_Prints_Temp, parameters);

    }

    public async Task<object> SummaryDataShow(int flag)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@Flag", flag);

        var result = await _db.QueryAsync<object>(StoredProcedures.MasterRepo.stp_Summary_Details, parameters);
        return result;
    }

    public async Task<byte[]> HULSuccessPlan_Dump()
    {
        var parameters = new DynamicParameters();
        parameters.Add("@Flag", "HULPLAN");

        var result = await _db.QueryAsync<object>(StoredProcedures.MasterRepo.stp_AuditDump_HUL, parameters);
        DataTable dt = ConvertToDataTable(result);
        return ConvertDataTableToZip(dt);
    }
    public async Task<byte[]> HULSuccessPlan_Export(GetHulExportDataCommand command)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@VendorCode", command.VendorCode);
        parameters.Add("@DistrictCode", command.DistrictCode);
        parameters.Add("@TehsilCode", command.TehsilCode);
        parameters.Add("@StateCode", command.StateCode);
        parameters.Add("@DONumber", command.DONumber);
        parameters.Add("@Flag", "HULPLANDUMP");

        var result = await _db.QueryAsync<object>(StoredProcedures.MasterRepo.stp_AuditDump_HUL, parameters);
        DataTable dt = ConvertToDataTable(result);
        return ConvertDataTableToZip(dt);
    }
    private DataTable ConvertToDataTable(IEnumerable<dynamic> data)
    {
        var dt = new DataTable();
        var list = data.ToList();

        if (!list.Any()) return dt;

        // Add columns from first row
        foreach (var key in ((IDictionary<string, object>)list[0]).Keys)
            dt.Columns.Add(key);

        // Add rows
        foreach (var item in list)
        {
            var row = dt.NewRow();
            foreach (var kvp in (IDictionary<string, object>)item)
                row[kvp.Key] = kvp.Value ?? DBNull.Value;
            dt.Rows.Add(row);
        }
        return dt;
    }
    private byte[] ConvertDataTableToZip(DataTable dt)
    {
        const int rowsPerFile = 900;
        int totalRows = dt.Rows.Count;
        int totalFiles = (int)Math.Ceiling((double)totalRows / rowsPerFile);

        using var zipStream = new MemoryStream();
        using (var archive = new ZipArchive(zipStream, ZipArchiveMode.Create, true))
        {
            for (int fileIndex = 0; fileIndex < totalFiles; fileIndex++)
            {
                int startRow = fileIndex * rowsPerFile;
                int endRow = Math.Min(startRow + rowsPerFile, totalRows);

                // ✅ Get chunk of 900 rows
                DataTable chunk = GetDataTableChunk(dt, startRow, endRow);

                // ✅ Convert chunk to Excel bytes
                byte[] excelBytes = ConvertChunkToExcel(chunk);

                // ✅ Add Excel file to ZIP
                var fileName = $"HUL_SuccessPlan_Part_" +
                               $"Rows{startRow + 1}to{endRow}_{DateTime.Now:ddMMMyyyy_HHmmss}_{fileIndex + 1}" + ".xlsx";

                var zipEntry = archive.CreateEntry(fileName, CompressionLevel.Fastest);
                using var entryStream = zipEntry.Open();
                entryStream.Write(excelBytes, 0, excelBytes.Length);
            }
        }

        return zipStream.ToArray();
    }

    private DataTable GetDataTableChunk(DataTable dt, int startRow, int endRow)
    {
        DataTable chunk = dt.Clone(); // ✅ Clone structure/columns

        for (int i = startRow; i < endRow; i++)
            chunk.ImportRow(dt.Rows[i]);

        return chunk;
    }

    private byte[] ConvertChunkToExcel(DataTable dt)
    {
        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add($"Sheet1");

        // ✅ Add Headers
        for (int col = 0; col < dt.Columns.Count; col++)
        {
            var cell = worksheet.Cell(1, col + 1);
            cell.Value = dt.Columns[col].ColumnName;
            cell.Style.Font.Bold = false;
            cell.Style.Fill.BackgroundColor = XLColor.White;
            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
        }

        // ✅ Add Rows
        for (int row = 0; row < dt.Rows.Count; row++)
        {
            for (int col = 0; col < dt.Columns.Count; col++)
            {
                var cell = worksheet.Cell(row + 2, col + 1);
                var colName = dt.Columns[col].ColumnName;
                var rawValue = dt.Rows[row][col];

                if (rawValue == DBNull.Value || rawValue == null)
                {
                    cell.Value = "";
                    continue;
                }

                switch (colName)
                {
                    // ✅ Force TEXT — leading zeros/dashes preserved
                    case "PlanDate":
                    case "EndDate":
                        cell.Value = rawValue.ToString();
                        cell.Style.NumberFormat.Format = "@";
                        break;

                    // ✅ Force NUMBER
                    case "PlannedArea":
                        if (double.TryParse(rawValue.ToString(), out double num))
                            cell.Value = num;
                        else
                            cell.Value = rawValue.ToString();
                        break;

                    default:
                        cell.Value = rawValue.ToString();
                        break;
                }
            }
        }

        // ✅ Add summary row at bottom
        //int summaryRow = dt.Rows.Count + 2;
        //worksheet.Cell(summaryRow, 1).Value = $"Total Records: {dt.Rows.Count}";
        //worksheet.Cell(summaryRow, 1).Style.Font.Bold = true;

        worksheet.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    public async Task<IEnumerable<object>> GetDropdownData(string type)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@Type", type);

        var result = await _db.QueryAsync<object>(StoredProcedures.MasterRepo.stp_GetDropdownData, parameters);

        return result;
    }
    #region HUL-Prints-dump
    public async Task<byte[]> HULPrints_Dump()
    {
        var parameters = new DynamicParameters();
        parameters.Add("@Flag", "2");

        var result = await _db.QueryAsync<object>(StoredProcedures.MasterRepo.stp_AuditDump_HUL, parameters);
        DataTable dt = ConvertToDataTable(result);
        return ConvertDataTableToZip_Dump(dt);
    }
    private byte[] ConvertDataTableToZip_Dump(DataTable dt)
    {
        int totalRows = dt.Rows.Count;

        using var zipStream = new MemoryStream();
        using (var archive = new ZipArchive(zipStream, ZipArchiveMode.Create, true))
        {
            // ✅ Convert chunk to Excel bytes
            byte[] excelBytes = ConvertChunkToExcel(dt);

            // ✅ Add Excel file to ZIP
            var fileName = $"HUL_SuccessPlan_Part_" + $"Rows_{DateTime.Now:ddMMMyyyy_HHmmss}" + ".xlsx";

            var zipEntry = archive.CreateEntry(fileName, CompressionLevel.Fastest);
            using var entryStream = zipEntry.Open();
            entryStream.Write(excelBytes, 0, excelBytes.Length);
        }

        return zipStream.ToArray();
    }
    #endregion

}

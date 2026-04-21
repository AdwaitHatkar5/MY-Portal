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
using DocumentFormat.OpenXml.Office2010.CustomUI;

namespace CIMT.Portal.Infrastructure.Repositories;

public class CimtPrintsRepository(ISqlDataAccess _db) : ICimtPrintsRepository
{
    #region CIMT-REMARKS
    public async Task<object> UploadCimtRemarks(DataTable dt)
    {
        try
        {
            var result = new object();
            foreach (DataRow row in dt.Rows)
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Remarks", row["Remarks_Name"]?.ToString());
                parameters.Add("@Type", row["RemarkType"]?.ToString());
                parameters.Add("@ProjectCode", row["ProjectCode"]?.ToString());
                parameters.Add("@loginID", UserContextAccessor.UserId);
                parameters.Add("@Flag", "11");//Upload new Remarks
                result = await _db.QueryAsync<object>(StoredProcedures.MasterRepo.stp_AuditRemarks, parameters);
            }
            return result;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            return null;
        }
    }
    public async Task<object> ManageCimtRemarks(GetCimtRemarksCommand command)
    {
        try
        {
            var parameters = new DynamicParameters();
            parameters.Add("@ProjectCode", command.ProjectCode ?? (object)DBNull.Value);
            parameters.Add("@Remarks", command.Remarks ?? (object)DBNull.Value);
            parameters.Add("@Type", command.Type ?? (object)DBNull.Value);
            parameters.Add("@ID", command.RemarkID ?? (object)DBNull.Value);
            parameters.Add("@MSG", string.Empty);
            string check = command.Flag.ToString() switch
            {
                "Projects" => "2",
                "ShowEach" => "3",
                "ShowAll" => "4",
                "Types" => "5",
                "Create" => "6",
                "Getdata" => "7",
                "Update" => "8",
                "InActive" => "10",
                "Active" => "11"
            };
            parameters.Add("@Flag", check);
            parameters.Add("@LoginID", UserContextAccessor.UserId);
            Console.Write(parameters);
            var result = await _db.QueryAsync<object>(StoredProcedures.MasterRepo.stp_AuditRemarks, parameters);
            return result;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            return ex;
        }
    }
    #endregion

}
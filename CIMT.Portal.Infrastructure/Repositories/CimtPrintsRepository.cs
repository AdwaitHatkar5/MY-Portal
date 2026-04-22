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
using System.Reflection.Metadata;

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
                "Active" => "12"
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
    #region CIMT-AUDIT-APVL 
    public async Task<object> CimtPrintsApproval(CimtPrintsCommandApproval command)
    {
        try
        {
            var result = new object();

            var parameters = new DynamicParameters();
            parameters.Add("@ProjectCode", command.ProjectCode?.ToString());
            parameters.Add("@StateCode", command.StateCode?.ToString());
            parameters.Add("@DistrictCode", command.DistrictCode?.ToString());
            parameters.Add("@CddCode", command.CddCode?.ToString());
            parameters.Add("@PlanCode", command.PlanCode?.ToString());
            string? check = command.Flag.ToString() switch
            {
                "Projects" => "1",
                "AuditProjects" => "14",
                "States" => "2",
                "Plans" => "9",
                "District" => "3",
                "Tehsil" => "4",
                "ViewPrints" => "5",
                "DATRMKDONE" => "DATRMKDONE",
                "RMK3DONE" => "RMK3DONE",
                "RMK2DONE" => "RMK2DONE",
                "RMK1DONE" => "RMK1DONE",
                "RMKSHOW1" => "RMKSHOW1",
                "RMKSHOW2" => "RMKSHOW2",
                "RMKSHOW3" => "RMKSHOW3"

            };

            parameters.Add("@CANID", command.Canid?.ToString());
            parameters.Add("@Flag", check);
            parameters.Add("@Status", command.Status?.ToString()); //APPROVE,REJECT,RAW,PARTIAL
            parameters.Add("@USERID", UserContextAccessor.UserId);
            result = await _db.QueryAsync<object>(StoredProcedures.CIMTViewPrints.stp_AuditorDD_New, parameters);
            return result;
        }
        catch (Exception ex)
        {
            //Console.WriteLine(ex);
            return ex.ToString();
        }
    }
    public async Task<object> UpdateCimtPrintsApproval(List<CimtPrintsCommandApproval> command)
    {
        try
        {
            var result = new object();

            var parameters = new DynamicParameters();
            foreach (var item in command)
            {
                parameters.Add("@REMARK1", item.Remark1?.ToString());
                parameters.Add("@REMARK2", item.Remark2?.ToString());
                parameters.Add("@REMARK3", item.Remark3?.ToString());
                string? check = item.Flag.ToString() switch
                {
                    "REMARKSUPDATE" => "REMARKSUPDATE"
                };
                parameters.Add("@Flag", check?.ToString());
                parameters.Add("@CANID", item.Canid?.ToString());
                parameters.Add("@Status", item.Status?.ToString()); //APPROVE,REJECT,RAW,PARTIAL
                parameters.Add("@USERID", UserContextAccessor.UserId);
                result = await _db.QueryAsync<object>(StoredProcedures.CIMTViewPrints.stp_AuditorDD_New, parameters);
            }
            return result;
        }
        catch (Exception ex)
        {
            //Console.WriteLine(ex);
            return ex.ToString();
        }
    }
    #endregion
    #region CIMT-AUDIT-REJ
    public async Task<object> CimtPrintsRejected(CimtPrintsCommandRejected command)
    {
        try
        {
            var result = new object();

            var parameters = new DynamicParameters();
            parameters.Add("@ProjectCode", command.ProjectCode?.ToString());
            parameters.Add("@StateCode", command.StateCode?.ToString());
            parameters.Add("@DistrictCode", command.DistrictCode?.ToString());
            parameters.Add("@CddCode", command.CddCode?.ToString());
            parameters.Add("@PlanCode", command.PlanCode?.ToString());
            string? check = command.Flag switch
            {
                "Projects" => "1",
                "AuditProjects" => "14",
                "States" => "2",
                "District" => "3",
                "Tehsil" => "4",
                "Plans" => "9",
                "ViewPrints" => "5",
                "DATRMKDONE" => "DATRMKDONE",
                "RMK3DONE" => "RMK3DONE",
                "RMK2DONE" => "RMK2DONE",
                "RMK1DONE" => "RMK1DONE",
                "PEN4DONE" => "PEN4DONE",
                "RMKSHOW1" => "RMKSHOW1",
                "RMKSHOW2" => "RMKSHOW2",
                "RMKSHOW3" => "RMKSHOW3",
                "PENRMK" => "PENRMK"
            };
            parameters.Add("@CANID", command.Canid?.ToString());
            parameters.Add("@Flag", check?.ToString());
            parameters.Add("@USERID", UserContextAccessor.UserId);
            result = await _db.QueryAsync<object>(StoredProcedures.CIMTViewPrints.stp_AuditorRejectNew, parameters);
            return result;
        }
        catch (Exception ex)
        {
            //Console.WriteLine(ex);
            return ex.ToString();
        }
    }
    public async Task<object> UpdateCimtPrintsRejected(List<CimtPrintsCommandRejected> command)
    {
        try
        {
            var result = new object();

            var parameters = new DynamicParameters();
            foreach (var item in command)
            {
                parameters.Add("@REMARK1", item.Remark1?.ToString());
                parameters.Add("@REMARK2", item.Remark2?.ToString());
                parameters.Add("@REMARK3", item.Remark3?.ToString());
                string? check = item.Flag.ToString() ?? "" switch
                {
                    "REMARKSUPDATE" => "REMARKSUPDATE"
                };
                parameters.Add("@Flag", check?.ToString());
                parameters.Add("@CANID", item.Canid?.ToString());
                parameters.Add("@Status", item.Status?.ToString()); //APPROVE,REJECT,RAW,PARTIAL
                parameters.Add("@REJVCODE", item.RefVillageCode?.ToString());
                parameters.Add("@RefCanid", item.RefCanid?.ToString());
                parameters.Add("@PENRMK", item.PenRemark?.ToString());//@PENRMK
                parameters.Add("@USERID", UserContextAccessor.UserId);
                result = await _db.QueryAsync<object>(StoredProcedures.CIMTViewPrints.stp_AuditorRejectNew, parameters);
            }
            return result;
        }
        catch (Exception ex)
        {
            //Console.WriteLine(ex);
            return ex.ToString();
        }
    }
    #endregion
    #region AUDIT-PARTIAL
    public async Task<object> CimtPrintsPartial(CimtPrintsCommandPartial command)
    {
        try
        {
            var result = new object();

            var parameters = new DynamicParameters();
            parameters.Add("@ProjectCode", command.ProjectCode?.ToString());
            parameters.Add("@StateCode", command.StateCode?.ToString());
            parameters.Add("@DistrictCode", command.DistrictCode?.ToString());
            parameters.Add("@CddCode", command.CddCode?.ToString());
            parameters.Add("@PlanCode", command.PlanCode?.ToString());
            string? check = command.Flag.ToString() switch
            {
                "Projects" => "1",
                "AuditProjects" => "14",
                "States" => "2",
                "Plans" => "9",
                "District" => "3",
                "Tehsil" => "4",
                "ViewPrints" => "5",
                "DATRMKDONE" => "DATRMKDONE",
                "RMK3DONE" => "RMK3DONE",
                "RMK2DONE" => "RMK2DONE",
                "RMK1DONE" => "RMK1DONE",
                "RMKSHOW1" => "RMKSHOW1",
                "RMKSHOW2" => "RMKSHOW2",
                "RMKSHOW3" => "RMKSHOW3"

            };

            parameters.Add("@CANID", command.Canid?.ToString());
            parameters.Add("@Flag", check);
            parameters.Add("@Status", command.Status?.ToString()); //APPROVE,REJECT,RAW,PARTIAL
            parameters.Add("@USERID", UserContextAccessor.UserId);
            result = await _db.QueryAsync<object>(StoredProcedures.CIMTViewPrints.stp_AuditorPartialNew, parameters);
            return result;
        }
        catch (Exception ex)
        {
            //Console.WriteLine(ex);
            return ex.ToString();
        }
    }
    public async Task<object> UpdateCimtPrintsPartial(List<CimtPrintsCommandPartial> command)
    {
        try
        {
            var result = new object();

            var parameters = new DynamicParameters();
            foreach (var item in command)
            {
                parameters.Add("@REMARK1", item.Remark1?.ToString());
                parameters.Add("@REMARK2", item.Remark2?.ToString());
                parameters.Add("@REMARK3", item.Remark3?.ToString());
                string? check = item.Flag.ToString() switch
                {
                    "REMARKSUPDATE" => "REMARKSUPDATE"
                };
                parameters.Add("@Flag", check?.ToString());
                parameters.Add("@CANID", item.Canid?.ToString());
                parameters.Add("@Status", item.Status?.ToString()); //APPROVE,REJECT,RAW,PARTIAL
                parameters.Add("@USERID", UserContextAccessor.UserId);
                result = await _db.QueryAsync<object>(StoredProcedures.CIMTViewPrints.stp_AuditorPartialNew, parameters);
            }
            return result;
        }
        catch (Exception ex)
        {
            //Console.WriteLine(ex);
            return ex.ToString();
        }
    }
    #endregion
    #region AUDIT-HOLD
    public async Task<object> CimtPrintsHold(CimtPrintsCommandHold command)
    {
        try
        {
            var result = new object();

            var parameters = new DynamicParameters();
            parameters.Add("@ProjectCode", command.ProjectCode?.ToString());
            parameters.Add("@StateCode", command.StateCode?.ToString());
            parameters.Add("@DistrictCode", command.DistrictCode?.ToString());
            parameters.Add("@CddCode", command.CddCode?.ToString());
            parameters.Add("@PlanCode", command.PlanCode?.ToString());
            string? check = command.Flag.ToString() switch
            {
                "Projects" => "1",
                "AuditProjects" => "14",
                "States" => "2",
                "Plans" => "9",
                "District" => "3",
                "Tehsil" => "4",
                "ViewPrints" => "5",
                "DATRMKDONE" => "DATRMKDONE",
                "RMK3DONE" => "RMK3DONE",
                "RMK2DONE" => "RMK2DONE",
                "RMK1DONE" => "RMK1DONE",
                "RMKSHOW1" => "RMKSHOW1",
                "RMKSHOW2" => "RMKSHOW2",
                "RMKSHOW3" => "RMKSHOW3"

            };

            parameters.Add("@CANID", command.Canid?.ToString());
            parameters.Add("@Flag", check);
            parameters.Add("@Status", command.Status?.ToString()); //APPROVE,REJECT,RAW,PARTIAL
            parameters.Add("@USERID", UserContextAccessor.UserId);
            result = await _db.QueryAsync<object>(StoredProcedures.CIMTViewPrints.stp_AuditorCheckH, parameters);
            return result;
        }
        catch (Exception ex)
        {
            //Console.WriteLine(ex);
            return ex.ToString();
        }
    }
    public async Task<object> UpdateCimtPrintsHold(List<CimtPrintsCommandHold> command)
    {
        try
        {
            var result = new object();

            var parameters = new DynamicParameters();
            foreach (var item in command)
            {
                parameters.Add("@REMARK1", item.Remark1?.ToString());
                parameters.Add("@REMARK2", item.Remark2?.ToString());
                parameters.Add("@REMARK3", item.Remark3?.ToString());
                string? check = item.Flag.ToString() switch
                {
                    "REMARKSUPDATE" => "REMARKSUPDATE"
                };
                parameters.Add("@Flag", check?.ToString());
                parameters.Add("@CANID", item.Canid?.ToString());
                parameters.Add("@Status", item.Status?.ToString()); //APPROVE,REJECT,RAW,PARTIAL
                parameters.Add("@USERID", UserContextAccessor.UserId);
                result = await _db.QueryAsync<object>(StoredProcedures.CIMTViewPrints.stp_AuditorCheckH, parameters);
            }
            return result;
        }
        catch (Exception ex)
        {
            //Console.WriteLine(ex);
            return ex.ToString();
        }
    }
    #endregion
}
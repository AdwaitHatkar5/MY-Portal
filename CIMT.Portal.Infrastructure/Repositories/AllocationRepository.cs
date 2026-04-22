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
using System.Reflection.Metadata;

namespace CIMT.Portal.Infrastructure.Repositories;

public class AllocationRepository(ISqlDataAccess _db) : IAllocationRepository
{
    public async Task<IEnumerable<UserAllocationDTO>> UserAllocation(List<PlanAllocationCommand> command)
    {
        try
        {
            var result = new List<UserAllocationDTO>();
            foreach (var item in command)
            {
                var parameters = new DynamicParameters();
                parameters.Add("@PlanId", item.PlanID);
                parameters.Add("@AllocationType", item.AllocationType);
                parameters.Add("@UserType", item.UserType);
                parameters.Add("@UserId", item.UserId);
                parameters.Add("@Flag", item.Flag);
                parameters.Add("@Createby", UserContextAccessor.UserId);
                parameters.Add("@ProjectId", item.ProjectId);
                var data = await _db.QueryAsync<UserAllocationDTO>(StoredProcedures.AllocationRepo.stp_UserAllocation, parameters);

                result.AddRange(data);
            }
            return result;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            return null;
        }
    }
    // This function gets the data based on inputs of flags.
    public async Task<object> GetDataAllocation(GetDataAllocationCommand command)
    {
        try
        {
            var parameters = new DynamicParameters();
            parameters.Add("@ProjectId", command.ProjectId ?? (object)string.Empty);
            parameters.Add("@Flag", command.Flag ?? (object)DBNull.Value);
            parameters.Add("@ProjectName", command.ProjectName ?? (object)DBNull.Value);
            var result = await _db.QueryAsync<object>(StoredProcedures.AllocationRepo.stp_UserAllocation, parameters);
            Console.WriteLine(result);
            return result;
        }
        catch (Exception ex)
        {
            return ex;
        }
    }
    // This is Prints data for CIMT.
    public async Task<object> GetPrintsData(GetPrintsDataCommand command)
    {
        try
        {
            var parameters = new DynamicParameters();
            parameters.Add("@ProjectCode", command.ProjectId ?? (object)string.Empty);
            parameters.Add("@id", command.id ?? (object)DBNull.Value);
            parameters.Add("@PlanCode", command.PlanCode ?? (object)DBNull.Value);
            parameters.Add("@VillageCode", command.VillageCode ?? (object)DBNull.Value);
            parameters.Add("@Flag", command.Flag ?? (object)DBNull.Value);
            var result = await _db.QueryAsync<object>(StoredProcedures.AllocationRepo.stp_View_Prints_DAT, parameters);
            return result;
        }
        catch (Exception ex)
        {
            return ex;
        }
    }
    // This function is used to post the prints data for CIMT.
    public async Task<object> PostPrintsData(List<PostPrintsDataCommand> command)
    {
        try
        {
            var result = new object();
            foreach (var item in command)
            {
                var parameters = new DynamicParameters();
                parameters.Add("@ProjectCode", item.ProjectId ?? (object)string.Empty);
                parameters.Add("@id", item.id ?? (object)DBNull.Value);
                parameters.Add("@PlanCode", item.PlanCode ?? (object)DBNull.Value);
                parameters.Add("@VillageCode", item.VillageCode ?? (object)DBNull.Value);
                parameters.Add("@Flag", item.Flag ?? (object)DBNull.Value);
                parameters.Add("@Canid", item.Canid ?? (object)DBNull.Value);
                //parameters.Add("@REMARKVENDOR", item.RemarksNew ?? (object)DBNull.Value); 
                parameters.Add("@Status", item.Status ?? (object)DBNull.Value);
                parameters.Add("@Remark1", item.Remark1 ?? (object)DBNull.Value);
                parameters.Add("@Remark2", item.Remark2 ?? (object)DBNull.Value);
                parameters.Add("@Remark3", item.Remark3 ?? (object)DBNull.Value);
                result = await _db.QueryAsync<object>(StoredProcedures.AllocationRepo.stp_View_Prints_DAT, parameters);
            }
            return result;
        }
        catch (Exception ex)
        {
            return ex;
        }
    }
    /// <summary>
    /// This function gets the data based on inputs of flags for prints list data which is used for artwork, remarks and imei details.
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    
    public async Task<object> GetPrintsListData(GetPrintsDataCommand command)
    {
        try
        {
            var parameters = new DynamicParameters();
            if (command.Flag == "Artwork")
            {
                parameters.Add("@ProjectCode", command.ProjectId ?? (object)string.Empty);
                parameters.Add("@PlanCode", command.PlanCode ?? (object)DBNull.Value);
                var result = await _db.QueryAsync<object>(StoredProcedures.AllocationRepo.stp_Artwork_Load, parameters);
                return result;
            }
            else if (command.Flag == "Remarks")
            {

                parameters.Add("@ProjectCode", command.ProjectId ?? (object)string.Empty);
                var result = await _db.QueryAsync<object>(StoredProcedures.AllocationRepo.stp_GetRemarks, parameters);
                return result;
            }
            else if (command.Flag == "Imeino")
            {
                parameters.Add("@ProjectCode", command.ProjectId ?? (object)string.Empty);
                parameters.Add("@PlanCode", command.PlanCode ?? (object)DBNull.Value);
                parameters.Add("@VillageCode", command.VillageCode ?? (object)DBNull.Value);
                parameters.Add("@Flag", command.Flag ?? (object)DBNull.Value);
                var result = await _db.QueryAsync<object>(StoredProcedures.AllocationRepo.stp_View_Prints_DAT, parameters);
                return result;
            }
            else
            {
                return null;
            }

        }
        catch (Exception ex)
        {
            return ex;
        }
    }
    #region Prints Artwork
    // This function is used to update the artwork name in prints list data.
    public async Task<object> UpdatePrintsArtwork(List<GetArtworkCommand> command)
    {
        try
        {
            var result = new object();
            foreach (var item in command)
            {
                var parameters = new DynamicParameters();
                parameters.Add("@PlanCode", item.PlanCode ?? (object)string.Empty);
                parameters.Add("@ProjectName", item.ProjectCode ?? (object)DBNull.Value);
                parameters.Add("@villagecode", item.VillageCode ?? (object)DBNull.Value);
                parameters.Add("@PlanCode", item.PlanCode ?? (object)DBNull.Value);
                parameters.Add("@artworkname", item.artworkname ?? (object)DBNull.Value);
                parameters.Add("@id", item.id ?? (object)DBNull.Value);
                result = await _db.QueryAsync<object>(StoredProcedures.AllocationRepo.Stp_UpdateArtwork, parameters);
                Console.WriteLine(result);
            }
            return result;
        }
        catch (Exception ex)
        {
            return ex;
        }
    }
    #endregion
    ///**HUl Related Data functions are mentioned Below**///
    #region HUL-REMARKS
    public async Task<object> UploadHulRemarks(DataTable dt)
    {
        try
        {
            var result = new object();
            foreach (DataRow row in dt.Rows)
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Remarks", row["Remarks_Name"]?.ToString());
                parameters.Add("@Type", row["RemarkType"]?.ToString());
                parameters.Add("@ProjectCode", row["PageCode"]?.ToString());
                parameters.Add("@loginID", UserContextAccessor.UserId);
                parameters.Add("@Flag", "11");//Create new Remarks
                result = await _db.QueryAsync<object>(StoredProcedures.HULDataRepo.stp_HulRemarks, parameters);
            }
            return result;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            return null;
        }
    }
    public async Task<object> ManageHulRemarks(GetRemarksCommand command)
    {
        try
        {
            var parameters = new DynamicParameters();
            parameters.Add("@ProjectCode", command.PageCode ?? (object)string.Empty);
            parameters.Add("@Remarks", command.Remarks ?? (object)DBNull.Value);
            parameters.Add("@Type", command.Type ?? (object)DBNull.Value);
            parameters.Add("@ID", command.RemarkID ?? (object)DBNull.Value);
            parameters.Add("@MSG", string.Empty);
            parameters.Add("@Flag", command.Flag);//Update the Remarks
            parameters.Add("@LoginID", UserContextAccessor.UserId);
            var result = await _db.QueryAsync<object>(StoredProcedures.HULDataRepo.stp_HulRemarks, parameters);
            return result;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            return ex;
        }
    }
    #endregion
    /// <summary>
    /// This function gets the data based on inputs of flags.
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    #region HUL-PLAN-ALLOC
    public async Task<object> GetHULDataAllocation(GetHulDataCommand command)
    {
        try
        {
            var parameters = new DynamicParameters();
            parameters.Add("@ProjectCode", command.ProjectName ?? (object)DBNull.Value);
            parameters.Add("@PlanCode", command.PlanCode ?? (object)string.Empty);
            parameters.Add("@VillageCode", command.VillageCode ?? (object)DBNull.Value);
            parameters.Add("@Flag", command.Flag ?? (object)DBNull.Value);
            parameters.Add("@VendorCode", command.VendorCode ?? (object)DBNull.Value);
            parameters.Add("@DistrictCode", command.DistrictCode ?? (object)DBNull.Value);
            parameters.Add("@StateCode", command.StateCode ?? (object)DBNull.Value);
            parameters.Add("@TehsilCode", command.TehsilCode ?? (object)DBNull.Value);
            parameters.Add("@DONumber", command.DONumber ?? (object)DBNull.Value);
            parameters.Add("@IMEINumber", command.IMEINumber ?? (object)DBNull.Value);

            var result = await _db.QueryAsync<object>(StoredProcedures.AllocationRepo.stp_HULPlanAllocation, parameters);
            Console.WriteLine(result);
            return result;
        }
        catch (Exception ex)
        {
            return ex;
        }
    }
    ///***HUL Vendor and Paster Allocation
    /// 

    public async Task<object> HULPlanAllocation(List<GetHulDataCommand> command)
    {
        try
        {
            var result = new object();
            foreach (var item in command)
            {
                var parameters = new DynamicParameters();
                parameters.Add("@ProjectCode", item.ProjectName ?? (object)DBNull.Value);
                parameters.Add("@PlanCode", item.PlanCode ?? (object)string.Empty);
                parameters.Add("@VillageCode", item.VillageCode ?? (object)DBNull.Value);
                parameters.Add("@Flag", item.Flag ?? (object)DBNull.Value);
                parameters.Add("@VendorName", item.VendorCode ?? (object)DBNull.Value);
                parameters.Add("@DistrictCode", item.DistrictCode ?? (object)DBNull.Value);
                parameters.Add("@StateCode", item.StateCode ?? (object)DBNull.Value);
                parameters.Add("@TehsilCode", item.TehsilCode ?? (object)DBNull.Value);
                parameters.Add("@DONumber", item.DONumber ?? (object)DBNull.Value);
                parameters.Add("@IMEINumber", item.IMEINumber ?? (object)DBNull.Value);
                result = await _db.QueryAsync<object>(StoredProcedures.AllocationRepo.stp_HULPlanAllocation, parameters);
            }
            return result;
        }
        catch (Exception ex)
        {
            return ex;
        }

    }
    #endregion
    //Get the data for user allocation for DAT and Audit Users and allocation in tables
    #region HUL-USER-ALLOC
    public async Task<object> GetHULUserAllocation(GetHulUserDataCommand command)
    {
        try
        {
            var parameters = new DynamicParameters();
            parameters.Add("@UserId", command.ShowUserId ?? (object)DBNull.Value);
            parameters.Add("@Createby", UserContextAccessor.UserId ?? (object)DBNull.Value);
            parameters.Add("@Flag", command.Flag ?? (object)DBNull.Value);
            parameters.Add("@VillageCode", command.VillageCode ?? (object)DBNull.Value);
            parameters.Add("@UserIds", command.Userids ?? (object)DBNull.Value);
            parameters.Add("@RecordID", command.Recordids ?? (object)DBNull.Value);

            var result = await _db.QueryAsync<object>(StoredProcedures.AllocationRepo.stp_HULUserAllocation, parameters);

            return result;
        }
        catch (Exception ex)
        {
            var data = ex.Message?.ToString();
            return data ?? ex.ToString();
        }
    }
    #endregion
    #region HUL-DAT-APPROVE
    // Get the data of prints for Approved Prints page in HUL DAT.
    public async Task<object> GetHULDataPrints(GetHULPrints command)
    {
        try
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Flag", command.Flag);
            parameters.Add("@ProjectCode", command.DONumber);
            parameters.Add("@IMEI", command.IMEI);
            parameters.Add("@Vendorcode", command.VendorCode);
            parameters.Add("@LotNo", command.LotNo);
            parameters.Add("@RecordID", command.RecordID);
            parameters.Add("@REMARK1", command.Remark1);
            parameters.Add("@REMARK2", command.Remark2);
            parameters.Add("@REMARK3", command.Remark3);
            parameters.Add("@REMARK4", command.Remark4);
            parameters.Add("@PENALTY", command.Penalty);
            parameters.Add("@USERID", UserContextAccessor.UserId);
            parameters.Add("@Status", command.Status);
            parameters.Add("@VillageCode", command.VillageCode);

            var result = await _db.QueryAsync<object>(StoredProcedures.AllocationRepo.stp_HUL_Approved_Page, parameters);

            return result;
        }
        catch (Exception ex)
        {
            var data = ex.Message?.ToString();
            return data ?? ex.ToString();
        }
    }
    public async Task<object> UpdateHULPrintsData(List<GetHULPrints> command)
    {
        try
        {
            var result = new object();
            foreach (var item in command)
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Flag", item.Flag);
                parameters.Add("@ProjectCode", item.DONumber);
                parameters.Add("@IMEI", item.IMEI);
                parameters.Add("@Vendorcode", item.VendorCode);
                parameters.Add("@LotNo", item.LotNo);
                parameters.Add("@RecordID", item.RecordID);
                parameters.Add("@SET", "CHECK");
                parameters.Add("@REMARK1", item.Remark1);
                parameters.Add("@REMARK2", item.Remark2);
                parameters.Add("@REMARK3", item.Remark3);
                parameters.Add("@REMARK4", item.Remark4);
                parameters.Add("@PENALTY", item.Penalty);
                parameters.Add("@USERID", UserContextAccessor.UserId);
                parameters.Add("@Status", item.Status);
                parameters.Add("@VillageCode", item.VillageCode);
                result = await _db.QueryAsync<object>(StoredProcedures.AllocationRepo.stp_HUL_Approved_Page, parameters);
            }
            return result;
        }
        catch (Exception ex)
        {
            var data = ex.Message?.ToString();
            return data ?? ex.ToString();
        }
    }
    #endregion

    #region HUL-DAT-REJECT
    // Get the data of prints for Rejected Prints page in HUL DAT.
    public async Task<object> GetHULRejectDataPrints(GetHULPrints command)
    {
        try
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Flag", command.Flag);
            parameters.Add("@ProjectCode", command.DONumber);
            parameters.Add("@IMEI", command.IMEI);
            parameters.Add("@Vendorcode", command.VendorCode);
            parameters.Add("@LotNo", command.LotNo);
            parameters.Add("@RecordID", command.RecordID);
            parameters.Add("@REMARK1", command.Remark1);
            parameters.Add("@REMARK2", command.Remark2);
            parameters.Add("@REMARK3", command.Remark3);
            parameters.Add("@REMARK4", command.Remark4);
            parameters.Add("@PENALTY", command.Penalty);
            parameters.Add("@USERID", UserContextAccessor.UserId);
            parameters.Add("@Status", command.Status);
            parameters.Add("@VillageCode", command.VillageCode);

            var result = await _db.QueryAsync<object>(StoredProcedures.AllocationRepo.stp_HUL_Rejected_Page, parameters);

            return result;
        }
        catch (Exception ex)
        {
            var data = ex.Message?.ToString();
            return data ?? ex.ToString();
        }
    }
    public async Task<object> UpdateHULRejectPrintsData(List<GetHULPrints> command)
    {
        try
        {
            var result = new object();
            foreach (var item in command)
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Flag", item.Flag);
                parameters.Add("@ProjectCode", item.DONumber);
                parameters.Add("@IMEI", item.IMEI);
                parameters.Add("@Vendorcode", item.VendorCode);
                parameters.Add("@LotNo", item.LotNo);
                parameters.Add("@RecordID", item.RecordID);
                parameters.Add("@SET", "CHECK");
                parameters.Add("@REMARK1", item.Remark1);
                parameters.Add("@REMARK2", item.Remark2);
                parameters.Add("@REMARK3", item.Remark3);
                parameters.Add("@REMARK4", item.Remark4);
                parameters.Add("@PENALTY", item.Penalty);
                parameters.Add("@IsRework", item.IsRework);
                parameters.Add("@USERID", UserContextAccessor.UserId);
                parameters.Add("@Status", item.Status);
                parameters.Add("@VillageCode", item.VillageCode);
                result = await _db.QueryAsync<object>(StoredProcedures.AllocationRepo.stp_HUL_Rejected_Page, parameters);
            }
            return result;
        }
        catch (Exception ex)
        {
            var data = ex.Message?.ToString();
            return data ?? ex.ToString();
        }
    }
    #endregion

    #region HULAUDIT-APPROVE
    // Get the data of prints for Rejected Prints page in HUL AUDIT.
    public async Task<object> GetHULApproveDataPrints_AUDIT(GetHULPrints command)
    {
        try
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Flag", command.Flag);
            parameters.Add("@ProjectCode", command.DONumber);
            parameters.Add("@IMEI", command.IMEI);
            parameters.Add("@Vendorcode", command.VendorCode);
            parameters.Add("@LotNo", command.LotNo);
            parameters.Add("@RecordID", command.RecordID);
            parameters.Add("@REMARK1", command.Remark1);
            parameters.Add("@REMARK2", command.Remark2);
            parameters.Add("@REMARK3", command.Remark3);
            parameters.Add("@REMARK4", command.Remark4);
            parameters.Add("@PENALTY", command.Penalty);
            parameters.Add("@USERID", UserContextAccessor.UserId);
            parameters.Add("@Status", command.Status);
            parameters.Add("@VillageCode", command.VillageCode);

            var result = await _db.QueryAsync<object>(StoredProcedures.AllocationRepo.stp_HUL_AUDIT_APPROVED, parameters);

            return result;
        }
        catch (Exception ex)
        {
            var data = ex.Message?.ToString();
            return data ?? ex.ToString();
        }
    }
    public async Task<object> UpdateHULApprovePrintsData_AUDIT(List<GetHULPrints> command)
    {
        try
        {
            var result = new object();
            foreach (var item in command)
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Flag", item.Flag);
                parameters.Add("@ProjectCode", item.DONumber);
                parameters.Add("@IMEI", item.IMEI);
                parameters.Add("@Vendorcode", item.VendorCode);
                parameters.Add("@LotNo", item.LotNo);
                parameters.Add("@RecordID", item.RecordID);
                parameters.Add("@SET", "CHECK");
                parameters.Add("@REMARK1", item.Remark1);
                parameters.Add("@REMARK2", item.Remark2);
                parameters.Add("@REMARK3", item.Remark3);
                parameters.Add("@REMARK4", item.Remark4);
                parameters.Add("@PENALTY", item.Penalty);
                parameters.Add("@USERID", UserContextAccessor.UserId);
                parameters.Add("@Status", item.Status);
                parameters.Add("@VillageCode", item.VillageCode);
                result = await _db.QueryAsync<object>(StoredProcedures.AllocationRepo.stp_HUL_AUDIT_APPROVED, parameters);
            }
            return result;
        }
        catch (Exception ex)
        {
            var data = ex.Message?.ToString();
            return data ?? ex.ToString();
        }
    }
    #endregion

    #region HULAUDIT-REJECT
    // Get the data of prints for Rejected Prints page in HUL AUDIT.
    public async Task<object> GetHULRejectDataPrints_AUDIT(GetHULPrints command)
    {
        try
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Flag", command.Flag);
            parameters.Add("@ProjectCode", command.DONumber);
            parameters.Add("@IMEI", command.IMEI);
            parameters.Add("@Vendorcode", command.VendorCode);
            parameters.Add("@LotNo", command.LotNo);
            parameters.Add("@RecordID", command.RecordID);
            parameters.Add("@REMARK1", command.Remark1);
            parameters.Add("@REMARK2", command.Remark2);
            parameters.Add("@REMARK3", command.Remark3);
            parameters.Add("@REMARK4", command.Remark4);
            parameters.Add("@IsRework", command.IsRework);
            parameters.Add("@PENALTY", command.Penalty);
            parameters.Add("@USERID", UserContextAccessor.UserId);
            parameters.Add("@Status", command.Status);
            parameters.Add("@VillageCode", command.VillageCode);

            var result = await _db.QueryAsync<object>(StoredProcedures.AllocationRepo.stp_HUL_AUDIT_Rejected, parameters);

            return result;
        }
        catch (Exception ex)
        {
            var data = ex.Message?.ToString();
            return data ?? ex.ToString();
        }
    }
    public async Task<object> UpdateHULRejectPrintsData_AUDIT(List<GetHULPrints> command)
    {
        try
        {
            var result = new object();
            foreach (var item in command)
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Flag", item.Flag);
                parameters.Add("@ProjectCode", item.DONumber);
                parameters.Add("@IMEI", item.IMEI);
                parameters.Add("@Vendorcode", item.VendorCode);
                parameters.Add("@LotNo", item.LotNo);
                parameters.Add("@RecordID", item.RecordID);
                parameters.Add("@SET", "CHECK");
                parameters.Add("@REMARK1", item.Remark1);
                parameters.Add("@REMARK2", item.Remark2);
                parameters.Add("@REMARK3", item.Remark3);
                parameters.Add("@REMARK4", item.Remark4);
                parameters.Add("@PENALTY", item.Penalty);
                parameters.Add("@IsRework", item.IsRework);
                parameters.Add("@USERID", UserContextAccessor.UserId);
                parameters.Add("@Status", item.Status);
                parameters.Add("@VillageCode", item.VillageCode);
                result = await _db.QueryAsync<object>(StoredProcedures.AllocationRepo.stp_HUL_AUDIT_Rejected, parameters);
            }
            return result;
        }
        catch (Exception ex)
        {
            var data = ex.Message?.ToString();
            return data ?? ex.ToString();
        }
    }
    #endregion
    #region AUTO-REJECT-HUL
    // Get the data of prints for Rejected Prints page in HUL AUDIT.
    public async Task<object> GetHULAutoRejectDataPrints_AUDIT(GetHULPrints command)
    {
        try
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Flag", command.Flag);
            parameters.Add("@ProjectCode", command.DONumber);
            parameters.Add("@IMEI", command.IMEI);
            parameters.Add("@Vendorcode", command.VendorCode);
            parameters.Add("@LotNo", command.LotNo);
            parameters.Add("@RecordID", command.RecordID);
            parameters.Add("@REMARK1", command.Remark1);
            parameters.Add("@REMARK2", command.Remark2);
            parameters.Add("@REMARK3", command.Remark3);
            parameters.Add("@REMARK4", command.Remark4);
            parameters.Add("@PENALTY", command.Penalty);
            parameters.Add("@USERID", UserContextAccessor.UserId);
            parameters.Add("@Status", command.Status);
            parameters.Add("@VillageCode", command.VillageCode);

            var result = await _db.QueryAsync<object>(StoredProcedures.AllocationRepo.stp_HUL_AUDIT_AUTOREJ, parameters);

            return result;
        }
        catch (Exception ex)
        {
            var data = ex.Message?.ToString();
            return data ?? ex.ToString();
        }
    }
    public async Task<object> UpdateHULAutoRejectPrintsData_AUDIT(List<GetHULPrints> command)
    {
        try
        {
            var result = new object();
            foreach (var item in command)
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Flag", item.Flag);
                parameters.Add("@ProjectCode", item.DONumber);
                parameters.Add("@IMEI", item.IMEI);
                parameters.Add("@Vendorcode", item.VendorCode);
                parameters.Add("@LotNo", item.LotNo);
                parameters.Add("@RecordID", item.RecordID);
                parameters.Add("@SET", "CHECK");
                parameters.Add("@REMARK1", item.Remark1);
                parameters.Add("@REMARK2", item.Remark2);
                parameters.Add("@REMARK3", item.Remark3);
                parameters.Add("@REMARK4", item.Remark4);
                parameters.Add("@PENALTY", item.Penalty);
                parameters.Add("@USERID", UserContextAccessor.UserId);
                parameters.Add("@Status", item.Status);
                parameters.Add("@VillageCode", item.VillageCode);
                result = await _db.QueryAsync<object>(StoredProcedures.AllocationRepo.stp_HUL_AUDIT_AUTOREJ, parameters);
            }
            return result;
        }
        catch (Exception ex)
        {
            var data = ex.Message?.ToString();
            return data ?? ex.ToString();
        }
    }
    #endregion
    #region HUL-LOTNO
    public async Task<object> GetHULLotNoData(GetLotNoChange command)
    {
        try
        {
            var parameters = new DynamicParameters();
            if (command.Flag == "GETDATA")
            {
                parameters.Add("@Flag", "1");
            }
            else if (command.Flag == "UPDATE")
            {
                parameters.Add("@Flag", "2");
                parameters.Add("@NEWLOT", command.NewLot);
                parameters.Add("@RecordID", command.Recordid);
                parameters.Add("@USERID", UserContextAccessor.UserId);
            }
            else if (command.Flag == "SHOWDATA")
            {
                parameters.Add("@Flag", "3");
            }

            var result = await _db.QueryAsync<object>(StoredProcedures.AllocationRepo.stp_Lot_Update, parameters);

            return result;
        }
        catch (Exception ex)
        {
            var data = ex.Message?.ToString();
            return data ?? "";
        }
    }
    #endregion
    #region HUL-SCREEN
    public async Task<object> GetManageScreenCols(GetScreendata command)
    {
        try
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Flag", "GETDATA");
            parameters.Add("@screenid", command.tableid);
            parameters.Add("@USERID", command.userid);

            var result = await _db.QueryAsync<object>(StoredProcedures.AllocationRepo.stp_HUL_COL, parameters);

            // Cast to dynamic and get the Columns string
            var row = result.FirstOrDefault();

            if (row != null)
            {
                var dynamic = (IDictionary<string, object>)row;
                var columnsString = dynamic["Columns"]?.ToString();
                var columnsArray = columnsString?.Split(',').ToList();

                return columnsArray ?? new List<string>();
            }

            return new List<string>();
        }
        catch (Exception ex)
        {
            var data = ex.Message?.ToString();
            return data ?? ex.ToString();
        }
    }
    #endregion
    #region HUL-SCREEN-2
    public async Task<object> GetInsertScreenCols(GetScreendata command)
    {
        try
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Flag", "INSERTDATA");
            parameters.Add("@screenid", command.tableid);
            parameters.Add("@columnid", command.columnid);
            parameters.Add("@USERID", command.userid);

            var result = await _db.QueryAsync<object>(StoredProcedures.AllocationRepo.stp_HUL_COL, parameters);
            return result;
           
        }
        catch (Exception ex)
        {
            var data = ex.Message?.ToString();
            return data ?? ex.ToString();
        }
    }
    #endregion
    #region HUL-REPORTS-1
    public async Task<object> GetUserAllocationdata()
    {
        try
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Flag", "USER_ALLOCATION_DATA");
            var result = await _db.QueryAsync<object>(StoredProcedures.AllocationRepo.STP_HUL_REPORT, parameters);

            return result;

        }
        catch (Exception ex)
        {
            var data = ex.Message?.ToString();
            return data ?? ex.ToString();
        }
    }
    #endregion
    #region HUL-REPORTS-2
    public async Task<object> GetImeiImprovementdata()
    {
        try
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Flag", "IMEI_IMPROVEMENT");
            var result = await _db.QueryAsync<object>(StoredProcedures.AllocationRepo.STP_HUL_REPORT, parameters);

            return result;

        }
        catch (Exception ex)
        {
            var data = ex.Message?.ToString();
            return data ?? ex.ToString();
        }
    }
    #endregion
    #region HUL-REPORTS-3
    public async Task<object> GetImeiRejectiondata()
    {
        try
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Flag", "IMEI_REJECTION_SUMMARY");
            var result = await _db.QueryAsync<object>(StoredProcedures.AllocationRepo.STP_HUL_REPORT, parameters);

            return result;

        }
        catch (Exception ex)
        {
            var data = ex.Message?.ToString();
            return data ?? ex.ToString();
        }
    }
    #endregion


}
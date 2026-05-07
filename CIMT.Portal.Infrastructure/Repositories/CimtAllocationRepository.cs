using CIMT.Portal.Application.Common.Commands.Master;
using CIMT.Portal.Application.Common.Commands.Execution;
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

public class CimtAllocationRepository(ISqlDataAccess _db) : ICimtPlanAllocationRepository
{
    public async Task<object> GetPlanDropdowns(Plandropdownsrecord command)
    {
        try
        {
            var parameters = new DynamicParameters();
            parameters.Add("@projectcode", command.projectcode ?? (object)string.Empty);
            parameters.Add("@statecode", command.statecode ?? (object)DBNull.Value);
            parameters.Add("@Flag", command.Flag ?? (object)DBNull.Value);
            parameters.Add("@vendorcode", command.vendorcode ?? (object)DBNull.Value);
            var result = await _db.QueryAsync<object>(StoredProcedures.CimtplanAllocation.stp_cimt_plan_dropdowns, parameters);
            return result;
        }
        catch (Exception ex)
        {
            return ex;
        }
    }
    public async Task<object> Showplanviews(Planviewrecord command)
    {
        try
        {
            var parameters = new DynamicParameters();
            parameters.Add("@projectCode", command.projectcode ?? (object)string.Empty);
            parameters.Add("@StateCode", command.statecode == "string" ? null : command.statecode ?? (object)DBNull.Value);
            parameters.Add("@Flag", command.Flag ?? (object)DBNull.Value);
            parameters.Add("@vendorcode", command.vendorcode == "string" ? null : command.vendorcode ?? (object)DBNull.Value);
            parameters.Add("@DistrictCode", command.districtcode == "string" ? null : command.districtcode ?? (object)DBNull.Value);
            parameters.Add("@tehsilcode", command.tehsilcode == "string" ? null : command.tehsilcode ?? (object)DBNull.Value);
            parameters.Add("@Agencyid", command.Agencyid ?? (object)DBNull.Value);
            parameters.Add("@Plancode", command.Plancode ?? (object)DBNull.Value);
            var result = await _db.QueryAsync<object>(StoredProcedures.CimtplanAllocation.stp_cimt_plan_views, parameters);
            return result;
        }
        catch (Exception ex)
        {
            return ex;
        }
    }
    public async Task<object> UpdateAllocation(List<Planallocationrecord> item)
    {
        try
        {
            var parameters = new DynamicParameters();
            var result = new object();
            foreach (var command in item)
            {
                parameters.Add("@Flag", command.Flag ?? (object)DBNull.Value);
                parameters.Add("@projectcode", command.projectcode ?? (object)string.Empty);
                parameters.Add("@statecode", command.statecode ?? (object)DBNull.Value);
                parameters.Add("@districtcode", command.districtcode ?? (object)DBNull.Value);
                parameters.Add("@tehsilcode", command.tehsilcode ?? (object)DBNull.Value);
                parameters.Add("@vendorcode", command.vendorcode ?? (object)DBNull.Value);
                parameters.Add("@pastercode", command.pastercode ?? (object)DBNull.Value);
                parameters.Add("@villagecode", command.villagecode ?? (object)DBNull.Value);
                parameters.Add("@supercode", command.supercode ?? (object)DBNull.Value);
                parameters.Add("@Plancode", command.Plancode ?? (object)DBNull.Value);
                parameters.Add("@Userid", UserContextAccessor.UserId);
                result = await _db.QueryAsync<object>(StoredProcedures.CimtplanAllocation.stp_cimt_plan_Allocation, parameters);
            }
            return result;
        }
        catch (Exception ex)
        {
            return ex;
        }
    }
    public async Task<object> GetPointersDropdown(DdpnMapPointerCommand command) //Dropdowns for the Webpage
    {
        try
        {
            var parameters = new DynamicParameters();
            var result = new object();
            parameters.Add("@flag", command.Flag ?? (object)DBNull.Value);
            parameters.Add("@projectcode", command.ProjectCode ?? (object)string.Empty);
            parameters.Add("@PlanCode", command.PlanCode ?? (object)DBNull.Value);
            parameters.Add("@VillageCode", command.VillageCode ?? (object)DBNull.Value);
            result = await _db.QueryAsync<object>(StoredProcedures.CimtPointerMapping.stp_Project_Mapping_Dropdowns, parameters);
            return result;
        }
        catch (Exception ex)
        {
            return ex;
        }
    }
    public async Task<object> InsertMapPointers(List<ShowMapPointerCommand> command) //Insert the plotted points for webpage
    {
        try
        {
            var parameters = new DynamicParameters();
            var result = new object();
            foreach (var item in command)
            {
                parameters.Add("@Flag", "Pointers" ?? (object)DBNull.Value);
                parameters.Add("@locateid", item.locateid);
                //parameters.Add("@planid", command.planid);
                parameters.Add("@latitude", item.latitude ?? (object)DBNull.Value);
                parameters.Add("@longitude", item.longitude ?? (object)DBNull.Value);
                parameters.Add("@plancode", item.plancode ?? (object)DBNull.Value);
                parameters.Add("@villagecode", item.villagecode ?? (object)DBNull.Value);
                parameters.Add("@Userid", UserContextAccessor.UserId);
                result = await _db.QueryAsync<object>(StoredProcedures.CimtPointerMapping.stp_Project_Mapping_Plans, parameters);
            }
            return result;

        }
        catch (Exception ex)
        {
            return ex;
        }
    }
    public async Task<object> ShowMapPointers(ShowMapPointerCommand command) //Show pointers for plan and execution
    {
        try
        {
            var parameters = new DynamicParameters();
            var result = new object();
            if (command.Flag.ToString() == "ViewAllocPlans")
            {
                parameters.Add("@Flag", "ViewAllocPlans" ?? (object)DBNull.Value);
                parameters.Add("@planid", command.planid ?? (object)DBNull.Value);
                // parameters.Add("@Userid", UserContextAccessor.UserId);
                result = await _db.QueryAsync<object>(StoredProcedures.CimtPointerMapping.stp_Project_Mapping_Plans, parameters);
                return result;
            }
            else if (command.Flag.ToString() == "Execution")
            {
                parameters.Add("@Flag", "Executions" ?? (object)DBNull.Value);
                parameters.Add("@projectcode", command.projectcode ?? (object)DBNull.Value);
                parameters.Add("@villagecode", command.villagecode ?? (object)DBNull.Value);
                parameters.Add("@plancode", command.plancode ?? (object)DBNull.Value);
                result = await _db.QueryAsync<object>(StoredProcedures.CimtPointerMapping.stp_Project_Mapping_Plans, parameters);
                return result;
            }
            return null;
        }
        catch (Exception ex)
        {
            return ex;
        }
    }
}

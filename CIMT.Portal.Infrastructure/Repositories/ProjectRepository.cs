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

public class ProjectRepository(ISqlDataAccess _db) : IProjectRepository
{
    public async Task<string> CreateProject(ProjectCommand command)
    {
        var parameters = new DynamicParameters();

        parameters.Add("@Pname", command.Pname);
        parameters.Add("@clientName", command.ClientName);
        parameters.Add("@planType", command.PlanType);
        parameters.Add("@planTypeValue", command.PlanTypeValue);
        parameters.Add("@GoDiff", command.GoDiff);
        parameters.Add("@Range", command.Range);
        parameters.Add("@BM_ID", command.BM_ID);
        parameters.Add("@DO_Number", command.DO_Number);
        parameters.Add("@ProjectType", command.ProjectType);
        //parameters.Add("@EndDate", command.EndDate);
        parameters.Add("@EntryType", "ADD");
        parameters.Add("@isactive", command.IsActive);
        parameters.Add("@isdisable", command.IsDisabled);
        parameters.Add("@ActiveStatus", command.ActiveStatus);
        parameters.Add("@Days", command.Days);
        parameters.Add("@Quarter", command.Quarter);
        parameters.Add("@Extention", command.Extention);
        // This will be used for creative and end date based on the project type  @quarter 
        string currentDate = command.creativedate;
        DateTime Date1 = DateTime.Parse(currentDate);
        if (command.ProjectType == "CIMT")
        {
            parameters.Add("@EndDate", Date1);
        }
        else if (command.ProjectType == "HUL")
        {
            string receivedDate = command.DO_Receivedate;
            DateTime Date2 = DateTime.Parse(receivedDate);
            parameters.Add("@Creativedate", Date1);
            parameters.Add("@Receivedate", Date2);
            if (Date1 > Date2)
            {
                parameters.Add("@EndDate", Date1.AddDays(command.Days ?? 0));
            }
            else
            {
                parameters.Add("@EndDate", Date2.AddDays(command.Days ?? 0));
            }
        }

        parameters.Add("@user", UserContextAccessor.UserId);

        var result = await _db.QueryAsync<string>(
            "stp_Add_newProject",
            parameters
        );

        return result.FirstOrDefault();
    }
    public async Task<string> updateProject(ProjectCommand command)
    {
        var parameters = new DynamicParameters();

        parameters.Add("@Pname", command.Pname);
        parameters.Add("@clientName", command.ClientName);
        parameters.Add("@planType", command.PlanType);
        parameters.Add("@planTypeValue", command.PlanTypeValue);
        parameters.Add("@GoDiff", command.GoDiff);
        parameters.Add("@Range", command.Range);
        parameters.Add("@BM_ID", command.BM_ID);
        parameters.Add("@DO_Number", command.DO_Number);
        parameters.Add("@ProjectType", command.ProjectType);
        parameters.Add("@EntryType", "Update");
        parameters.Add("@isactive", command.IsActive);
        parameters.Add("@isdisable", command.IsDisabled);
        parameters.Add("@ActiveStatus", command.ActiveStatus);
        parameters.Add("@ID", command.ID);
        parameters.Add("@user", UserContextAccessor.UserId);
        parameters.Add("@Quarter", command.Quarter);
        parameters.Add("@Extention", command.Extention);
        string currentDate = command.creativedate;
        DateTime Date1 = DateTime.Parse(currentDate);
        if (command.ProjectType == "CIMT")
        {
            parameters.Add("@EndDate", Date1);
        }
        else if (command.ProjectType == "HUL")
        {
            string receivedDate = command.DO_Receivedate;
            DateTime Date2 = DateTime.Parse(receivedDate);
            parameters.Add("@Creativedate", Date1);
            parameters.Add("@Receivedate", Date2);
            if (Date1 > Date2)
            {
                parameters.Add("@EndDate", Date1.AddDays(command.Days ?? 0));
            }
            else
            {
                parameters.Add("@EndDate", Date2.AddDays(command.Days ?? 0));
            }
        }
        parameters.Add("@Days", command.Days);

        var result = await _db.QueryAsync<string>(
            "stp_Add_newProject",
            parameters
        );

        return result.FirstOrDefault();
    }

    public async Task<object> GetAllProjectData(int roleId, int loginId)
    {
        var parameters = new DynamicParameters();

        parameters.Add("@RoleId", roleId);
        parameters.Add("@loginId", loginId);

        var result = await _db.QueryAsync<object>(
            "stp_getProjectdetails",
            parameters
        );

        return result;
    }
}
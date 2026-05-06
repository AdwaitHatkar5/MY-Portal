using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Application.Common.Utility;

public static class StoredProcedures
{
    public static class AuthRepo
    {
        //SignIn
        public const string stp_Auth_API = "stp_Auth_API";
        public const string stp_User_API = "stp_User_API";
    }

    public static class UserRepo
    {
        //User
        public const string stp_User_Phone_API = "stp_User_Phone_API";
    }

    public static class MasterRepo
    {
        //Master
        public const string stp_ExecutionArtworkDetails = "stp_ExecutionArtworkDetails";
        public const string stp_MasterMobile_API = "stp_MasterMobile_API";
        public const string stp_GetUserProjects = "stp_GetUserProjects";
        public const string stp_DevLogs = "stp_DevLogs";
        public const string stp_ProjectDataUpload = "stp_ProjectDataUpload";
        public const string Insert_HUL_Prints_Temp = "Insert_HUL_Prints_Temp";
        public const string Insert_HUL_Prints = "Insert_HUL_Prints";
        public const string stp_Summary_Details = "stp_Summary_Details";
        public const string stp_AuditDump_HUL = "stp_AuditDump_HUL";
        public const string stp_GetDropdownData = "stp_GetDropdownData";
        public const string stp_ArtworkDataUpload = "stp_ArtworkDataUpload";
        public const string stp_AuditRemarks = "stp_AuditRemarks";
        public const string stp_Manage_Artwork = "stp_Manage_Artwork";
        public const string stp_AuditDump = "stp_AuditDump";

    }

    public static class ExecutionRepo
    {
        //Execution
        public const string stp_checkclient = "stp_checkclient";
        public const string stp_GetPastersPendingPlan = "stp_GetPastersPendingPlan";
        public const string stp_PostExecutionPrintsUpload = "stp_PostExecutionPrintsUpload";
        public const string stp_ResendPostExecutionPrintsUpload = "stp_ResendPostExecutionPrintsUpload";
        public const string stp_GetPasterReworkPlan = "stp_GetPasterReworkPlan";
        public const string stp_ReworkExecutionPrintsUpload = "stp_ReworkExecutionPrintsUpload";
        public const string stp_Project_Mapping_Plans = "stp_Project_Mapping_Plans";
    }

    public static class SupervisorRepo
    {
        //Supervisor
        public const string stp_checkclientforSupervisor = "stp_checkclientforSupervisor";
        public const string stp_GetSupervisorExecutedPlan = "stp_GetSupervisorExecutedPlan";
        public const string stp_SupervisorPostReccaPrintsUpload = "stp_SupervisorPostReccaPrintsUpload";
    }

    public static class DashboardRepo
    {
        //Execution
        public const string stp_GetExecutionDashboardSummary = "stp_GetExecutionDashboardSummary";
        public const string stp_GetExecutionDashboardDetails = "stp_GetExecutionDashboardDetails";
    }
    public static class AllocationRepo
    {
        public const string stp_UserAllocation = "stp_UserAllocation";
        public const string stp_HULPlanAllocation = "stp_HULPlanAllocation";
        public const string stp_View_Prints_DAT = "stp_View_Prints_DAT";
        public const string stp_GetRemarks = "stp_GetRemarks";
        public const string stp_Artwork_Load = "stp_Artwork_Load";
        public const string Stp_UpdateArtwork = "Stp_UpdateArtwork";
        public const string stp_HULUserAllocation = "stp_HULUserAllocation";
        public const string stp_HUL_Approved_Page = "stp_HUL_Approved_Page";
        public const string stp_HUL_Rejected_Page = "stp_HUL_Rejected_Page";
        public const string stp_HUL_AUDIT_APPROVED = "stp_HUL_AUDIT_APPROVED";
        public const string stp_HUL_AUDIT_Rejected = "stp_HUL_AUDIT_Rejected";
        public const string stp_HUL_AUDIT_AUTOREJ = "stp_HUL_AUDIT_AUTOREJ";
        public const string stp_Lot_Update = "stp_Lot_Update";
        public const string stp_HUL_COL = "stp_HUL_COL";
        public const string STP_HUL_REPORT = "STP_HUL_REPORT";
    }
    public static class HULDataRepo
    {
        public const string stp_HulRemarks = "stp_HulRemarks";
    }
    public static class CIMTViewPrints
    {
        public const string stp_AuditorDD_New = "stp_AuditorDD_New";
        public const string stp_AuditorRejectNew = "stp_AuditorRejectNew";
        public const string stp_AuditorPartialNew = "stp_AuditorPartialNew";
        public const string stp_AuditorCheckH = "stp_AuditorCheckH";
    }
    public static class CimtplanAllocation
    {
        public const string stp_cimt_plan_dropdowns = "stp_cimt_plan_dropdowns";
        public const string stp_cimt_plan_views = "stp_cimt_plan_views";
        public const string stp_cimt_plan_Allocation = "stp_cimt_plan_Allocation";

    }
    public static class CimtPointerMapping
    {
        public const string stp_Project_Mapping_Dropdowns = "stp_Project_Mapping_Dropdowns";
        public const string stp_Project_Mapping_Plans = "stp_Project_Mapping_Plans";
    }
}

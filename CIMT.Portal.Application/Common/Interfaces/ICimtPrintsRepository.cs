using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static CIMT.Portal.Application.Common.Commands.Dashboard.ExecutionDashboardCommand;
using static CIMT.Portal.Application.Common.DTO.Dashboard.ExecutionDashboardDTO;
using System.Data;
using CIMT.Portal.Application.Common.Commands.Master;
using CIMT.Portal.Application.Common.DTO.Master;

namespace CIMT.Portal.Application.Common.Interfaces;
public interface ICimtPrintsRepository
{
    Task<object> UploadCimtRemarks(DataTable dt);
    Task<object> ManageCimtRemarks(GetCimtRemarksCommand command);
    Task<object> CimtPrintsApproval(CimtPrintsCommandApproval command);
    Task<object> UpdateCimtPrintsApproval(List<CimtPrintsCommandApproval> command);
    Task<object> CimtPrintsRejected(CimtPrintsCommandRejected command);
    Task<object> UpdateCimtPrintsRejected(List<CimtPrintsCommandRejected> command);
    Task<object> CimtPrintsPartial(CimtPrintsCommandPartial command);
    Task<object> UpdateCimtPrintsPartial(List<CimtPrintsCommandPartial> command);
    Task<object> CimtPrintsHold(CimtPrintsCommandHold command);
    Task<object> UpdateCimtPrintsHold(List<CimtPrintsCommandHold> command);

}
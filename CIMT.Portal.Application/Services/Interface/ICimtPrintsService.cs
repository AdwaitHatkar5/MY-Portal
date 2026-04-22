using CIMT.Portal.Application.Common.Commands.Master;
using CIMT.Portal.Application.Common.DTO.Master;
using CIMT.Portal.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Application.Services.Interface;

public interface ICimtPrintsService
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
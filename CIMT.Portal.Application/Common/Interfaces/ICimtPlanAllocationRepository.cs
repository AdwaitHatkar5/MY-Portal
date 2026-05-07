using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static CIMT.Portal.Application.Common.Commands.Dashboard.ExecutionDashboardCommand;
using static CIMT.Portal.Application.Common.DTO.Dashboard.ExecutionDashboardDTO;
using System.Data;
using CIMT.Portal.Application.Common.Commands.Master;
using CIMT.Portal.Application.Common.Commands.Execution;
using CIMT.Portal.Application.Common.DTO.Master;

namespace CIMT.Portal.Application.Common.Interfaces;

public interface ICimtPlanAllocationRepository
{
    Task<object> GetPlanDropdowns(Plandropdownsrecord command);
    Task<object> Showplanviews(Planviewrecord command);
    Task<object> UpdateAllocation(List<Planallocationrecord> command);
    Task<object> GetPointersDropdown(DdpnMapPointerCommand command);
    Task<object> InsertMapPointers(List<ShowMapPointerCommand> command);
    Task<object> ShowMapPointers(ShowMapPointerCommand command);
}
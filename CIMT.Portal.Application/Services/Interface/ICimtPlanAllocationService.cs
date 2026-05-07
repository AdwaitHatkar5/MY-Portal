using CIMT.Portal.Application.Common.Commands.Master;
using CIMT.Portal.Application.Common.Commands.Execution;
using CIMT.Portal.Application.Common.DTO.Master;
using CIMT.Portal.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Application.Services.Interface;

public interface ICimtPlanAllocationService
{
    Task<object> GetPlanDropdowns(Plandropdownsrecord command);
    Task<object> Showplanviews(Planviewrecord command);
    Task<object> UpdateAllocation(List<Planallocationrecord> command);
    Task<object> GetPointersDropdown(DdpnMapPointerCommand command);
    Task<object> InsertMapPointers(List<ShowMapPointerCommand> command);
    Task<object> ShowMapPointers(ShowMapPointerCommand command);
}
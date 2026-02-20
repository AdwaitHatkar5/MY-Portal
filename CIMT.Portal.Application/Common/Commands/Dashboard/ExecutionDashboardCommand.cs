using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Application.Common.Commands.Dashboard;
public class ExecutionDashboardCommand
{
    public record ExecutionSummaryCommand(
        string ProjectId,
        string StartDate,
        string EndDate
    );

    public record ExecutionSummaryDetailsCommand(
        string ProjectId,
        string StartDate,
        string EndDate,
        string Flag
    );
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Application.Common.DTO.Dashboard;
public class ExecutionDashboardDTO
{
    public record ExecutionSummaryDTO
    {
        public int TotalPrints { get; init; }
        public int PrintsUploaded { get; init; }
        public int ExecutedByVendorRaw { get; init; }
        public int Approved { get; init; }
        public int Partial { get; init; }
        public int Rejected { get; init; }
    }

    public record ExecutionSummaryDetailsDTO
    {
        public string? CANID { get; init; } 
        public string? PrintName { get; init; }
        public string? Status { get; init; }
        public string? Remarks { get; init; }
    }
}

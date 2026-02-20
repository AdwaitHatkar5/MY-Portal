using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Application.Common.DTO.Execution;

public record ReallocationPlanDTO
{
    public int? PlanServerId { get; init; }
    public string? PlanCode { get; init; }
    public string? VillageCode { get; init; }
    public string? VillageName { get; init; }
    public string? Tehsil { get; init; }
    public string? StateName { get; init; }
    public string? DistrictName { get; init; }
    public string? ProjectName { get; init; }
    public string? ProjectId { get; init; }
    public int? NoOfPrints { get; init; }
    public int? NoOfBalance { get; init; }
    public string? Range { get; init; }
    public string? Remarks { get; init; }
    public int? ArtworkId { get; init; }
    public string? ArtworkName { get; init; }
    public string? Height { get; init; }
    public string? Width { get; init; }
    public string? Sqft { get; init; }
    public string? ArtworkUrl { get; init; }
    public int? PrintId { get; init; }
    public string? PrintNo { get; init; }
    public string? Address { get; init; }
    public string? Latitude { get; init; }
    public string? Longitude { get; init; }
    public string? FrontView { get; init; }
    public string? SurroundingView { get; init; }
}
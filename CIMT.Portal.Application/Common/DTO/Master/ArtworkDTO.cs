using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Application.Common.DTO.Master;
public record ArtworkDTO
{
    public string ProjectId { get; init; }
    public int ArtworkId { get; init; }
    public string ArtworkName { get; init; }
    public double Height { get; init; }
    public double Width { get; init; }
    public double Sqft { get; init; }
    public string ArtworkUrl { get; init; }
}
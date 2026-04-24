using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Application.Common.Commands.Master;

public record ArtworkCommand(string ArtworkId);

public record ArtworkManageCommand
{
    public string? Flag { get; set; }
    private int? IsActive { get; set; }
    private string? user { get; set; }
    public string? Artworkid { get; set; }
    public string? Projectid { get; set; }
    public string? ArtworkName { get; set; }
    public string? SizeH { get; set; }
    public string? SizeW { get; set; }
    public string? SqFt { get; set; }
    public string? Language { get; set; }
    private int? isDisable { get; set; }
    public string? Imagefile { get; set; }
    private string? role { get; set; }

}

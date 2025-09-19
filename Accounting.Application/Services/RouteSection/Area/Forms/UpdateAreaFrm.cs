using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Application.Services.RouteSection.Area.Forms;

public class UpdateAreaFrm
{
    public Guid AreaId { get; set; }
    [Required]
    public string Name { get; set; }
    [Required]
    [Column(TypeName = "decimal(18, 6)")]
    public decimal Lang { get; set; }
    [Required]
    [Column(TypeName = "decimal(18, 6)")]
    public decimal Lat { get; set; }

}
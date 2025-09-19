using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Cost;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.CostCenter;

[Table("tblCostCenterHistory")]
public class clsCostCenterHistory:clsBaseEntity
{
    [ForeignKey("CostCenter")]
    public Guid CostCenterId { get; set; }
    public clsCostCenter CostCenter { get; set; }
    public Guid? ParentId { get; set; }
    [Display(Name = "Title")]
    [Required]
    public string Name { get; set; }
    [MaxLength(200)]
    public string Description { get; set; }
    public string Code { get; set; }
    public long review { get; set; }
}

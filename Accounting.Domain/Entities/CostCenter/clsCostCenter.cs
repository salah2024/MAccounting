using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Accounting.Domain.Entities.AccountingHeadCostCenter;
using Accounting.Domain.Entities.AccountingHeadCostCenter.AccountingHeadCostCenterSelectedCostCenterGroup;

namespace Accounting.Domain.Entities.Cost;

[Table("tblCostCenter")]
public class clsCostCenter:clsBaseEntity
{
    [ForeignKey("CostCenter")]
    public Guid? ParentId { get; set; }
    public virtual clsCostCenter CostCenter { get; set; }
    [Display(Name = "Title")]
    [Required]
    public string Name { get; set; }
    [MaxLength(200)]
    public string Description { get; set; }
    public string Code { get; set; }
    public long Review { get; set; }
    public virtual ICollection<clsAccountingHeadCostCenter> AccountingHeadCostCenter { get; set; }
    public ICollection<clsDocumentDetailsCostCenter> DocumentDetailsCostCenter { get; set; }
    public virtual ICollection<clsAccountingHeadCostCenterSelectedCostCenterGroup> AccountingHeadCostCenterSelectedCostCenterGroups { get; set; }
}
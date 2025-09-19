using System.ComponentModel.DataAnnotations.Schema;
using Accounting.Domain.Entities.AccountingHead;
using Accounting.Domain.Entities.AccountingHeadCostCenter.AccountingHeadCostCenterSelectedCostCenterGroup;
using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Cost;

namespace Accounting.Domain.Entities.AccountingHeadCostCenter;

[Table("tblAccountingHeadCostCenter")]
public class clsAccountingHeadCostCenter:clsBaseEntity
{
    [ForeignKey("AccountingHead")]
    public Guid AccountingHeadId { get; set; }

    [ForeignKey("CostCenter")]
    public Guid CostCenterId { get; set; }

    public virtual clsAccountingHead AccountingHead { get; set; }
    public virtual clsCostCenter CostCenter { get; set; }
    public virtual ICollection<clsAccountingHeadCostCenterSelectedCostCenterGroup> AccountingHeadCostCenterSelectedCostCenterGroups { get; set; }
}
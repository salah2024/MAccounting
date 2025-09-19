using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Cost;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.AccountingHeadCostCenter.AccountingHeadCostCenterSelectedCostCenterGroup;

[Table("tblAccountingHeadCostCenterSelectedCostCenterGroup")]
public class clsAccountingHeadCostCenterSelectedCostCenterGroup : clsBaseEntity
{
    [ForeignKey("AccountingHeadCostCenter")]
    public Guid AccountingHeadCostCenterId { get; set; }
    [ForeignKey("CostCenter")]
    public Guid CostCenterId { get; set; }
    public virtual clsAccountingHeadCostCenter AccountingHeadCostCenter {get;set;}
    public virtual clsCostCenter CostCenter {get;set;}
}
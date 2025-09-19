using System.ComponentModel.DataAnnotations.Schema;
using Accounting.Domain.Entities.Commons;

namespace Accounting.Domain.Entities.AccountingHead;

[Table("tblAccountingHeadRequiredDetailed")]
public class clsAccountingHeadRequiredDetailed : clsBaseEntity
{
    [ForeignKey("AccountingHead")]
    public Guid AccountingHeadId { get; set; }
    public clsAccountingHead AccountingHead { get; set; }
    public bool IsColor { get; set; } = false;
    public bool IsProperties { get; set; } = false;
    public bool IsSize { get; set; } = false;
    public bool IsWeight { get; set; } = false;
    public bool IsStorehouse { get; set; } = false;
    public bool IsCustomerPlaceInfo { get; set; } = false;
    public bool IsProductModelStock { get; set; } = false;
    public bool IsProductModelStockCount { get; set; } = false;
    public bool IsAccountNumber { get; set; } = false;
}
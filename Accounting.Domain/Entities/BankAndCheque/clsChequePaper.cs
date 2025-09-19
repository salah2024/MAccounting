using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.StoreHouseReceipt;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.BankAndCheque;

[Table("tblChequePaper")]
public class clsChequePaper:clsBaseEntity
{
    public string SerialNumber { get; set; }
    [ForeignKey("ChequeBook")]
    public Guid ChequeBookId { get; set; }
    public clsChequeBook ChequeBook { get; set; }
    [ForeignKey("Status")]
    public Guid StatusId { get; set; }
    public clsBaseInfo Status { get; set; }
    public string ShenaseSayadi { get; set; }
    public virtual ICollection<clsStorehouseReceiptChequePaper> StorehouseReceiptChequePapers { get; set; }
    public virtual ICollection<clsStoreHouseReceiptPayingTypeMixedChequePaper> StoreHouseReceiptPayingTypeMixedChequePapers { get; set; }
}
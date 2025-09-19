using System.ComponentModel.DataAnnotations.Schema;
using Accounting.Domain.Entities.Commons;

namespace Accounting.Domain.Entities.AccountingHead;

[Table("tblAccountingHeadRequiredDetailedValue")]
public class clsAccountingHeadRequiredDetailedValue : clsBaseEntity
{
    [ForeignKey("AccountingHead")]
    public Guid AccountingHeadId { get; set; }
    public clsAccountingHead AccountingHead { get; set; }
    /// <summary>
    /// منبع مقادیر ارسالی
    /// که میتواند فاکتور خرید 
    /// یا فاکتور فروش باشد
    /// یا منابع دیگر باشد
    /// </summary>
    public Guid SourceId { get; set; }
    public TypeOfSourceRequiredDetailed Type { get; set; }
    public string Color { get; set; }
    public string Properties { get; set; }
    public string Size { get; set; }
    public string Weight { get; set; }
    public string Storehouse { get; set; }
    public Guid ProductModelStockId { get; set; }
    public Guid CustomerPlaceInfoId { get; set; }
    public long ProductModelStockCount { get; set; }
    public string AccountingNumber { get; set; }
}
public enum TypeOfSourceRequiredDetailed
{
    SellFactor = 1,
    StorehouseReceipt = 2,
}
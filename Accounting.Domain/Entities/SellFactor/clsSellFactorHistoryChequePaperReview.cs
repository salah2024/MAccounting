using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.SellFactor;

[Table("tblSellFactorHistoryChequePaperReview")]
public class clsSellFactorHistoryChequePaperReview:clsBaseEntity
{
    [ForeignKey("sellFactorHistory")]
    public Guid SellFactorHistoryId { get; set; }
    public clsSellFactorHistory sellFactorHistory { get; set; }
    [ForeignKey("StorehouseReceiptChequePaper")]
    public Guid SellFactorChequePaperId { get; set; }
    public clsSellFactorChequePaper SellFactorChequePaper { get; set; }
    //ورژن برگه چک در موقع ویرایش
    public long ChequePaperSellFactorReview { get; set; }
    public ICollection<clsSellFactorHistory> sellFactorHistories { get; set; }
}

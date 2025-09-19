using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.SellFactor;

[Table("tblSellFactorHistoryPayingTypeMixedChequePaperReview", Schema = "dbo")]
public class clsSellFactorHistoryPayingTypeMixedChequePaperReview : clsBaseEntity
{
    [ForeignKey("SellFactorHistory")]
    public Guid SellFactorHistoryId { get; set; }
    public clsSellFactorHistory SellFactorHistory { get; set; }
    [ForeignKey("StoreHouseReceiptPayingTypeMixedChequePaper")]
    public Guid SellFactorPayingTypeMixedChequePaperId { get; set; }
    public clsSellFactorPayingTypeMixedChequePaper SellFactorPayingTypeMixedChequePaper { get; set; }
    //ورژن برگه چک در موقع ویرایش
    public long ChequePaperSellFactorReview { get; set; }

}

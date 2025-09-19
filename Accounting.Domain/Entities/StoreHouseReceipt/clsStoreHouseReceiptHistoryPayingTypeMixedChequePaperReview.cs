using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.StoreHouseReceipt;

[Table("tblStoreHouseReceiptHistoryPayingTypeMixedChequePaperReview")]
public class clsStoreHouseReceiptHistoryPayingTypeMixedChequePaperReview:clsBaseEntity
{
    [ForeignKey("storeHouseReceiptHistory")]
    public Guid StoreHouseReceiptHistoryId { get; set; }
    public clsStoreHouseReceiptHistory storeHouseReceiptHistory { get; set; }
    [ForeignKey("StoreHouseReceiptPayingTypeMixedChequePaper")]
    public Guid StoreHouseReceiptPayingTypeMixedChequePaperId { get; set; }
    public clsStoreHouseReceiptPayingTypeMixedChequePaper StoreHouseReceiptPayingTypeMixedChequePaper { get; set; }
    //ورژن برگه چک در موقع ویرایش
    public long ChequePaperStoreHouseReceiptReview { get; set; }
}

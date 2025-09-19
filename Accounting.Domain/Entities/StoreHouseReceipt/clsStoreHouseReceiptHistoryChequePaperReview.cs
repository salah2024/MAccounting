using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.StoreHouseReceipt;
[Table("tblStoreHouseReceiptHistoryChequePaperReview")]
public class clsStoreHouseReceiptHistoryChequePaperReview : clsBaseEntity
{
    [ForeignKey("storeHouseReceiptHistory")]
    public Guid StoreHouseReceiptHistoryId { get; set; }
    public clsStoreHouseReceiptHistory storeHouseReceiptHistory { get; set; }
    [ForeignKey("StorehouseReceiptChequePaper")]
    public Guid StorehouseReceiptChequePaperId { get; set; }
    public clsStorehouseReceiptChequePaper StorehouseReceiptChequePaper { get; set; }
    //ورژن برگه چک در موقع ویرایش
    public long ChequePaperStoreHouseReceiptReview { get; set; }
}

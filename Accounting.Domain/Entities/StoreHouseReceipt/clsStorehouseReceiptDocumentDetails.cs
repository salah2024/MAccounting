using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Document;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.StoreHouseReceipt;

[Table("tblStorehouseReceiptDocumentDetails")]
public class clsStorehouseReceiptDocumentDetails:clsBaseEntity
{
    [ForeignKey("StorehouseReceipt")]
    public Guid StorehouseReceiptId { get; set; }
    public clsStoreHouseReceipt StorehouseReceipt { get; set; }
    [ForeignKey("DocumentDetails")]
    public Guid DocumentDetailsId { get; set; }
    public clsDocumentDetails DocumentDetails { get; set; }
    //موقع درج  چه ریویو ای در حواله انبار فعال بوده است
    //بعدا برای تاریخچه مورد نیاز است
    //توسط این فیلد مشخص میشود که حواله انبار فعال در موقع درج این رکورد کدام بوده است
    public long StoreHouseReceiptReviewNumber { get; set; }
}

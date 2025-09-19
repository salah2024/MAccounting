using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Document;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.StoreHouseReceipt;

[Table("tblStorehouseReceiptReturnDocumentDetails")]
public class clsStorehouseReceiptReturnDocumentDetails:clsBaseEntity
{
    [ForeignKey("StorehouseReceiptReturn")]
    public Guid StorehouseReceiptReturnId { get; set; }
    public clsStoreHouseReceiptReturn StorehouseReceiptReturn { get; set; }
    [ForeignKey("DocumentDetails")]
    public Guid DocumentDetailsId { get; set; }
    public clsDocumentDetails DocumentDetails { get; set; }
    //موقع درج  چه ریویو ای در فاکتور برگشت از خرید فعال بوده است
    //بعدا برای تاریخچه مورد نیاز است
    //توسط این فیلد مشخص میشود که فاکتور برگشت از خرید فعال در موقع درج این رکورد کدام بوده است
    public long StoreHouseReceiptReturnReviewNumber { get; set; }
}

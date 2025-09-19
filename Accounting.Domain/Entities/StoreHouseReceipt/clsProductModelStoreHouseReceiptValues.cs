using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.StoreHouseReceipt;

[Table("tblProductModelStoreHouseReceiptValues")]
public class clsProductModelStoreHouseReceiptValues : clsBaseEntity
{
    [ForeignKey("ProductModelStoreHouseReceipt")]
    public Guid ProductModelStoreHouseReceiptId { get; set; }
    public clsProductModelStoreHouseReceipt ProductModelStoreHouseReceipt { get;set;}
    [ForeignKey("ProductUnit")]
    public Guid ProductUnitId { get; set; }
    public clsBaseInfo ProductUnit { get; set; }
    public long Count { get; set; }
    //موقع درج  چه ریویو ای در مدل محصول حواله انبار فعال بوده است
    //بعدا برای تاریخچه مورد نیاز است
    //توسط این فیلد مشخص میشود که مدل محصول حواله انبار فعال در موقع درج این رکورد کدام بوده است
    public long ProductModelStoreHouseReceiptReviewNumber { get; set; }

}
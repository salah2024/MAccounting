using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.PropertySubProperty;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.StoreHouseReceipt;

[Table("tblProductModelStoreHouseReceiptPropertySubProperty")]
public class clsProductModelStoreHouseReceiptPropertySubProperty:clsBaseEntity
{
    [ForeignKey("ProductModelStoreHouseReceipt")]
    public Guid ProductModelStoreHouseReceiptId { get; set; }
    public clsProductModelStoreHouseReceipt ProductModelStoreHouseReceipt { get; set; }
    [ForeignKey("PropertySubProperty")]
    public Guid PropertySubPropertyId { get; set; }
    public clsPropertySubProperty PropertySubProperty { get; set; }
    //موقع درج  چه ریویو ای در مدل محصول حواله انبار فعال بوده است
    //بعدا برای تاریخچه مورد نیاز است
    //توسط این فیلد مشخص میشود که مدل محصول حواله انبار فعال در موقع درج این رکورد کدام بوده است
    public long ProductModelStoreHouseReceiptReviewNumber { get; set; }
}
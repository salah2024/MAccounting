using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.StoreHouseReceipt;

////
/// این جدول برای این است که وقتی حواله انبار ویرایش گردید
/// ریویو مدل محصول در موقع ویرایش در این جدول ذخیره گردد
/// بعدا بوسیله عدد ریویو میتوان به مدل محصول فعال در زمان 
/// ویرایش حواله انبار دسترسی داشت
////
[Table("tblStoreHouseReceiptHistoryProductModelSHRReview")]
public class clsStoreHouseReceiptHistoryProductModelSHRReview:clsBaseEntity
{
    [ForeignKey("storeHouseReceiptHistory")]
    public Guid StoreHouseReceiptHistoryId { get; set; }
    public clsStoreHouseReceiptHistory storeHouseReceiptHistory { get; set; }
    [ForeignKey("ProductModelStoreHouseReceipt")]
    public Guid ProductModelStoreHouseReceiptId { get; set; }
    public clsProductModelStoreHouseReceipt ProductModelStoreHouseReceipt { get; set; }
    //ورژن مدل محصول در موقع ویرایش
    public long ProductModelStoreHouseReceiptReview {  get; set; }
}

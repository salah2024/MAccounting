using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.StoreHouseReceipt;

[Table("tblStoreHouseReceiptReturnHistoryProductModelStorHouseReceiptReturnReview")]
////
/// این جدول برای این است که وقتی فاکتور برگشت از خرید ویرایش گردید
/// ریویو مدل محصول در موقع ویرایش در این جدول ذخیره گردد
/// بعدا بوسیله عدد ریویو میتوان به مدل محصول فعال در زمان 
/// ویرایش فاکتور برگشت از خرید دسترسی داشت
////

public class clsStoreHouseReceiptReturnHistoryProductModelStoreHouseReceiptReturnReview:clsBaseEntity
{
    [ForeignKey("StoreHouseReceiptReturnHistory")]
    public Guid StoreHouseReceiptReturnHistoryId { get; set; }
    public clsStoreHouseReceiptReturnHistory StoreHouseReceiptReturnHistory { get; set; }
    [ForeignKey("ProductModelStoreHouseReceiptReturn")]
    public Guid ProductModelStoreHouseReceiptReturnId { get; set; }
    public clsProductModelStoreHouseReceiptReturn ProductModelStoreHouseReceiptReturn { get; set; }
    //ورژن مدل محصول در موقع ویرایش
    public long ProductModelStockSellFactorReturnReview { get; set; }
}

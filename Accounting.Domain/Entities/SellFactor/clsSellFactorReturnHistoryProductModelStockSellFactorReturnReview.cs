using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.SellFactor;

[Table("tblSellFactorReturnHistoryProductModelStockSellFactorReturnReview")]
////
/// این جدول برای این است که وقتی فاکتور برگشت از فروش ویرایش گردید
/// ریویو مدل محصول در موقع ویرایش در این جدول ذخیره گردد
/// بعدا بوسیله عدد ریویو میتوان به مدل محصول فعال در زمان 
/// ویرایش فاکتور برگشت از فروش دسترسی داشت
////

public class clsSellFactorReturnHistoryProductModelStockSellFactorReturnReview: clsBaseEntity
{
    [ForeignKey("SellFactorReturnHistory")]
    public Guid SellFactorReturnHistoryId { get; set; }
    public clsSellFactorReturnHistory SellFactorReturnHistory { get; set; }
    [ForeignKey("ProductModelStockSellFactorReturn")]
    public Guid ProductModelStockSellFactorReturnId { get; set; }
    public clsProductModelStockSellFactorReturn ProductModelStockSellFactorReturn { get; set; }
    //ورژن مدل محصول در موقع ویرایش
    public long ProductModelStockSellFactorReturnReview { get; set; }

}

using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.SellFactor;

[Table("tblSellFactorHistoryProductModelStockSellFactorReview")]
////
/// این جدول برای این است که وقتی فاکتور فروش ویرایش گردید
/// ریویو مدل محصول در موقع ویرایش در این جدول ذخیره گردد
/// بعدا بوسیله عدد ریویو میتوان به مدل محصول فعال در زمان 
/// ویرایش فاکتور فروش دسترسی داشت
////
public class clsSellFactorHistoryProductModelStockSellFactorReview:clsBaseEntity
{
    [ForeignKey("SellFactorHistory")]
    public Guid SellFactorHistoryId { get; set; }
    public clsSellFactorHistory SellFactorHistory { get; set; }
    [ForeignKey("ProductModelStockSellFactor")]
    public Guid ProductModelStockSellFactorId { get; set; }
    public clsProductModelStockSellFactor ProductModelStockSellFactor { get; set; }
    //ورژن مدل محصول در موقع ویرایش
    public long ProductModelStockSellFactorReview { get; set; }
}

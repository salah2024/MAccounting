using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.PropertySubProperty;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.SellFactor;

[Table("tblProductModelSellFactorPropertySubProperty")]
public class clsProductModelSellFactorPropertySubProperty:clsBaseEntity
{
    [ForeignKey("ProductModelSellFactor")]
    public Guid ProductModelSellFactorId { get; set; }
    public clsProductModelStockSellFactor ProductModelSellFactor { get; set; }
    [ForeignKey("PropertySubProperty")]
    public Guid PropertySubPropertyId { get; set; }
    public clsPropertySubProperty PropertySubProperty { get; set; }
    //موقع درج،  چه ریویو ای در مدل محصول فاکتور فروش فعال بوده است
    //بعدا برای تاریخچه مورد نیاز است
    //توسط این فیلد مشخص میشود که مدل محصول فاکتور فروش فعال در موقع درج این رکورد کدام بوده است
    public long ProductModelStockSellFactorReviewNumber { get; set; }

}
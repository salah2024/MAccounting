using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Product;
using Accounting.Domain.Entities.StoreHouseReceipt;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.PropertySubProperty;

[Table("tblPropertySubProperty")]
public class clsPropertySubProperty:clsBaseEntity
{
    [ForeignKey("Property")]
    public Guid PropertyId { get; set; }
    public clsProperty Property { get; set; }
    [ForeignKey("SubProperty")]
    public Guid? SubPropertyId { get; set; }
    public clsSubProperty SubProperty { get; set; }
    public ICollection<clsProductModelPropertySubProperty> ProductModelPropertySubProperties { get; set; }
    public virtual ICollection<clsProductModelStoreHouseReceiptPropertySubProperty> ProductModelStoreHouseReceiptPropertySubProperties { get; set; }
    //public virtual ICollection<clsProductModelSellFactorPropertySubProperty> ProductModelSellFactorPropertySubProperties { get; set; }
    public virtual ICollection<clsProductModelStockPropertySubProperty> ProductModelStockPropertySubProperties { get; set; }
}
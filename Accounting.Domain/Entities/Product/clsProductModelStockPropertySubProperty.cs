using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.PropertySubProperty;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.Product;

[Table("tblProductModelStockPropertySubProperty")]
public class clsProductModelStockPropertySubProperty:clsBaseEntity
{
    [ForeignKey("ProductModelStock")]
    public Guid ProductModelStockId { get; set; }
    public clsProductModelStock ProductModelStock { get; set; }
    [ForeignKey("PropertySubProperty")]
    public Guid PropertySubPropertyId { get; set; }
    public clsPropertySubProperty PropertySubProperty { get; set; }
}
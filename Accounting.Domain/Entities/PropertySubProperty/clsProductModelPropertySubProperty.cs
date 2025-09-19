using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Product;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.PropertySubProperty;

[Table("tblProductModelPropertySubProperty")]
public class clsProductModelPropertySubProperty : clsBaseEntity
{
    [ForeignKey("ProductModel")]
    public Guid ProductModelId { get; set; }
    public virtual clsProductModel ProductModel { get;set;}
    [ForeignKey("PropertySubProperty")]
    public Guid PropertySubPropertyId { get; set; }
    public virtual clsPropertySubProperty PropertySubProperty { get; set; }
    public virtual ICollection<clsProductModelPropertySubPropertySize> ProductModelPropertySubPropertySizes { get; set; }
}
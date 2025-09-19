using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.StoreHouse;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.Product;

[Table("tblProductModelStorehouse")]
public class clsProductModelStorehouse:clsBaseEntity
{
    [ForeignKey("ProductModel")]
    public Guid ProductModelId { get; set; }
    public virtual clsProductModel ProductModel { get; set; }
    [ForeignKey("Storehouse")]
    public Guid StorehouseId { get; set; }
    public virtual clsStorehouse Storehouse { get; set; }
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public bool IsActive { get; set; } = true;
    public virtual ICollection<clsProductModelStorehouseMaxMinAndOrderPoint> ProductModelStorehouseMaxMinAndOrderPoints { get; set; }
}
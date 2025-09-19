using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Product;
using Accounting.Domain.Entities.StoreHouseReceipt;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.StoreHouse;

[Table("tblStorehouse")]
public class clsStorehouse:clsBaseEntity
{
    public string Name { get; set; }
    [ForeignKey("Storehouse")]
    public Guid? ParentId { get; set; }
    public clsStorehouse Storehouse { get; set; }
    public string Code { get;set; }
    public string Description { get; set; }
    public ICollection<clsStorehouse> Children { get; set; }
    public virtual clsStorehouseAddress StorehouseAddress { get; set; }
    public ICollection<clsProductModelStorehouse> ProductModelStorehouses { get; set; }
    public virtual ICollection<clsProductModelStoreHouseReceipt> productModelStoreHouseReceipts { get; set; }
    //public virtual ICollection<clsProductModelSellFactor> ProductModelSellFactors { get; set; }
    public virtual ICollection<clsProductModelStock> ProductModelStocks { get; set; }
    public virtual ICollection<clsStorehouseTranslate> StorehouseTranslates { get; set; }
}
using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Product;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.StoreHouseReceipt;

[Table("tblSellPricesProductModelStock")]
public class clsSellPricesProductModelStock:clsBaseEntity
{
    /// <summary>
    /// Country
    /// Province
    /// City
    /// Area
    /// Route
    /// </summary>
    [ForeignKey("RangesSellPrice")]
    public Guid RangesSellPriceId { get; set; }
    public clsBaseInfo RangesSellPrice { get; set; }
    [ForeignKey("ProductModelStock")]
    public Guid ProductModelStockId { get; set; }
    public clsProductModelStock ProductModelStock { get; set; }
    public Guid? CoPrCiId { get; set; }
    public Guid? AreaId { get; set; }
    public Guid? RouteId { get; set; }
    [Column(TypeName = "decimal(18, 2)")]
    public decimal Price { get; set; }
    /// <summary>
    /// $
    /// Rial
    /// Dinar
    /// Euro
    /// </summary>
    [ForeignKey("CurrencyType")]
    public Guid CurrencyTypeId { get; set; }
    public clsBaseInfo CurrencyType { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public bool IsActive { get; set; } = true;
    // public virtual ICollection<clsSellPricesProductModelPropertySubProperty> SellPricesProductModelPropertySubProperties { get; set; }
}
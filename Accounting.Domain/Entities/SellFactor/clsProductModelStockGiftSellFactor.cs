using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Product;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.SellFactor;

[Table("tblProductModelStockGiftSellFactor")]
public class clsProductModelStockGiftSellFactor : clsBaseEntity
{
    [ForeignKey("SellFactor")]
    public Guid SellFactorId { get; set; }
    public clsSellFactor SellFactor { get; set; }
    [ForeignKey("ProductModelStock")]
    public Guid ProductModelStockId { get; set; }
    public clsProductModelStock ProductModelStock { get; set; }
    /// <summary>
    /// در صورتی که جایزه برای محصولی تعریف شده باشد، این فیلد از والد، یعنی پروداکت مدل استاک اصلی پر میشود
    /// و در صورتی که جایزه برای فاکتور تعریف شده باشد، این فیلد نال پر میشود
    /// </summary>
    [ForeignKey("ParentProductModelStock")]
    public Guid? ParentProductModelStockId { get; set; }
    public clsProductModelStock? ParentProductModelStock { get; set; }
    public long Count { get; set; }
}
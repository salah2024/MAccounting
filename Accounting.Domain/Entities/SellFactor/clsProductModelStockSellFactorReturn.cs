using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Product;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Domain.Entities.SellFactor;

[Table("tblProductModelStockSellFactorReturn")]
public class clsProductModelStockSellFactorReturn : clsBaseEntity
{
    [ForeignKey("SellFactorReturn")]
    public Guid SellFactorReturnId { get; set; }
    public clsSellFactorReturn SellFactorReturn { get; set; }
    [ForeignKey("ProductModelStockSellFactor")]
    public Guid ProductModelStockSellFactorId { get; set; }
    public clsProductModelStockSellFactor ProductModelStockSellFactor { get; set; }
    public long AllCount { get; set; }
    public long ReturnCount { get; set; }
    public long review { get; set; }
    public bool? IsWaste { get; set; }
}

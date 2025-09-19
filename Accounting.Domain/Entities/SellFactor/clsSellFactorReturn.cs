using Accounting.Domain.Entities.Commons;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Domain.Entities.SellFactor;

[Table("tblSellFactorReturn")]
public class clsSellFactorReturn : clsBaseEntity
{
    [ForeignKey("sellFactor")]
    public Guid SellFactorId { get; set; }
    public clsSellFactor sellFactor { get; set; }
    public bool? Confirm { get; set; }
    public long review { get; set; }
    public ICollection<clsProductModelStockSellFactorReturn> productModelStockSellFactorReturns { get; set; }
}

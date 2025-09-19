using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.SellFactor;

[Table("tblSellFactorReturnHistory")]
public class clsSellFactorReturnHistory : clsBaseEntity
{
    [ForeignKey("sellFactorReturn")]
    public Guid SellFactorReturnId { get; set; }
    public clsSellFactorReturn sellFactorReturn { get; set; }
    public bool? Confirm { get; set; }
    public long review { get; set; }
    public virtual ICollection<clsSellFactorReturnHistoryProductModelStockSellFactorReturnReview> SellFactorReturnHistoryProductModelStockSellFactorReturnReviews { get; set; }    
}
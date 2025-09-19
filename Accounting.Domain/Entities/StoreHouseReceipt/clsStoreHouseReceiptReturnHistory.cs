using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.StoreHouseReceipt;
[Table("tblStoreHouseReceiptReturnHistory")]
public class clsStoreHouseReceiptReturnHistory:clsBaseEntity
{
    [ForeignKey("StoreHouseReceiptReturn")]
    public Guid StoreHouseReceiptReturnId { get; set; }
    public clsStoreHouseReceiptReturn StoreHouseReceiptReturn { get; set; }
    public bool? Confirm { get; set; }
    public long review { get; set; }
    public virtual ICollection<clsStoreHouseReceiptReturnHistoryProductModelStoreHouseReceiptReturnReview> StoreHouseReceiptReturnHistoryProductModelStoreHouseReceiptReturnReviews { get; set; }

}

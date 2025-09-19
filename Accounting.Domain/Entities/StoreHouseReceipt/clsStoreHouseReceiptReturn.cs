using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.SellFactor;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Domain.Entities.StoreHouseReceipt;

[Table("tblStoreHouseReceiptReturn")]
public class clsStoreHouseReceiptReturn : clsBaseEntity
{
    [ForeignKey("storeHouseReceipt")]
    public Guid StoreHouseReceiptId { get; set; }
    public clsStoreHouseReceipt storeHouseReceipt { get; set; }
    public bool? Confirm { get; set; }
    public long review { get; set; }
    public ICollection<clsProductModelStoreHouseReceiptReturn> productModelStoreHouseReceiptReturns { get; set; }
}

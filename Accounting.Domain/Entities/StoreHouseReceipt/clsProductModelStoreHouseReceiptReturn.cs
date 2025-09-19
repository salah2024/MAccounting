using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.SellFactor;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Domain.Entities.StoreHouseReceipt;

[Table("tblProductModelStoreHouseReceiptReturn")]
public class clsProductModelStoreHouseReceiptReturn:clsBaseEntity
{
    [ForeignKey("StoreHouseReceiptReturn")]
    public Guid StoreHouseReceiptReturnId { get; set; }
    public clsStoreHouseReceiptReturn StoreHouseReceiptReturn { get; set; }
    [ForeignKey("ProductModelStoreHouseReceipt")]
    public Guid ProductModelStoreHouseReceiptId { get; set; }
    public clsProductModelStoreHouseReceipt ProductModelStoreHouseReceipt { get; set; }
    public long AllCount { get; set; }
    public long ReturnCount { get; set; }
    public long review { get; set; }
}

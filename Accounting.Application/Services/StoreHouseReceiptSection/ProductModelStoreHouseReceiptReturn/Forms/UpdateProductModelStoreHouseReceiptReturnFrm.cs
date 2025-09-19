using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceiptReturn.Forms;

public class UpdateProductModelStoreHouseReceiptReturnFrm
{
    public Guid StoreHouseReceiptId { get; set; }
    public List<UpdateProductModelStoreHouseReceiptForSHRRDto> lstPMSSF { get; set; }
}

public class UpdateProductModelStoreHouseReceiptForSHRRDto
{
    public Guid ProductModelStoreHouseReceiptId { get; set; }
    public long ReturnCount { get; set; }
}

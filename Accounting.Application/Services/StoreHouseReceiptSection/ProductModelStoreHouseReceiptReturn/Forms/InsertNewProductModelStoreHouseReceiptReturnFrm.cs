using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceiptReturn.Forms;

public class InsertNewProductModelStoreHouseReceiptReturnFrm
{
    public Guid StoreHouseReceiptId { get; set; }
    public List<ProductModelStoreHouseReceiptForSHRRDto> lstPMSSR { get; set; }

}

public class ProductModelStoreHouseReceiptForSHRRDto
{
    public Guid ProductModelStoreHouseReceiptId { get; set; }
    public long ReturnCount { get; set; }
}
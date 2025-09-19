using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.SellFactorSection.ProductModelSellFactorReturn.Forms;

public class InsertNewProductModelSellFactorReturnFrm
{
    public Guid SellFactorId { get; set; }
    public List<ProductModelStockSellFactorForSFRDto> lstPMSSF { get; set; }

}

public class ProductModelStockSellFactorForSFRDto
{
    public Guid ProductModelStockSellFactorId { get; set; }
    public long ReturnCount { get; set; }
    public bool? IsWasteWareHouse { get; set; }
}
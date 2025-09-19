using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.SellFactorSection.ProductModelSellFactorReturn.Forms;

public class UpdateProductModelSellFactorReturnFrm
{
    public Guid SellFactorReturnId { get; set; }
    public List<UpdateProductModelStockSellFactorForSFRDto> lstPMSSF { get; set; }
}

public class UpdateProductModelStockSellFactorForSFRDto
{
    public Guid ProductModelStockSellFactorId { get; set; }
    public long ReturnCount { get; set; }
    public bool? IsWasteWareHouse { get; set; }
}

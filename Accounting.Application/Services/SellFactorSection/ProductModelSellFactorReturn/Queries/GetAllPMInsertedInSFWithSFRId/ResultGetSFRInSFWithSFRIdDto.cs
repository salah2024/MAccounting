using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.SellFactorSection.ProductModelSellFactorReturn.Queries.GetAllPMInsertedInSFWithSFRId;

public class ResultGetSFRInSFWithSFRIdDto
{
    public bool? Confirm { get; set; }
    public Guid SellFactorId { get; set; }
    public List<ProductModelInsertedInSFWithSFRIdDto> lstPMIInSFR { get; set; }
}

public class ProductModelInsertedInSFWithSFRIdDto
{
    public string ProductModelShowName { get; set; }
    public Guid ProductModelStockSellFactorId { get; set; }
    public long AllCount { get; set; }
    public long ReturnCount { get; set; }
    public long RemainCount { get; set; }
    public DateTime? ProductDate { get; set; }
    public DateTime? ExpireDate { get; set; }
}

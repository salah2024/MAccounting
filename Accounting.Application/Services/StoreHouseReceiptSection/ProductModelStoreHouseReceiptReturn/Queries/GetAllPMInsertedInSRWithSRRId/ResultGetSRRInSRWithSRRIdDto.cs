using Accounting.Application.Services.SellFactorSection.ProductModelSellFactorReturn.Queries.GetAllPMInsertedInSellFactorReturn;

namespace Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceiptReturn.Queries.GetAllPMInsertedInSRWithSRRId;

public class ResultGetSRRInSRWithSRRIdDto
{
    public bool? Confirm { get; set; }
    public Guid StoreHouseReceiptId { get; set; }
    public List<ProductModelInsertedInSRWithSRRIdDto> lstPMIInSRR { get; set; }
}

public class ProductModelInsertedInSRWithSRRIdDto
{
    public string ProductModelShowName { get; set; }
    public Guid ProductModelStoreHouseReceiptId { get; set; }
    public long AllCount { get; set; }
    public long ReturnCount { get; set; }
    public long RemainCount { get; set; }
    public DateTime? ProductDate { get; set; }
    public DateTime? ExpireDate { get; set; }
    public DateTime InsertDateTime { get; set; }
}

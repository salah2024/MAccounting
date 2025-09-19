namespace Accounting.Application.Services.StoreHouseReceiptSection.SellPricesProductModelReceipt.Queries.GetRangesSellPriceForSPPMRWithParentRange;



public class ResultSellPriceForSPPMRWithParentRangeDto
{
    public Guid RangesSellPriceId { get; set; }
    public List<ObjectsForDropDownSPPMRDto> lstObjects { get; set; }
}
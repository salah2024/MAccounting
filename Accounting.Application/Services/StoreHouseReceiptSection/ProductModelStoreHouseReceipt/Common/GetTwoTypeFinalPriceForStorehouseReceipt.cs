namespace Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Common;

public class GetTwoTypeFinalPriceForStorehouseReceipt
{
    public decimal? FinalPriceWithFactorOff { get; set; }
    public decimal? FinalPriceWithoutFactorOff { get; set; }
    public long AllCount { get; set; }
}

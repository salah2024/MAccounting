namespace Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Forms;

public class UpdateCarryPriceProductModelSHRFrm
{
    public Guid StorehouseReceiptId { get; set; }
    public decimal AllCarryPrice { get; set; }
    public List<CarryPriceProductModelSHR> lstCarryPriceProductModelSHR { get; set; }
}
    
public class CarryPriceProductModelSHR
{
    public Guid ProductModelSHRId { get; set; }
    public decimal? CarryPrice { get; set; } 
}
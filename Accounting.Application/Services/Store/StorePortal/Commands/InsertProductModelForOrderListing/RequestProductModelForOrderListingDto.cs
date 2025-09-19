namespace Accounting.Application.Services.Store.StorePortal.Commands.InsertProductModelForOrderListing;

public partial class InsertProductModelForOrderListingService
{
    public class RequestProductModelForOrderListingDto
    {
        public Guid ProductModelStockId { get; set; }
        //public string ProductModelAdditionalCode { get; set; }
        public long Count { get; set; }
        //public string ProductDate { get; set; }
        //public string ExpireDate { get; set; }
        //public string PMSIds { get; set; }
    }
}
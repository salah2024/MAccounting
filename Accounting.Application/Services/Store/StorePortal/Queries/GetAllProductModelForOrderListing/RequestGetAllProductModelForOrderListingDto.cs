namespace Accounting.Application.Services.Store.StorePortal.Queries.GetAllProductModelForOrderListing;

public class RequestGetAllProductModelForOrderListingDto
{
    public Guid? CategoryId { get; set; }
    //public Guid? ProductId { get; set; }
    public string? BrandId { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public string? Filter { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public bool OnlyAvailable { get; set; }
}

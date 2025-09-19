namespace Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Queries.GetAllProductModelFromProductModelStock;



public class RequestGetAllProductModelFromProductModelStockDto
{
    public Guid? CategoryId { get; set; }
    public Guid? BrandId { get; set; }
    public string? Filter { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}
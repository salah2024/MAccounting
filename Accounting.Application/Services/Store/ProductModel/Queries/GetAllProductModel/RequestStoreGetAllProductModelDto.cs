namespace Accounting.Application.Services.Store.ProductModel.Queries.GetAllProductModel;

public class RequestStoreGetAllProductModelDto
{
    public Guid? UserId { get; set; } 
    public string? CategoryId { get; set; }
    public Guid? ProductId { get; set; }
    public string? BrandId { get; set; }
    public string? GuildId { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public string? Filter { get; set; } 
    public int Page { get; set; }
    public int PageSize { get; set; }
    public bool OnlyAvailable { get; set; }
    public string? LangName { get; set; }
}
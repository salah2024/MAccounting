namespace Accounting.Application.Services.ProductSection.Product.Queries.GetProductWithId;

public class ResultGetProductWithIdDto
{
    public Guid CategoryId { get; set; }
    public string Name { get; set; }
    public string NickName { get; set; }
    public string Description { get; set; }
    public string Code { get; set; }
    public Guid? BrandId { get; set; }
    public List<ProductGuildsForGetProductWithIdDto> lstProductGuilds { get; set; }
}
public class ProductGuildsForGetProductWithIdDto
{
    public Guid GuildId { get; set; }
    public string Name { get; set; }
}
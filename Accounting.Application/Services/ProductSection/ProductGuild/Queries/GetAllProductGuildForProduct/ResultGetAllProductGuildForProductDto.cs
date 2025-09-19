namespace Accounting.Application.Services.ProductSection.ProductGuild.Queries.GetAllProductGuildForProduct;

public partial class GetAllProductGuildForProductService
{
    public class ResultGetAllProductGuildForProductDto
    {
        public Guid GuildId { get; set; }
        public string GuildName { get; set; }
    }
}
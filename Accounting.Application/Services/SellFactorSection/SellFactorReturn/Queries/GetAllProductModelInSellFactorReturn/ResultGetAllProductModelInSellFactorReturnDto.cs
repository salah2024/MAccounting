namespace Accounting.Application.Services.SellFactorSection.SellFactorReturn.Queries.GetAllProductModelInSellFactorReturn;

public class ResultGetAllProductModelInSellFactorReturnDto
{
    public Guid Id { get; set; }
    public long ReturnCount { get; set; }
    public string ProductName { get; set; }
    public string ProductModelName { get; set; }
}

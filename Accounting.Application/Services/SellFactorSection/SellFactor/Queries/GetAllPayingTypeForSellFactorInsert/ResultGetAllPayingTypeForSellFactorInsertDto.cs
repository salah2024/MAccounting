namespace Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetAllPayingTypeForSellFactorInsert;

public class ResultGetAllPayingTypeForSellFactorInsertDto
{
    public Guid PayingTypeId { get; set; }
    public string Name { get; set; }
    public string ShowName { get; set; }
    public string Description { get; set; }
}
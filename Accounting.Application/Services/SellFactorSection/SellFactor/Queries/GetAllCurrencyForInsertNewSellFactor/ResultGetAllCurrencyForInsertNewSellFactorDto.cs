namespace Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetAllCurrencyForInsertNewSellFactor;

public class ResultGetAllCurrencyForInsertNewSellFactorDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public bool Selected { get; set; }
    public int Order { get; set; }
}
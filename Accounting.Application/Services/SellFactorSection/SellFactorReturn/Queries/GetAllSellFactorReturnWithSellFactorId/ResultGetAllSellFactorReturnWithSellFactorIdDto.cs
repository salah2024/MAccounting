namespace Accounting.Application.Services.SellFactorSection.SellFactorReturn.Queries.GetAllSellFactorReturnWithSellFactorId;

public class ResultGetAllSellFactorReturnWithSellFactorIdDto
{
    public Guid Id { get; set; }
    public string SellFactorCode { get; set; }
    public string BuyerName { get; set; }
    public DateTime SellFactorDate { get; set; }
    public bool? Confirm { get; set; }
}

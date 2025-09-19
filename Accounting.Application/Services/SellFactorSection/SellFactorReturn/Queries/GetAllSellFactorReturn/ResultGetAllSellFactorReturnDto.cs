namespace Accounting.Application.Services.SellFactorSection.SellFactorReturn.Queries.GetAllSellFactorReturn;

public class ResultGetAllSellFactorReturnDto
{
    public Guid Id { get; set; }
    public string SellFactorCode { get; set; }
    public string BuyerName { get; set; }
    public DateTime SellFactorDate { get; set; }
    public bool? Confirm { get; set; }
}

namespace Accounting.Application.Services.SellFactorSection.ProductModelSellFactorReturn.Queries.GetAllPMInsertedInSellFactorReturn;

public class ResultGetSFRInSellFactorReturnDto
{
    public bool? Confirm { get; set; }
    public List<ResultGetAllPMInsertedInSellFactorReturnDto> lstPMIInSFR { get; set; }
}

public class ResultGetAllPMInsertedInSellFactorReturnDto
{
    public string ProductModelShowName { get; set; }
    public Guid ProductModelStockSellFactorId { get; set; }
    public long AllCount { get; set; }
    public long ReturnCount { get; set; }
    public long RemainCount { get; set; }
    public DateTime InsertDateTime { get; set; }
    public DateTime? ProductDate { get; set; }
    public DateTime? ExpireDate { get; set; }
}

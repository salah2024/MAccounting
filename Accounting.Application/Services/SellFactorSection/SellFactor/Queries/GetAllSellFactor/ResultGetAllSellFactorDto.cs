namespace Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetAllSellFactor;

public class ResultGetAllSellFactorDto
{
    public string Code { get; set; }
    public Guid SellFactorId { get; set; }
    public DateTime RecieptDate { get; set; }
    public string? UserBuyerName { get; set; }
    public string VisitorName { get; set; }
    public string SellFactorPayingType { get; set; }
    public decimal? FinalPrice { get; set; }
    public decimal? FinalPriceInBaseCurrency { get; set; }
    public decimal? OffOnSellFactor { get; set; }
    public decimal? OffOnSellFactorInBaseCurrency { get; set; }
    public string OffOnSellFactorTypeName { get; set; }
    public string OffOnSellFactorTypeBase { get; set; }
    public long Count { get; set; }
    public List<ProductModelInSellFactorDto> lstPMInSF { get; set; }
    public string ActiveCurrency { get; set; }
    public string State { get; set; }
    public string DocNum { get; set; }
    public bool? Confirm { get; set; }
}
namespace Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Queries.GetAllProductModelInsertedInSellFactor;

public class ResultGetAllPMInsertedInSFDto
{
    public decimal? FinalPrice { get; set; }
    public string? FinalPriceString { get; set; }
    public decimal? FinalPriceInBaseCurrency { get; set; }
    public string? FinalPriceInBaseCurrencyString { get; set; }
    public decimal? FinalPriceWithoutOff { get; set; }
    public string? FinalPriceWithoutOffString { get; set; }
    //public string? FinalPriceWithOff { get; set; }
    public long AllCount { get; set; }
    public string FactorCode { get; set; }
    public string CurrentCurrency { get; set; }
    public DateTime RecieptDate { get; set; }
    public List<AllPMInsertedInSFDto> lstAllProductModel { get; set; }
}

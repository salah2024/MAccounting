namespace Accounting.Application.Services.DocumentSection.AutoDocumenting.Queries.GetAllSellFactorForAutoDoc;

public class ResultGetAllSellFactorForAutoDocDto
{
    public Guid SellFactorId { get; set; }
    public string Code { get; set; }
    public string BuyerName { get; set; }
    public Guid? BuyerId { get; set; }
    public DateTime RecieptDate { get; set; }
    public decimal? FinalPrice { get; set; }
    public decimal? OffOnSellFactor { get; set; }
    public decimal? AllPrice { get; set; }
    public string OffOnSellFactorTypeName { get; set; }
    public decimal? OffSellFactorOnCircular { get; set; }
    public string OffTypeSellFactorOnCircularName { get; set; }
    public string ActiveCurrency { get; set; }
}

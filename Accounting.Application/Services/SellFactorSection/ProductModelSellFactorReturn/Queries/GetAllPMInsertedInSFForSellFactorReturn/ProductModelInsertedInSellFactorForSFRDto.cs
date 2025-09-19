namespace Accounting.Application.Services.SellFactorSection.ProductModelSellFactorReturn.Queries.GetAllPMInsertedInSFForSellFactorReturn;

public class ProductModelInsertedInSellFactorForSFRDto
{
    public Guid Id { get; set; }
    public Guid CategoryId { get; set; }
    public string CategoryName { get; set; }
    public Guid ProductModelStockId { get; set; }
    public string ProductModelShowName { get; set; }
    public string StorehouseName { get; set; }
    public DateTime? ProductDate { get; set; }
    public DateTime? ExpireDate { get; set; }
    public long Count { get; set; }
    public long RemainCount { get; set; }
    public bool HasTaxAndToll { get; set; }
    public decimal Off { get; set; }
    public string OffTypeName { get; set; }
    public decimal VisitorPoorsant { get; set; }
    public string VisitorPoorsantTypeName { get; set; }
    public decimal SellPrice { get; set; }
    public decimal? FinalPrice { get; set; }
    //public List<GetAllPMInsertedInSFPSIdsForSFDto> lstPropertySubPropertyIds { get; set; }
    //public List<GetAllPMInsertedInSFPSStringForSFDto> lstPropertySubPropertyNames { get; set; }
}

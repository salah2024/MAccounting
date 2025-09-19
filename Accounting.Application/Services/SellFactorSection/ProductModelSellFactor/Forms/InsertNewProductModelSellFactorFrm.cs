namespace Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Forms;

public class InsertNewProductModelSellFactorFrm
{
    public Guid SellFactorId { get; set; }
    public Guid ProductModelStockId { get; set; }
    public Decimal Off { get; set; }
    public Guid OffTypeId { get; set; }
    public decimal SellPrice { get; set; }
    public decimal VisitorPoorsant { get; set; }
    public Guid VisitorPoorsantTypeId { get; set; }
    //public List<RequestCountProductForInsertNewProductModelSellFactorDto> LstCount { get; set; }
    public long Count { get; set; }
    public bool HasTaxAndToll { get; set; }
    public Guid OtherCurrencyId { get; set; }
    //public Guid StorehouseId { get; set; }
    //public string PropertySubPropertyId { get; set; }
    //public List<PropertySubPropertyIdsForPMSFDto> lstPropertySubPropertyIdsForPMSF { get; set; }
    //public List<Guid> lstPropertySubPropertyIdsForPMSF { get; set; }
    //public DateTime ExpireDate { get; set; }
    //public DateTime ProductionDate { get; set; }
}
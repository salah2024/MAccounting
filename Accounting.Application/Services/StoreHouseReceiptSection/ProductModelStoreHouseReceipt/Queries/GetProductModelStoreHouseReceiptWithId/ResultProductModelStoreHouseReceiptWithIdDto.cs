namespace Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetProductModelStoreHouseReceiptWithId;



public class ResultProductModelStoreHouseReceiptWithIdDto
{
    public Guid CategoryId { get; set; }
    public Guid ProductId { get; set; }
    public Guid ProductModelId { get; set; }
    public DateTime? ProductionDate { get; set; }
    public DateTime? ExpireDate { get; set; }
    public bool? HasTaxAndToll { get; set; }
    public decimal? TaxValue { get; set; }
    public decimal? TaxValueInBaseCurrency { get; set; }
    public decimal? TollValue { get; set; }
    public decimal? TollValueInBaseCurrency { get; set; }
    public Guid? TaxAndTollValueType { get; set; }
    public decimal? Off { get; set; }
    public decimal? OffInBaseCurrency { get; set; }
    public Guid? OffTypeId { get; set; }
    public decimal? BuyPrice { get; set; }
    public decimal? BuyPriceInBaseCurrency { get; set; }
    public decimal? CarryPrice { get; set; }
    public decimal? CarryPriceInBaseCurrency { get; set; }
    public string? BN { get; set; }
    public Guid StorehouseId { get; set; }
    public decimal MainSellPrice { get; set; }
    public decimal MainSellPriceInBaseCurrency { get; set; }
    public long AllCount { get; set; }
    public string productName { get; set; }
    public string productModelName { get; set; }
    public List<ValuesForPMSHRWithId> lstValues { get; set; }
    public List<PropertySubPropertyForPMSHRWithIdDto> lstPropertySubProperties { get; set; }
}
public class ValuesForPMSHRWithId
{
    public long Count { get; set; }
    public Guid ProductUnitId { get; set; }
}

public class PropertySubPropertyForPMSHRWithIdDto
{
    public Guid PropertyId { get; set; }
    public Guid? SubPropertyId { get; set; }
}
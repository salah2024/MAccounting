namespace Accounting.Application.Services.StoreHouseReceiptSection.Common;

public class CalculateTollAndTaxForProductModelStoreHouseReceiptDto
{
    public decimal? BuyPrice { get; set; }
    public bool? HasTaxAndToll { get; set; }
    public decimal? TollValue { get; set; }
    public decimal? TaxValue { get; set; }
    public string TaxAndTollTypeName { get; set; }
    public bool? blnAnswerBool { get; set; }
    public decimal? Off { get; set; }
    public string OffTypeName { get; set; } = "";
    public decimal? OffOnCircular { get; set; }
    public string OffTypeOnCircularName { get; set; } = "";
    public long Count { get; set; }
}

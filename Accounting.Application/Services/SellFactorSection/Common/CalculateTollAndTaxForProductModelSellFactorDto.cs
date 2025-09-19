namespace Accounting.Application.Services.SellFactorSection.Common;

public class CalculateTollAndTaxForProductModelSellFactorDto
{
    public decimal? SellPrice { get; set; }
    public bool? HasTaxAndToll { get; set; }
    public bool? blnAnswerBool { get; set; }
    //public decimal? CarryPrice { get; set; }
    public decimal? Off { get; set; }
    public string OffTypeName { get; set; } = "";
    public decimal? OffOnCircular { get; set; }
    public string OffTypeOnCircularName { get; set; } = "";
    public long Count { get; set; }
}

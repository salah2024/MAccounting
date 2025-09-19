namespace Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetSellFactorWithDetails;

public class PayingTypeMixedForGetSellFactorWithDetailsDto
{
    public Guid PayingTypeId { get; set; }
    public Guid SellFactorPayingTypeMixedId { get; set; }
    public string PayingTypeName { get; set; }
    public decimal ValuePrice { get; set; }
    public decimal ValuePriceInBaseCurrency { get; set; }
    /// <summary>
    /// شماره پیگیری رسید
    /// </summary>
    public string? NumOfDoc { get; set; }
    public List<AHSFPTMForGetSellFactorWithDetailsDto> lstAHSFPM { get; set; }
    public List<PTMChequePaperForGetSellFactorWithDetailsDto>? lstPayingTypeMixChequePaper { get; set; }
}
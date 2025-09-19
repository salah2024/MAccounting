namespace Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetSellFactorWithId;

public class PayingTypeMixedForGetSellFactorWithIdDto
{
    public Guid PayingTypeId { get; set; }
    public Guid SellFactorPayingTypeMixedId { get; set; }
    public string PayingTypeName { get; set; }
    public decimal ValuePrice { get; set; }
    /// <summary>
    /// شماره پیگیری رسید
    /// </summary>
    public string? NumOfDoc { get; set; }
    public List<AHSFPTMForGetSellFactorWithIdDto> lstAHSFPM { get; set; }
    public List<PTMChequePaperForGetSellFactorWithIdDto>? lstPayingTypeMixChequePaper { get; set; }
}
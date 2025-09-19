namespace Accounting.Application.Services.SellFactorSection.SellFactor.Reports.ReportSellFactor;

public class ReportAccountingHeadForSellFactorForPayingTypeMixDto
{
    public Guid SellFactorPayingTypeMixedId { get; set; }
    public string AccountingHeadName { get; set; }
    public string QuestionSettingName { get; set; }
    public string Abbreviation { get; set; }
    public string PayingTypeName { get; set; }
    public string NumOfDoc { get; set; }
    public decimal? ValuePrice { get; set; }
}

namespace Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetAccountingHeadDefaultForSellFactor;

public class ResultGetAccountingHeadDefaultForSellFactorDto
{
    public Guid AccountingHeadId { get; set; }
    public Guid QuestionSettingId { get; set; }
    public string QuestionSetting { get; set; }
    public string Abbreviation { get; set; }
    public bool IsActive { get; set; }
    public bool IsPerson { get; set; }
}
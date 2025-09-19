namespace Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetSellFactorWithId;

public class AHSFPTMForGetSellFactorWithIdDto
{
    public Guid AccountingHeadId { get; set; }
    public Guid QuestionSettingId { get; set; }
    public Guid? UserId { get; set; }
    public string Abbreviation { get; set; }
}
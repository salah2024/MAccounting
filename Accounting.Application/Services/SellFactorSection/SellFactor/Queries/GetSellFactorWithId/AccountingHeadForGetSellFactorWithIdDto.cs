namespace Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetSellFactorWithId;

public class AccountingHeadForGetSellFactorWithIdDto
{
    public Guid AccountingHeadId { get; set; }
    public Guid QuestionSettingId { get; set; }
    public Guid? UserId { get; set; }
    public string Abbreviation { get; set; }
    public bool IsPerson { get; set; }
}
using Accounting.Domain.Entities.AccountingHead;

namespace Accounting.Application.Services.SellFactorSection.SellFactor.Forms;

public class AccountingHeadForSellFactorUSFDto
{
    public Guid AccountingHeadId { get; set; }
    public Guid QuestionSettingId { get; set; }
    public Guid? UserId { get; set; }
}
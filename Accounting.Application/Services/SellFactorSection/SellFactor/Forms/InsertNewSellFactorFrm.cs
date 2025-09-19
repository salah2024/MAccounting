using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.SellFactorSection.SellFactor.Forms;

public class InsertNewSellFactorFrm
{
    [RegularExpression("^[0-9]*$", ErrorMessage = "The code entered is not valid")]
    public string Code { get; set; }
    public DateTime ReceiptDate { get; set; }
    public Guid BuyerId { get; set; }
    public decimal OffOnSellFactor { get; set; }
    public Guid OffOnSellFactorTypeId { get; set; }
    public Guid SellFactorPayingTypeId { get; set; }
    public Guid SellFactorTypeId { get; set; }
    public long DocumentNumber { get; set; }
    public Guid? OtherCurrencyTypeId { get; set; }
    public Guid? VisitorToSellFactorId { get; set; }
    public AddRequesterAndReceiverToSellFactorDto? AddRequesterAndReceiverToSellFactor { get; set; }
    public List<PayingTypeMixedForSellFactorInsertDto>? LstPayingTypeMixedForSellFactorInsert { get; set; }
    public List<AccountingHeadForSellFactorDto>? lstAccountingHeadForSellFactor { get; set; }
    public List<SellFactorChequePaperDto>? lstSellFactorChequePaper { get; set; }
}

public class SellFactorChequePaperDto
{
    public string BackNumber { get; set; }
    public decimal Value { get; set; }
    public string SerialNumber { get; set; }
    public Guid UserId { get; set; }
    public string OwnerCheque { get; set; }
    public Guid BankId { get; set; }
    public string BranchName { get; set; }
    public string AccountNum { get; set; }
    public DateTime IssuanceDate { get; set; }
    public DateTime DueDate { get; set; }
    public string Description { get; set; }
}

public class AccountingHeadForSellFactorDto
{
    public Guid AccountingHeadId { get; set; }
    public Guid QuestionSettingId { get; set; }
}
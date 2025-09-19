using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Commands.UpdateStoreHouseReceipt;

public class PayingTypeMixedForUpdateDto
{
    public Guid PayingTypeId { get; set; }
    public decimal ValuePrice { get; set; }
    [RegularExpression("^[0-9]*$", ErrorMessage = "The code entered is not valid")]
    /// <summary>
    /// شماره پیگیری رسید
    /// </summary>
    public string? NumOfDoc { get; set; }
    public List<AccountingHeadStoreHouseReceiptPayingTypeMixedForUpdateDto> lstAHSHRPM { get; set; }
    public List<PayingTypeMixedDocsForUpdateDto>? lstPTMDocs { get; set; }
    public List<InsertPayingTypeMixedChequePaperForUpdateDto>? lstPayingTypeMixChequePaper { get; set; }
}

public class InsertPayingTypeMixedChequePaperForUpdateDto
{
    public Guid ChequePaperId { get; set; }
    public decimal Value { get; set; }
    public DateTime IssuanceDate { get; set; }
    public DateTime DueDate { get; set; }
    public bool IsChequeOfDay { get; set; }
}

public class PayingTypeMixedDocsForUpdateDto
{
    public string DocName { get; set; }
    public decimal DocNum { get; set; }
    public DateTime DocDate { get; set; }
    public string Description { get; set; }
    public Guid DocTypeId { get; set; }
}

public class AccountingHeadStoreHouseReceiptPayingTypeMixedForUpdateDto
{
    public Guid AccountingHeadId { get; set; }
    public Guid QuestionSettingId { get; set; }
}
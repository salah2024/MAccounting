using Accounting.Application.Services.DocumentSection.AutoDocumenting.Commands.InsertAutoDoc;

namespace Accounting.Application.Services.DocumentSection.AutoDocumenting.Forms;

public class InsertAutoDocFrm
{
    public long? Number { get; set; }
    public DateTime Date { get; set; }
    public Guid TypeId { get; set; }
    public Guid? CashBoxId { get; set; }
    public Guid? BankId { get; set; }
    public Guid? AccountId1 { get; set; }
    public Guid? AccountId2 { get; set; }
    public Guid? UserId { get; set; }
    public decimal Value { get; set; }
    public decimal? BankFeeValue { get; set; }
    public decimal? Off { get; set; }
    public string Description { get; set; }
    /// <summary>
    /// اگر ترو(True)
    /// باشد یعنی صندوق 
    /// اگر فالس باشد یعنی بانک 
    /// </summary>
    public bool? CashBoxOrBankOrCheque { get; set; }
    public string? FactorCode { get; set; }
    public List<AutoDocChequePaperDto>? lstAutoDocChequePaper { get; set; }
}

namespace Accounting.Application.Services.BankAndChequeSection.BankAccount.Queries.GetBankAccountWithId;

public class ResultGetBankAccountWithIdDto
{
		
    public Guid BranchBankId { get; set; }
    public Guid BankId { get; set; }
    public string AccountNumber { get; set; }
    public DateTime StartDate { get; set; }
    public bool IsActive { get; set; }
    public Guid AccountTypeId { get; set; }
    public decimal Benefit { get; set; }
}
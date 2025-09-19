namespace Accounting.Application.Services.BankAndChequeSection.BankAccount.Queries.GetAllBankAccount;

public class ResultGetAllBankAccountDto
{
    public Guid BankAccountId { get; set; }
    public Guid BranchBankId { get; set; }
    public string AccountNumber { get; set; }
    public string BranchBankName { get; set; }
    public Guid BankId { get; set; }
    public string BankName { get; set; }
    public DateTime StartDate { get; set; }
    public bool IsActive { get; set; }
    public Guid AccountTypeId { get; set; }
    public string AccountTypeName { get; set; }
    public decimal Benefit { get; set; }
}
namespace Accounting.Application.Services.BankAndChequeSection.BankAccount.Queries.GetBankBranchesWithBankId;

public class ResultGetBankBranchesWithBankIdDto
{
		
    public Guid BranchBankId { get; set; }
    public string BranchName { get; set; }
    public Guid BankId { get; set; }
    public string Address { get; set; }
    public string Tel { get; set; }
    public string Code { get; set; }
}
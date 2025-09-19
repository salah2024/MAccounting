namespace Accounting.Application.Services.BankAndChequeSection.BranchBank.Queries.GetBranchBankWithId;

public class ResultGetBranchBankWithIdDto
{
		
    public string BranchName { get; set; }
    public Guid BankId { get; set; }
    public string Address { get; set; }
    public string Tel { get; set; }
    public string Code { get; set; }
}
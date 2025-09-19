namespace Accounting.Application.Services.BankAndChequeSection.Bank.Queries.GetBankBranchesWithId;

public class ResultGetBankBranchesWithIdDto
{
		
    public Guid BankId { get; set; }
    public string BankName { get; set; }
    public string Address { get; set; }
    public string Description { get; set; }
    public List<BranchBankDto> LstBranchBank { get; set; }
}
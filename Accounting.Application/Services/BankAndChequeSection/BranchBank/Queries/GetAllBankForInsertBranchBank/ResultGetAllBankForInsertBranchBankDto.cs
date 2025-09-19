namespace Accounting.Application.Services.BankAndChequeSection.BranchBank.Queries.GetAllBankForInsertBranchBank;

public class ResultGetAllBankForInsertBranchBankDto
{
    public Guid BankId { get; set; }
    public string BankName { get; set; }
    public string Address { get; set; }
    public string Description { get; set; }
}
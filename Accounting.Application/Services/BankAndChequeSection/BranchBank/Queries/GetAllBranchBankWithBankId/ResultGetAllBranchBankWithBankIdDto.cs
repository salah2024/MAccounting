namespace Accounting.Application.Services.BankAndChequeSection.BranchBank.Queries.GetAllBranchBankWithBankId;

public class ResultGetAllBranchBankWithBankIdDto
{
    public Guid BranchBankId { get; set; }
    public string BranchName { get; set; }
    public string Address { get; set; }
    public string Tel { get; set; }
    public string Code { get; set; }
}
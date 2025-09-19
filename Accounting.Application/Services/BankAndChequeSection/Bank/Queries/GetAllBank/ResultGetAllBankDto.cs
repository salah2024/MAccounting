namespace Accounting.Application.Services.BankAndChequeSection.Bank.Queries.GetAllBank;

public class ResultGetAllBankDto
{
    public Guid   Id { get; set; }
    public string BankName { get; set; }
    public string Address { get; set; }
    public string Description { get; set; }
}
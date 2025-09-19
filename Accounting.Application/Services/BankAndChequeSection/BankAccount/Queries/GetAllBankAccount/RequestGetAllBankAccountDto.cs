using Accounting.Common.Dto;

namespace Accounting.Application.Services.BankAndChequeSection.BankAccount.Queries.GetAllBankAccount;

public class RequestGetAllBankAccountDto
{
    public Guid? BankId { get; set; }
    public Guid? BranchBankId { get; set; }
    public ParameterForFilterSearchDto parameterAndSearchValue { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}
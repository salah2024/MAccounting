using Accounting.Common.Dto;

namespace Accounting.Application.Services.BankAndChequeSection.Bank.Queries.GetAllBank;

public class RequestGetAllBankDto
{
    public ParameterForFilterSearchDto parameterAndSearchValue { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}
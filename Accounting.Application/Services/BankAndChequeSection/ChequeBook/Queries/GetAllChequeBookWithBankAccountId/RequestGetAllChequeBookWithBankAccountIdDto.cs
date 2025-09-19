using Accounting.Common.Dto;

namespace Accounting.Application.Services.BankAndChequeSection.ChequeBook.Queries.GetAllChequeBookWithBankAccountId;

public class RequestGetAllChequeBookWithBankAccountIdDto
{
    public Guid BankAccountId { get; set; }

    public ParameterForFilterSearchDto parameterAndSearchValue { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }

}
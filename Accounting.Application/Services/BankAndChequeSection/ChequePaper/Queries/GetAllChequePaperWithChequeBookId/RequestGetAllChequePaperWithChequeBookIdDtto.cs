using Accounting.Common.Dto;

namespace Accounting.Application.Services.BankAndChequeSection.ChequePaper.Queries.GetAllChequePaperWithChequeBookId;

public class RequestGetAllChequePaperWithChequeBookIdDtto
{
    public Guid ChequeBookId { get; set; }
    public ParameterForFilterSearchDto parameterAndSearchValue { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}
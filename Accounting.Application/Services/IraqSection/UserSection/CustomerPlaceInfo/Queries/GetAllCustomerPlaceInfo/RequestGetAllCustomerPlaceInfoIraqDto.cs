using Accounting.Common.Dto;

namespace Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetAllCustomerPlaceInfo;

public class RequestGetAllCustomerPlaceInfoIraqDto
{
    public Guid UserId { get; set; }
    public ParameterForFilterSearchDto parameterAndSearchValue { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }

}
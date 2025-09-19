using Accounting.Common.Dto;

namespace Accounting.Application.Services.CustomerSection.Customer.Queries.GetAllCustomers;

public class RequestGetAllCustomersDto
{
    public Guid? CustomerId { get; set; } = null;
    public ParameterForFilterSearchDto parameterAndSearchValue { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}
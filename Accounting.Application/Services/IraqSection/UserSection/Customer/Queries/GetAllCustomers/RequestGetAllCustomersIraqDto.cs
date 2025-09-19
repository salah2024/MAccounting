using Accounting.Common.Dto;

namespace Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetAllCustomers;

public class RequestGetAllCustomersIraqDto
{
    public Guid? CustomerId { get; set; } = null;
    public ParameterForFilterSearchDto parameterAndSearchValue { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}
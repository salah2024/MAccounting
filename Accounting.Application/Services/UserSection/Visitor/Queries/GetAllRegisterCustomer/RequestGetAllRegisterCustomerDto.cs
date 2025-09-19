namespace Accounting.Application.Services.UserSection.Visitor.Queries.GetAllRegisterCustomer;

public class RequestGetAllRegisterCustomerDto
{
    //public ParameterForFilterSearchDto parameterAndSearchValue { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public Guid VisitorId { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
}
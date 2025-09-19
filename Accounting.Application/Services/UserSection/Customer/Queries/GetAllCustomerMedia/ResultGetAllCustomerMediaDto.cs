namespace Accounting.Application.Services.UserSection.Customer.Queries.GetAllCustomerMedia;

public class ResultGetAllCustomerMediaDto
{
    public Guid CustomerId { get; set; }
    public Guid MediaId { get; set; }
    public string FilePath { get; set; }
    public string FileName { get; set; }
    public string MediaTypeName { get; set; }
    public int Order { get; set; }
}
namespace Accounting.Application.Services.DocumentSection.Reports.Persons.Queries.GetAllPersonsAccount;

public class RequestGetAllPersonsAccountDto
{
    public Guid UserId { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public bool IsViewDetails { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}

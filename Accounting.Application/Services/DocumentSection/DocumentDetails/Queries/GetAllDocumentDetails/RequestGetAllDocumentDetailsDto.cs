namespace Accounting.Application.Services.DocumentSection.DocumentDetails.Queries.GetAllDocumentDetails;

public class RequestGetAllDocumentDetailsDto
{
    public Guid DocumentId { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}
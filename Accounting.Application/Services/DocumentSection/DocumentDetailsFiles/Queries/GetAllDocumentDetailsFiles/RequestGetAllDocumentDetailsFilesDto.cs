namespace Accounting.Application.Services.DocumentSection.DocumentDetailsFiles.Queries.GetAllDocumentDetailsFiles;

public class RequestGetAllDocumentDetailsFilesDto
{
    public Guid DocumentDetailsId { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}
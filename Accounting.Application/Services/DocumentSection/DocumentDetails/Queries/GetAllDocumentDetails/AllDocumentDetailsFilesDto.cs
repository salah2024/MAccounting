namespace Accounting.Application.Services.DocumentSection.DocumentDetails.Queries.GetAllDocumentDetails;

public class AllDocumentDetailsFilesDto
{
    public Guid DocumentDetailsFilesId { get; set; }
    public int FileNum { get; set; }
    public string FileName { get; set; }
    public string DocNum { get; set; }
    public DateTime DocDate { get; set; } 
}
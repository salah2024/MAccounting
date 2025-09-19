namespace Accounting.Application.Services.DocumentSection.DocumentDetailsFiles.Queries.GetAllDocumentDetailsFiles;

public class ResultGetAllDocumentDetailsFilesDto
{
    public Guid Id { get; set; }
    public int FileNum { get; set; }
    public string FileName { get; set; }
    public string FilePath { get; set; }
    public string DocNum { get; set; }
    public DateTime DocDate { get; set; }
    public Guid MediaId { get; set; }
    public string MediaTypeName { get; set; }
}
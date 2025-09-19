using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.DocumentSection.DocumentDetailsFiles.Forms;

public class NewDocumentDetailsFilesFrm
{
    public Guid DocumentId { get; set; }
    public Guid DocumentDetailsId { get; set; }
    public string FileName { get; set; }
    public string FileNum { get; set; }
    public DateTime DocDate { get; set; }
    public string Description { get; set; }
    public List<IFormFile> File { get; set; }
}
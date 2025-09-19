using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.DocumentSection.DocumentDetailsFiles.Forms;

public class UpdateDocumentDetailsFilesFrm
{
    public Guid DocumentDetailsFilesId { get; set; }
    public string DocNum { get; set; }
    public DateTime DocDate { get; set; }
    public IFormFile File { get; set; }

}
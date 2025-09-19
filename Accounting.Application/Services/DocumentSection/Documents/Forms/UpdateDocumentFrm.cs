namespace Accounting.Application.Services.DocumentSection.Documents.Forms;

public class UpdateDocumentFrm
{
    public Guid DocumentId { get; set; }
    public long Number { get; set; }
    public string? Comment { get; set; }
    public DateTime Date { get; set; }
    public Guid? OtherCurrencyTypeId { get; set; }
}
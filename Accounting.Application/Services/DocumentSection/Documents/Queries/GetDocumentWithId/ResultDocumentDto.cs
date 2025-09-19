namespace Accounting.Application.Services.DocumentSection.Documents.Queries.GetDocumentWithId;

public class ResultDocumentDto
{
    public decimal Number { get; set; }
    public DateTime Date { get; set; }
    public string Comment { get; set; }
    public Guid? OtherCurrencyTypeId { get; set; }
}
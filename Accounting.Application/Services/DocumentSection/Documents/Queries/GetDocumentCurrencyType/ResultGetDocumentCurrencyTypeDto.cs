namespace Accounting.Application.Services.DocumentSection.Document.Queries.GetDocumentCurrencyType;



public class ResultGetDocumentCurrencyTypeDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string ShowName { get; set; }
    public bool Selected { get; set; }
    public int Order { get; set; }
}
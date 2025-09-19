namespace Accounting.Application.Services.DocumentSection.DocumentDetails.Queries.GetDocumentDetailsCurrencyType;



public class ResultGetDocumentDetailsCurrencyTypeDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string ShowName { get; set; }
    public bool Selected { get; set; }
    public int Order { get; set; }
}
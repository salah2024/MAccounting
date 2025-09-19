namespace Accounting.Application.Services.DocumentSection.AutoDocumenting.Queries.GetAllAutoDocumentingType;

public class ResultGetAutoDocumentingTypeDto
{
    public Guid Id { get; set; }
    public string BaseName { get; set; }
    public string Name { get; set; }
    public int Order { get; set; }
}

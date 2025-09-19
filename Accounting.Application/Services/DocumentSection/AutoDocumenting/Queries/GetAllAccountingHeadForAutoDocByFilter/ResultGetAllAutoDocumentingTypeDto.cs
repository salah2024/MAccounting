namespace Accounting.Application.Services.DocumentSection.AutoDocumenting.Queries.GetAllAccountingHeadForAutoDocByFilter;

public class ResultGetAllAutoDocumentingTypeDto
{
    public Guid Id { get; set; }
    public Guid? ParentId { get; set; }
    public string Name { get; set; }
    public string Code { get; set; }
    public bool IsNode { get; set; }
}

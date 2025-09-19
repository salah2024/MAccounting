namespace Accounting.Application.Services.DocumentSection.DocumentDetails.Queries.GetAllDocumentDetails;

public class AllAccountingHeadForDDDto
{
    public Guid Id { get; set; }
    public Guid? ParentId { get; set; }
    public string Name { get; set; }
    public string Code { get; set; }
}
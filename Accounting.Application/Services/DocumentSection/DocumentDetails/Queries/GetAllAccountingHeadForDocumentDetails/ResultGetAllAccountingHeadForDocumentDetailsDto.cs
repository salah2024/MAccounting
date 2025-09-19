namespace Accounting.Application.Services.DocumentSection.DocumentDetails.Queries.GetAllAccountingHeadForDocumentDetails;



public class ResultGetAllAccountingHeadForDocumentDetailsDto
{
    public Guid Id { get; set; }
    public Guid? ParentId { get; set; }
    public string Name { get; set; }
    public string Code { get; set; }
    public bool IsPerson { get; set; }
    public bool IsNode { get; set; }
}
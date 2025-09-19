namespace Accounting.Application.Services.DocumentSection.DocumentDetails.Queries.GetAllUserGroupSelectedInAccountingHeadUserGroupForDocumentDetails;



public class ResultGetAllUserGroupSelectedInAccountingHeadUserGroupForDocumentDetailsDto
{
    public Guid Id { get; set; }
    public Guid? ParentId { get; set; }
    public string Name { get; set; }
    public bool IsUser { get; set; }
    public List<Guid> lstGroups { get; set; }
}
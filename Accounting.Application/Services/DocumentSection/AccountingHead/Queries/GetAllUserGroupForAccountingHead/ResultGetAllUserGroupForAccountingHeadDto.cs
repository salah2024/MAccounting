namespace Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetAllUserGroupWithSelectedForAccountingHead;



public class ResultGetAllUserGroupForAccountingHeadDto
{
    public string Name { get; set; }
    public Guid UserGroupId { get; set; }
    public Guid? ParentId { get; set; }
}
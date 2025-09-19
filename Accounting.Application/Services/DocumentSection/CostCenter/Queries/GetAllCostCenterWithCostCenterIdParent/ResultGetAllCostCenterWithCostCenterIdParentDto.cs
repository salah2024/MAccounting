namespace Accounting.Application.Services.DocumentSection.CostCenter.Queries.GetAllCostCenterWithCostCenterIdForDocumentDetails;



public class ResultGetAllCostCenterWithCostCenterIdParentDto
{
    public Guid CostCenterMainParentId { get; set; }
    public Guid Id { get; set; }
    public Guid? ParentId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string Code { get; set; }
    public bool IsNode { get; set; }
}
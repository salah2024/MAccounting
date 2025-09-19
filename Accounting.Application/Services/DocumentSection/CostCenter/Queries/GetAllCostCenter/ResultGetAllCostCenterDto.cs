namespace Accounting.Application.Services.DocumentSection.CostCenter.Queries.GetAllCostCenter;

public class ResultGetAllCostCenterDto
{
    public Guid Id { get; set; }
    public Guid? ParentId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string Code { get; set; }

}
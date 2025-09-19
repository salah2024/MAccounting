namespace Accounting.Application.Services.DocumentSection.CostCenter.Queries.GetCostCenterWithId;

public class ResultCostCenterDto
{
    public string Code { get; set; }
    public Guid? ParentId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }

}
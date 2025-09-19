namespace Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetAllCostCenterGroupForAccountingHead;

public class ResultGetAllCostCenterGroupForAccountingHeadDto
{
    public Guid CostCenterId { get; set; }
    public Guid? CostCenterParentId { get; set; }
    public string CostCenterName { get; set; }
}
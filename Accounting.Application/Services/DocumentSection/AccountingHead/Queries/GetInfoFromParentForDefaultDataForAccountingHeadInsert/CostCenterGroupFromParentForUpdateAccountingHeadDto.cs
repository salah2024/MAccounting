namespace Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetInfoFromParentForDefaultDataForAccountingHeadInsert;



public class CostCenterGroupFromParentForUpdateAccountingHeadDto
{
    public Guid CostCenterGroupId { get; set; }
    public Guid MainCostCenterId { get; set; }
    public string CostCenterName { get; set; }
}
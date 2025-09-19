namespace Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetAccountingHeadWithId;

public class ResultCostCenterGroupSelectedForAccountingHeadWithIdDto
{
    public Guid CostCenterId { get; set; }
    public Guid MainCostCenterId { get; set; }
    public string CostCenterName { get; set; }
}
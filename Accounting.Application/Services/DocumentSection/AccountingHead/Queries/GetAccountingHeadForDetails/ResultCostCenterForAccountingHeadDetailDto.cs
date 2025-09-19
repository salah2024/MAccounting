namespace Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetAccountingHeadForDetails;

public class ResultCostCenterForAccountingHeadDetailDto
{
    public Guid CostCenterId { get; set; }
    public Guid MainCostCenterId { get; set; }
    public string CostCenterName { get; set; }
}
namespace Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetAccountingHeadWithId;

public class ResultCostCenterForAccountingHeadWithIdDto
{
    public Guid CostCenterId { get; set; }
    public string CostCenterName { get; set; }

    public List<ResultCostCenterGroupSelectedForAccountingHeadWithIdDto>  LstCostCenterGroupSelectedForAccountingHead  { get; set; }
}
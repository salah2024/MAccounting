namespace Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetAllCostCenterGroupSelectedForAccountingHead;



public class RequestGetAllCostCenterGroupSelectedForAccountingHeadDto
{
    public Guid AccountingHeadId { get; set; }
    public Guid CostCenterId { get; set; }
}
namespace Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetInfoFromParentForDefaultDataForAccountingHeadInsert;



public class CostCenterFromParentForUpdateAccountingHeadDto
{
    public Guid CostCenterId { get; set; }
    public string CostCenterName { get; set; }
    public List<CostCenterGroupFromParentForUpdateAccountingHeadDto> lstCenterGroupForUpdateAccountingHead { get; set; }
}
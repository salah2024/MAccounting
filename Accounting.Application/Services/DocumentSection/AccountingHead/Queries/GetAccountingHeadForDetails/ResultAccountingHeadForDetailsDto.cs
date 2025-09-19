namespace Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetAccountingHeadForDetails;

public class ResultAccountingHeadForDetailsDto
{
    public string Name { get; set; }
    public string Description { get; set; }
    public string DisplayName { get; set; }
    public string Color { get; set; }
    public string Code { get; set; }
    public string NatureText { get; set; }
    public string QuickCode { get; set; }
    public string IsPersonText { get; set; }
    public string IsHasChildText { get; set; }
    public string IsHasActionToChildText { get; set; }
    public string UseBuyAndSellText { get; set; }
    public string IsCommercialText { get; set; }
    public List<ResultCostCenterForAccountingHeadDetailDto> LstCostCenterForAccountingHead { get; set; }
    public List<ResultUserGroupForAccountingHeadDetailDto> LstUserGroupForAccountingHead { get; set; }
}
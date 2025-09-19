namespace Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetInfoFromParentForDefaultDataForAccountingHeadInsert;



public class ResultGetInfoFromParentForDefaultDataForAccountingHeadInsertDto
{
    public bool IsPerson { get; set; }
    public bool IsHasChild { get; set; }
    public bool IsHasActionToChild { get; set; }
    public List<CostCenterFromParentForUpdateAccountingHeadDto> LstCenterFromParentForUpdateAccountingHeadDtos { get; set; }
    public List<UserGroupFromParentForUpdateAccountingHeadDto> lstUserGroupFromParentForUpdateAccounting { get; set; }
}
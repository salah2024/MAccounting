using Accounting.Domain.Entities.AccountingHead;

namespace Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetAccountingHeadWithId;

public class ResultAccountingHeadDto
{
    public string Name { get; set; }
    public string Description { get; set; }
    public string DisplayName { get; set; }
    public string Color { get; set; }
    public string Code { get; set; }
    public Guid Nature { get; set; }
    public string QuickCode { get; set; }
    public bool IsPerson { get; set; } = false;
    public bool IsCheque { get; set; } = false;
    public bool IsPos { get; set; } = false;
    public bool IsCart { get; set; } = false;
    public bool IsDetailed { get; set; } = false;
    public bool IsHasChild { get; set; } = false;
    public bool IsHasActionToChild { get; set; } = false;
    public bool UseBuyAndSell { get; set; } = false;
    public bool IsCommercial { get; set; } = false;
    public bool IsAlways { get; set; } = false;
    public clsAccountingHeadRequiredDetailed AccountingHeadRequiredDetailed { get;set;}
    public List<Guid> lstRequiredDetailed { get; set; }
    public List<ResultCostCenterForAccountingHeadWithIdDto> LstCostCenterForAccountingHead { get; set; }
    public List<ResultUserGroupForAccountingHeadWithIdDto> LstUserGroupForAccountingHead { get; set; }

}
namespace Accounting.Application.Services.DocumentSection.AccountingHead.Commands.UpdateAccountingHeadParent;

public class RequestCheckValidParentIdForUpdateAccountingHead
{
    public Guid AccountingHeadId { get; set; }
    public Guid ParentId { get; set; }
}
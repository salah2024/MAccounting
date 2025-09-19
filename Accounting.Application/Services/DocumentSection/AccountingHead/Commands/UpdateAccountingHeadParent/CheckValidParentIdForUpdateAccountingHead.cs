using Accounting.Application.Interface.OtherSection.Context;

namespace Accounting.Application.Services.DocumentSection.AccountingHead.Commands.UpdateAccountingHeadParent;

public class CheckValidParentIdForUpdateAccountingHead
{
    private readonly IDataBaseContext _context;

    public CheckValidParentIdForUpdateAccountingHead(IDataBaseContext context)
    {
        _context = context;
    }
    public bool CheckIsParentInChildren(RequestCheckValidParentIdForUpdateAccountingHead request)
    {
        bool blnCheck=false;
        var lst = _context.AccountingHeads.Where(x => x.ParentId == request.AccountingHeadId).ToList();
        foreach (var item in lst)
        {
            if (item.ID == request.ParentId)
            {
                blnCheck = true;
                break;
            }
            else
            {
                RequestCheckValidParentIdForUpdateAccountingHead newReq = new RequestCheckValidParentIdForUpdateAccountingHead()
                {
                    AccountingHeadId = item.ID,
                    ParentId = request.ParentId,
                };
                blnCheck = CheckIsParentInChildren(newReq);
            }
        }
        return blnCheck;
    }
}
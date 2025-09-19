using Accounting.Application.Interface.OtherSection.Context;
using DbLogger.Core.Application;

namespace Accounting.Application.Services.DocumentSection.CostCenter.Commands.UpdateCostCenterParent;

public class CheckValidParentIdForUpdateCostCenter
{
    private readonly IDataBaseContext _context;
    private IAppLogService _appLogService;

    public CheckValidParentIdForUpdateCostCenter(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public bool CheckIsParentInChildren(RequestCheckValidParentIdForUpdateCostCenter request)
    {
        bool blnCheck = false;
        var lst = _context.CostCenters.Where(x => x.ParentId == request.CostCenterId).ToList();
        foreach (var item in lst)
        {
            if (item.ID == request.ParentId)
            {
                blnCheck = true;
            }
            else
            {
                RequestCheckValidParentIdForUpdateCostCenter newReq = new RequestCheckValidParentIdForUpdateCostCenter()
                {
                    CostCenterId = item.ID,
                    ParentId = request.ParentId,
                };
                blnCheck = CheckIsParentInChildren(newReq);
            }
        }
        return blnCheck;
    }
}
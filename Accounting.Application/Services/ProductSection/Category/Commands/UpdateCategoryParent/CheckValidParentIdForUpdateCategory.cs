using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.ProductSection.Category.Commands.UpdateCategoryParent;

public class CheckValidParentIdForUpdateCategory
{
    private readonly IDataBaseContext _context;
    private IAppLogService _appLogService;

    public CheckValidParentIdForUpdateCategory(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public bool CheckIsParentInChildren(RequestCheckValidParentIdForUpdateCategory request)
    {
        bool blnCheck = false;
        var lst = _context.Categories.Where(x => x.ParentId == request.CategoryId).ToList();
        foreach (var item in lst)
        {
            if (item.ID == request.ParentId)
            {
                blnCheck = true;
            }
            else
            {
                RequestCheckValidParentIdForUpdateCategory newReq = new RequestCheckValidParentIdForUpdateCategory()
                {
                    CategoryId = item.ID,
                    ParentId = request.ParentId,
                };
                blnCheck = CheckIsParentInChildren(newReq);
            }
        }
        return blnCheck;

    }
}
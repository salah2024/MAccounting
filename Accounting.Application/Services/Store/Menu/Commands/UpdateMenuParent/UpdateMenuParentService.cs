using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.Menu.Commands.UpdateMenuParent;
using Accounting.Application.Services.Store.Menu.Forms;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.Store.Menu.Commands.UpdateMenuParent;

public class UpdateMenuParentService: IUpdateMenuParentService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public UpdateMenuParentService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public bool CheckIsParentInChildren(UpdateMenuParentFrm request)
    {
        bool blnCheck = false;
        var lst = _context.Categories.Where(x => x.ParentId == request.MenuId).ToList();
        foreach (var item in lst)
        {
            if (item.ID == request.ParentId)
            {
                blnCheck = true;
            }
            else
            {
                UpdateMenuParentFrm newReq = new UpdateMenuParentFrm()
                {
                    MenuId = item.ID,
                    ParentId = request.ParentId,
                };
                blnCheck = CheckIsParentInChildren(newReq);
            }
        }
        return blnCheck;

    }

    public ResultDto UpdateMenuParent(UpdateMenuParentFrm reqFrm)
    {
        try
        {
            bool check = CheckIsParentInChildren(reqFrm);
            if (!check)
            {
                var result = _context.Categories.FirstOrDefault(c => c.ID == reqFrm.MenuId);
                if (result != null)
                {
                    result.ParentId = reqFrm.ParentId;
                    _context.SaveChanges();
                    return new ResultDto()
                    {
                        IsSuccess = true,
                        Message = "the parent update was successful"
                    };
                }
                else
                {
                    return new ResultDto()
                    {
                        IsSuccess = false,
                        Message = "The record was not found"
                    };
                }
            }
            else
            {
                return new ResultDto()
                {
                    IsSuccess = false,
                    Message = "It is not possible to move, the sent parent is one of the children of the item"//امکان جابجایی وجود ندارد، والد ارسالی جزو فرزندان آیتم میباشد
                };
            }
        }
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            string strMessage = "An error occurred while updating";
            Guid UserId = new Guid();
            LoggPropertyDto loggProperty = new LoggPropertyDto
            {
                Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                Message = ex.Message,
                Logger = UserId.ToString(),
                logLevel = LogLevel.Error,
                ApplicationName = "Error"
            };
            loggedSave.LoggedSaveMethod(loggProperty);

            return new ResultDto()
            {
                IsSuccess = false,
                Message = strMessage
            };
        }
    }
}
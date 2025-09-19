using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.UserGroup.Commands.UpdateUserGroupParent;
using Accounting.Application.Services.UserSection.UserGroup.Forms;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.UserGroup.Commands.UpdateUserGroupParent;

public class UpdateUserGroupParentService: IUpdateUserGroupParentService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public UpdateUserGroupParentService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    private bool CheckIsParentInChildren(RequestCheckValidParentIdForUpdateUserGroup request)
    {
        bool blnCheck = false;
        var lst = _context.UserGroups.Where(x => x.ParentId == request.UserGroupId).ToList();
        foreach (var item in lst)
        {
            if (item.ID == request.ParentId)
            {
                blnCheck = true;
            }
            else
            {
                RequestCheckValidParentIdForUpdateUserGroup newReq = new RequestCheckValidParentIdForUpdateUserGroup()
                {
                    UserGroupId = item.ID,
                    ParentId = request.ParentId,
                };
                blnCheck = CheckIsParentInChildren(newReq);
            }
        }
        return blnCheck;
    }

    public ResultDto UpdateUserGroupParent(UpdateUserGroupFrm reqFrm)
    {
        try
        {
            RequestCheckValidParentIdForUpdateUserGroup request = new RequestCheckValidParentIdForUpdateUserGroup()
            {
                UserGroupId = reqFrm.UserGroupId,
                ParentId = reqFrm.ParentId,
            };
            bool check = CheckIsParentInChildren(request);
            if (!check)
            {
                var result = _context.UserGroups.FirstOrDefault(c => c.ID == reqFrm.UserGroupId);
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
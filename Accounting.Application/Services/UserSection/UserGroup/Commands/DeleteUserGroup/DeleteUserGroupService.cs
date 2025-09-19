using System.Reflection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.UserGroup.Commands.DeleteUserGroup;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Domain.Entities.UserManager;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Services.UserSection.UserGroup.Commands.DeleteUserGroup;

public class DeleteUserGroupService : IDeleteUserGroupService
{
    private IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public DeleteUserGroupService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }


    private bool CheckIsUsedUserGroup(Guid Id)
    {
        return _context.UserInfoUserGroups.Any(x => x.UserGroupId == Id);
    }

    private List<bool> DeleteAllUserGroupChild(Guid UserGroupId,List<bool> lstBlnCheck)
    {
        bool blnCheck = false;
        var result = _context.UserGroups.Where(ug => ug.ParentId == UserGroupId).ToList();
        if (result != null)
        {
            foreach (var item in result)
            {
                blnCheck = CheckIsUsedUserGroup(item.ID);
                if (blnCheck)
                    lstBlnCheck.Add(blnCheck);
                item.IsDeleted = true;
                item.RemoveDateTime = DateTime.Now;
                lstBlnCheck = DeleteAllUserGroupChild(item.ID, lstBlnCheck);
            }
        }
        return lstBlnCheck;
    }

    public ResultDto DeleteUserGroup(RequestDeleteUserGroupDto requestDeleteUserGroupDto)
    {
        try
        {
            //var result = _context.UserGroups.FirstOrDefault(ug => ug.ID == requestDeleteUserGroupDto.UserGroupId);
            bool blnCheck = CheckIsUsedUserGroup(requestDeleteUserGroupDto.UserGroupId);
            if (!blnCheck)
            {
                clsUserGroup UserGroup = _context.UserGroups.Where(x => x.ID == requestDeleteUserGroupDto.UserGroupId).FirstOrDefault();
                UserGroup.IsDeleted = true;
                UserGroup.RemoveDateTime = DateTime.Now;
                List<bool> lstBlnIsDeleted = DeleteAllUserGroupChild(requestDeleteUserGroupDto.UserGroupId, new List<bool>());
                bool blnIsDeleted = false;
                foreach (var item in lstBlnIsDeleted)
                {
                    if (item)
                    {
                        blnIsDeleted = true;
                        break;
                    }
                }
                if (!blnIsDeleted)
                {
                    _context.SaveChanges();
                    string strMessage = "Delete was successful";
                    return new ResultDto()
                    {
                        IsSuccess = true,
                        Message = strMessage
                    };
                }
                else
                {
                    string strMessage = "the UserGroup Used by Users";
                    return new ResultDto()
                    {
                        IsSuccess = false,
                        Message = strMessage
                    };
                }
            }
            else
            {
                string strMessage = "the UserGroup Used by Users";
                return new ResultDto()
                {
                    IsSuccess = false,
                    Message = strMessage
                };
            }
        }
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            string strMessage = "An error occurred while deleting";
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
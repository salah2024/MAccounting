using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.UserGroup.Commands.InsertUserGroup;
using Accounting.Application.Services.UserSection.UserGroup.Forms;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Domain.Entities.UserManager;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.UserGroup.Commands.InsertUserGroup;

public class InsertUserGroupService : IInsertUserGroupService
{
    private IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public InsertUserGroupService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<ResultInsertUserGroupDto> InsertUserGroup(UserGroupFrm userGroupFrm)
    {
        try
        {
            clsUserGroup userGroup = new clsUserGroup()
            {
                Name = userGroupFrm.Name,
                Color = userGroupFrm.Color,
                Description = userGroupFrm.Description,
                ParentId=userGroupFrm.ParentId,
            };
            var result = _context.UserGroups.Add(userGroup);
            _context.SaveChanges();

            string strMessage = "insert was done correctly";

            Guid UserGroupId = userGroup.ID;
            return new ResultDto<ResultInsertUserGroupDto>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = new ResultInsertUserGroupDto()
                {
                    UserGroupId = UserGroupId
                }
            };
        }
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            string strMessage = "An error occurred while inserting";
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

            return new ResultDto<ResultInsertUserGroupDto>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new ResultInsertUserGroupDto()
            };
        }
    }
}
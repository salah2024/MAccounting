using System.Reflection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.UserGroup.Commands.UpdateUserGroup;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Services.UserSection.UserGroup.Commands.UpdateUserGroup;

public class UpdateUserGroupService : IUpdateUserGroupService
{
    private IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public UpdateUserGroupService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto UpdateUserGroup(RequestUpdateUserGroupDto requestUpdateUserGroup)
    {
        LoggedSave loggedSave = new LoggedSave(_appLogService);
        try
        {
            var result = _context.UserGroups.FirstOrDefault(ug => ug.ID == requestUpdateUserGroup.UserGroupId);
            if (result != null)
            {
                result.Name = requestUpdateUserGroup.Name;
                result.Description=requestUpdateUserGroup.Description;
                result.Color = requestUpdateUserGroup.Color;
                _context.SaveChanges();

                string strMessage = "Update was successful";
                Guid UserId = new Guid();
                LoggPropertyDto loggProperty = new LoggPropertyDto
                {
                    Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                    Message = strMessage,
                    Logger = UserId.ToString(),
                    logLevel = LogLevel.Information,
                    ApplicationName = "Information"
                };
                loggedSave.LoggedSaveMethod(loggProperty);

                return new ResultDto()
                {
                    IsSuccess = true,
                    Message = strMessage
                };
            }
            else
            {
                string strMessage = "The record was not found";
                Guid UserId = new Guid();
                LoggPropertyDto loggProperty = new LoggPropertyDto
                {
                    Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                    Message = strMessage,
                    Logger = UserId.ToString(),
                    logLevel = LogLevel.Warning,
                    ApplicationName = "Warning"
                };
                loggedSave.LoggedSaveMethod(loggProperty);

                return new ResultDto()
                {
                    IsSuccess = false,
                    Message = strMessage
                };
            }
        }
        catch (Exception ex)
        {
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
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.Role.Commands.UpdateRole;
using Accounting.Application.Services.UserSection.Role.Forms;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.Role.Commands.UpdateRole;

public class UpdateRoleService : IUpdateRoleService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public UpdateRoleService(IDataBaseContext context)//, IAppLogService appLogService)
    {
        _context = context;
        //_appLogService = appLogService;
    }

    public ResultDto UpdateRole(UpdateRoleFrm Request)
    {
        LoggedSave loggedSave = new LoggedSave(_appLogService);
        try
        {
            var CurrentRole = _context.Roles.FirstOrDefault(x => x.Id == Request.RoleId);
            if (CurrentRole != null)
            {
                CurrentRole.Name = Request.Name;
                CurrentRole.Description = Request.Description;
                CurrentRole.UpdateDateTime = DateTime.Now;
                _context.SaveChanges();

                string strMessage = "Update was successful";
                //Guid UserId = new Guid();
                //LoggPropertyDto loggProperty = new LoggPropertyDto
                //{
                //    Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                //    Message = strMessage,
                //    Logger = UserId.ToString(),
                //    logLevel = LogLevel.Information,
                //    ApplicationName = "Information"
                //};
                //loggedSave.LoggedSaveMethod(loggProperty);

                return new ResultDto
                {
                    IsSuccess = true,
                    Message = strMessage,
                };
            }
            else
            {
                string strMessage = "The record was not found";
                //Guid UserId = new Guid();
                //LoggPropertyDto loggProperty = new LoggPropertyDto
                //{
                //    Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                //    Message = strMessage,
                //    Logger = UserId.ToString(),
                //    logLevel = LogLevel.Warning,
                //    ApplicationName = "Warning"
                //};
                //loggedSave.LoggedSaveMethod(loggProperty);

                return new ResultDto
                {
                    IsSuccess = false,
                    Message = strMessage,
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

            return new ResultDto
            {
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}
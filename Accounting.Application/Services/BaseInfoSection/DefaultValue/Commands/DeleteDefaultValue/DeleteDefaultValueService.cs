using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.BaseInfoSection.DefaultValue.Commands.DeleteDefaultValue;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.BaseInfoSection.DefaultValue.Commands.DeleteDefaultValue;

public class DeleteDefaultValueService: IDeleteDefaultValueService
{
    private IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public DeleteDefaultValueService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto DeleteDefaultValue(RequestDeleteDefaultValueDto request)
    {
        LoggedSave loggedSave = new LoggedSave(_appLogService);
        try
        {
            var result = _context.DefaultValueses.FirstOrDefault(c => c.ID == request.DefaultValueId);
            if (result != null)
            {
                result.IsDeleted = true;
                result.RemoveDateTime = DateTime.Now;
                _context.SaveChanges();

                string strMessage = "Delete was successful";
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
                    Message = "Delete was successful"//حذف با موفقیت انجام شد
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
                    Message = "The record was not found"//رکورد یافت نشد
                };
            }
        }
        catch (Exception ex)
        {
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
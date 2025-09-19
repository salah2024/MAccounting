using DbLogger.Core.Application;
using DbLogger.Core.Application.Dto;

namespace Accounting.Common.LoggedSave;

public class LoggedSave
{
    private readonly IAppLogService _appLogService;
    public LoggedSave(IAppLogService appLogService)
    {
        _appLogService=appLogService;
    }
    public void LoggedSaveMethod(LoggPropertyDto loggProperty)
    {
        var log = new AppLogInput
        {
            LogLevel = loggProperty.logLevel,
            Message = loggProperty.Message,
            ApplicationName = loggProperty.ApplicationName,
            Url = loggProperty.Url,
            Logger=loggProperty.Logger
        };
        _appLogService.CreateAsync(log);
    }
}
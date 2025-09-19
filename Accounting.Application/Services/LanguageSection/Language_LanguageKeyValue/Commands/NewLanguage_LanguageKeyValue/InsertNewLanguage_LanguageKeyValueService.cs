using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.LanguageSection.Language_LanguageKeyValue.Commands.NewLanguage_LanguageKeyValue;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Domain.Entities.LanguageManager;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.LanguageSection.Language_LanguageKeyValue.Commands.NewLanguage_LanguageKeyValue;



public class InsertNewLanguage_LanguageKeyValueService: IInsertNewLanguage_LanguageKeyValueService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public InsertNewLanguage_LanguageKeyValueService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context=context;
        _appLogService = appLogService;
    }

    public ResultDto<ResultNewLanguage_LanguageKeyValueDto> InsertNewLanguage_LanguageKeyValue(RequestNewLanguage_LanguageKeyValueDto request)
    {
        LoggedSave loggedSave = new LoggedSave(_appLogService);
        try
        {
            bool CheckIsExistLanguageKeyValue = _context.Language_LanguageKeyValues.Any(a => a.LanguageKeyValueId == request.LanguageKeyValueId
                &&  a.LanguageId == request.LanguageId);
            if (!CheckIsExistLanguageKeyValue)
            {
                clsLanguage_LanguageKeyValue Language_LanguageKeyValue = new clsLanguage_LanguageKeyValue()
                {
                    LanguageKeyValueId = request.LanguageKeyValueId,
                    LanguageId = request.LanguageId,
                    Equal = request.Equal,
                };
                Guid LangId = Language_LanguageKeyValue.ID;
                _context.Language_LanguageKeyValues.Add(Language_LanguageKeyValue);
                _context.SaveChanges();

                string strMessage = "insert was done correctly";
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

                return new ResultDto<ResultNewLanguage_LanguageKeyValueDto>()
                {
                    IsSuccess = true,
                    Message = strMessage,
                    Data = new ResultNewLanguage_LanguageKeyValueDto
                    {
                        Language_LanguageKeyValueId = LangId,
                    }
                };
            }
            else
            {
                string strMessage1 = "The item entered is duplicate";
                Guid UserId = new Guid();
                LoggPropertyDto loggProperty = new LoggPropertyDto
                {
                    Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                    Message = strMessage1,
                    Logger = UserId.ToString(),
                    logLevel = LogLevel.Warning,
                    ApplicationName = "Warning"
                };
                loggedSave.LoggedSaveMethod(loggProperty);

                return new ResultDto<ResultNewLanguage_LanguageKeyValueDto>()
                {
                    IsSuccess = false,
                    Message = strMessage1,
                    Data = new ResultNewLanguage_LanguageKeyValueDto()
                };
            }
        }
        catch (Exception ex)
        {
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

            return new ResultDto<ResultNewLanguage_LanguageKeyValueDto>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new ResultNewLanguage_LanguageKeyValueDto()
            };
        }
    }
}
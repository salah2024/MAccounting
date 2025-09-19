using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.BaseInfoSection.DefaultValue.Queries.GetDefaultValueWithId;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.BaseInfoSection.DefaultValue.Queries.GetDefaultValueWithId;

public class GetDefaultValueWithIdService: IGetDefaultValueWithIdService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetDefaultValueWithIdService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<ResultDefaultValueDto> GetDefaultValueWithId(RequestDefaultValueDto Request)
    {
        LoggedSave loggedSave = new LoggedSave(_appLogService);
        try
        {
            var qryDefaultValue = _context.DefaultValueses.Where(x=>x.ID == Request.DefaultValueId)
                .Select(x => new ResultDefaultValueDto()
                {
                    Key=x.Key,
                    Value=x.Value,
                    RelatedTo=x.RelatedTo,
                    BaseInfoId=x.BaseInfoId,
                }).AsQueryable();
            if (qryDefaultValue.Count() != 0)
            {
                string strMessage = "The record found";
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

                ResultDefaultValueDto ResultDefaultValue = qryDefaultValue.FirstOrDefault();
                return new ResultDto<ResultDefaultValueDto>()
                {
                    Data = ResultDefaultValue,
                    IsSuccess = true,
                    Message = strMessage,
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

                return new ResultDto<ResultDefaultValueDto>()
                {
                    Data = new ResultDefaultValueDto(),
                    IsSuccess = false,
                    Message = strMessage,
                };
            }
        }
        catch (Exception ex)
        {
            string strMessage = "An error occurred while Get record info";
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

            return new ResultDto<ResultDefaultValueDto>()
            {
                Data = new ResultDefaultValueDto(),
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}
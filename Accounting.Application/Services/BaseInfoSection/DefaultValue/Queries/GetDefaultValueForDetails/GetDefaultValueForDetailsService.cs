using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.BaseInfoSection.DefaultValue.Queries.GetDefaultValueForDetails;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.BaseInfoSection.DefaultValue.Queries.GetDefaultValueForDetails;

public class GetDefaultValueForDetailsService: IGetDefaultValueForDetailsService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public GetDefaultValueForDetailsService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<ResultDefaultValueForDetailsDto> GetDefaultValueForDetails(RequestDefaultValueForDetailsDto Request)
    {
        try
        {
            var qryDefaultValue = _context.DefaultValueses.Where(x=>x.ID == Request.DefaultValueId)
                .Select(x => new ResultDefaultValueForDetailsDto()
                {
                    Key = x.Key,
                    Value = x.Value,
                    RelatedTo = x.RelatedTo,
                    BaseInfoName = x.BaseInfo.Name
                }).AsQueryable();
            if (qryDefaultValue.Count() != 0)
            {
                string strMessage = "The record found";
                ResultDefaultValueForDetailsDto ResultDefaultValue = qryDefaultValue.FirstOrDefault();
                return new ResultDto<ResultDefaultValueForDetailsDto>()
                {
                    Data = ResultDefaultValue,
                    IsSuccess = true,
                    Message = strMessage,
                };
            }
            else
            {
                string strMessage = "The record was not found";
                return new ResultDto<ResultDefaultValueForDetailsDto>()
                {
                    Data = new ResultDefaultValueForDetailsDto(),
                    IsSuccess = false,
                    Message = strMessage,
                };
            }
        }
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            string strMessage = "An error occurred while Get Details";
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

            return new ResultDto<ResultDefaultValueForDetailsDto>()
            {
                Data = new ResultDefaultValueForDetailsDto(),
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}
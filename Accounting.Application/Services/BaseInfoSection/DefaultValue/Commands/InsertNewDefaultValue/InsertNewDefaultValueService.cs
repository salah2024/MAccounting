using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.BaseInfoSection.DefaultValue.Commands.InsertNewDefaultValue;
using Accounting.Application.Services.BaseInfoSection.DefaultValue.Forms;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Domain.Entities.DefaultValues;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.BaseInfoSection.DefaultValue.Commands.InsertNewDefaultValue;

public class InsertNewDefaultValueService: IInsertNewDefaultValueService
{
    private IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public InsertNewDefaultValueService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto<ResultInsertNewDefaultValueDto> InsertNewDefaultValue(NewDefaultValueFrm reqFrm)
    {
        LoggedSave loggedSave = new LoggedSave(_appLogService);
        try
        {
            clsDefaultValues DefaultValue = new clsDefaultValues()
            {
                Key = reqFrm.Key,
                Value = reqFrm.Value,
                RelatedTo = reqFrm.RelatedTo,
                BaseInfoId=reqFrm.BaseInfoId,
            };
            _context.DefaultValueses.Add(DefaultValue);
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

            return new ResultDto<ResultInsertNewDefaultValueDto>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = new ResultInsertNewDefaultValueDto()
                {
                    DefaultValueId = DefaultValue.ID
                }
            };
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

            return new ResultDto<ResultInsertNewDefaultValueDto>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new ResultInsertNewDefaultValueDto()
            };
        }
    }
}
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.BaseInfoSection.DefaultValue.Commands.UpdateDefaultValue;
using Accounting.Application.Services.BaseInfoSection.DefaultValue.Forms;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.BaseInfoSection.DefaultValue.Commands.UpdateDefaultValue;

public class UpdateDefaultValueService: IUpdateDefaultValueService
{
    private IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public UpdateDefaultValueService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto UpdateDefaultValue(UpdateDefaultValueFrm reqFrm)
    {
        LoggedSave loggedSave = new LoggedSave(_appLogService);
        try
        {
            var result = _context.DefaultValueses.FirstOrDefault(c => c.ID == reqFrm.DefaultValueId);
            if (result != null)
            {
                result.Key = reqFrm.Key;
                result.Value=reqFrm.Value;
                result.RelatedTo=reqFrm.RelatedTo;
                result.UpdateDateTime = DateTime.Now;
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
                    Message = "Update was successful"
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
                    Message = "The record was not found"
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
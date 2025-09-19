using Accounting.Application.Interface.BaseInfoSection.BaseInfo.Commands.UpdateBaseInfo;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.BaseInfoSection.BaseInfo.Forms.UpdateBaseInfo;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.BaseInfoSection.BaseInfo.Commands.UpdateBaseInfo;

public class UpdateBaseInfoService: IUpdateBaseInfoService
{
    private IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public UpdateBaseInfoService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto UpdateBaseInfo(UpdateBaseInfoFrm reqFrm)
    {
        try
        {
            var result = _context.BaseInfos.FirstOrDefault(c => c.ID == reqFrm.BaseInfoId);
            if (result != null)
            {
                result.Name=reqFrm.Name;
                result.Description=reqFrm.Description;
                result.UpdateDateTime = DateTime.Now;
                _context.SaveChanges();

                string strMessage = "Update was successful";
                return new ResultDto()
                {
                    IsSuccess = true,
                    Message = strMessage
                };
            }
            else
            {
                string strMessage = "The record was not found";
                return new ResultDto()
                {
                    IsSuccess = false,
                    Message = strMessage
                };
            }
        }
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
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